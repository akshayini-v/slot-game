using System;
using System.Collections;
using UnityEngine;

namespace SlotGame
{
    /// <summary>
    /// The main class. It controls the order of the game:
    /// take the bet (or use a free spin) -> choose the result -> spin the reels -> pay the win.
    /// </summary>
    public class SlotMachine : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private ReelController[] reels;
        [SerializeField] private LeverController lever;
        [SerializeField] private SlotUI ui;
        [SerializeField] private ConfirmPopup popup;
        [SerializeField] private SoundManager sound;

        [Header("Timing (seconds)")]
        [SerializeField] private float firstReelDuration = 1.4f;
        [Tooltip("Each reel stops this much later than the reel before it.")]
        [SerializeField] private float extraDurationPerReel = 0.55f;

        private PlayerWallet wallet;
        private SymbolPicker picker;
        private int betIndex;
        private int freeSpinsLeft;
        private bool isBusy;

        private int CurrentBet => config.BetOptions[betIndex];
        private int SmallestBet => config.BetOptions[0];

        // The bet is locked during free spins. If not, a player could win them with a small bet and use them with a big one.
        private bool CanChangeBet => !isBusy && freeSpinsLeft == 0;

        private void Awake()
        {
            wallet = new PlayerWallet(config.StartingBalance);

            // A new Guid gives a different seed each time, so two games never follow the same order.
            picker = new SymbolPicker(config.Symbols, new System.Random(Guid.NewGuid().GetHashCode()));
        }

        private void OnEnable()
        {
            wallet.BalanceChanged += ui.ShowBalance;
            ui.SpinClicked += TrySpin;
            ui.BetChangeClicked += ChangeBet;
            ui.CashOutClicked += AskToCashOut;
            lever.Pulled += TrySpin;
        }

        private void OnDisable()
        {
            wallet.BalanceChanged -= ui.ShowBalance;
            ui.SpinClicked -= TrySpin;
            ui.BetChangeClicked -= ChangeBet;
            ui.CashOutClicked -= AskToCashOut;
            lever.Pulled -= TrySpin;
        }

        private void Start()
        {
            foreach (ReelController reel in reels)
            {
                reel.ShowRandomSymbols(picker.Pick);
            }

            ui.ShowBalance(wallet.Balance);
            ui.ShowFreeSpins(0);
            ui.ShowWin(0);
            ui.ShowMessage("PULL THE LEVER!");
            RefreshControls();
        }

        private void TrySpin()
        {
            if (isBusy)
            {
                return; // Stops double clicks from starting two spins.
            }

            // A free spin costs nothing. The player still starts each one, so the lever never moves by itself.
            bool isFreeSpin = freeSpinsLeft > 0;

            if (isFreeSpin)
            {
                freeSpinsLeft--;
                ui.ShowFreeSpins(freeSpinsLeft);
            }
            else if (!wallet.TrySpend(CurrentBet))
            {
                AskToRestart("OUT OF COINS!\nPLAY AGAIN?");
                return;
            }

            StartCoroutine(PlayRound(isFreeSpin));
        }

        /// <summary>Plays one complete spin, from the lever to the prize.</summary>
        private IEnumerator PlayRound(bool isFreeSpin)
        {
            isBusy = true;
            RefreshControls();
            ui.ShowWin(0);
            ui.ShowMessage(isFreeSpin ? "FREE SPIN!" : "GOOD LUCK!");
            lever.PlayPullAnimation();
            sound.PlayLever();

            // The result is chosen BEFORE the reels move. The animation only shows it.
            SymbolData[] line = picker.PickLine(reels.Length);
            yield return SpinReels(line);

            SpinResult result = PayoutCalculator.Evaluate(line, CurrentBet, config);
            yield return ShowResult(result);

            isBusy = false;
            PrepareNextRound();
        }

        private void PrepareNextRound()
        {
            if (freeSpinsLeft == 0)
            {
                LowerBetIfTooExpensive();

                if (!wallet.CanAfford(SmallestBet))
                {
                    AskToRestart("OUT OF COINS!\nPLAY AGAIN?");
                }
            }

            RefreshControls();
        }

        private IEnumerator SpinReels(SymbolData[] line)
        {
            int stoppedReels = 0;
            sound.StartSpinLoop();

            for (int i = 0; i < reels.Length; i++)
            {
                float duration = firstReelDuration + i * extraDurationPerReel;
                StartCoroutine(reels[i].Spin(line[i], duration, picker.Pick, () =>
                {
                    stoppedReels++;
                    sound.PlayReelStop();
                }));
            }

            yield return new WaitUntil(() => stoppedReels == reels.Length);
            sound.StopSpinLoop();
        }

        private IEnumerator ShowResult(SpinResult result)
        {
            if (!result.IsWin)
            {
                ui.ShowMessage(freeSpinsLeft > 0 ? "PULL FOR A FREE SPIN!" : "TRY AGAIN!");
                yield break;
            }

            // Pay first, then animate. The coins are safe even if the animation is interrupted.
            wallet.Add(result.Payout);

            foreach (ReelController reel in reels)
            {
                reel.PlayWinAnimation();
            }

            bool isJackpot = result.WinningSymbol.IsWild;
            ui.ShowMessage(isJackpot ? "JACKPOT!" : result.WinningSymbol.DisplayName + " WINS!");
            sound.PlayWin(isJackpot);
            yield return ui.CountUpWin(result.Payout);

            if (result.FreeSpins > 0)
            {
                freeSpinsLeft += result.FreeSpins;
                ui.ShowFreeSpins(freeSpinsLeft);
                ui.ShowMessage("+" + result.FreeSpins + " FREE SPINS!");
                sound.PlayWin(true);
            }
        }

        private void ChangeBet(int step)
        {
            if (!CanChangeBet)
            {
                return;
            }

            betIndex = Mathf.Clamp(betIndex + step, 0, config.BetOptions.Count - 1);
            RefreshControls();
        }

        private void LowerBetIfTooExpensive()
        {
            while (betIndex > 0 && !wallet.CanAfford(CurrentBet))
            {
                betIndex--;
            }
        }

        private void AskToCashOut()
        {
            if (!isBusy)
            {
                AskToRestart("CASH OUT " + wallet.Balance.ToString("N0") + " COINS\nAND START AGAIN?");
            }
        }

        private void AskToRestart(string question)
        {
            popup.Show(question, RestartGame);
        }

        private void RestartGame()
        {
            betIndex = 0;
            freeSpinsLeft = 0;
            ui.ShowFreeSpins(0);
            wallet.Reset(config.StartingBalance);
            ui.ShowWin(0);
            ui.ShowMessage("PULL THE LEVER!");
            RefreshControls();
        }

        /// <summary>Turns the buttons on or off so the player can only do what is allowed now.</summary>
        private void RefreshControls()
        {
            bool canRaiseBet = betIndex < config.BetOptions.Count - 1
                               && wallet.CanAfford(config.BetOptions[betIndex + 1]);

            ui.ShowBet(CurrentBet);
            ui.SetControls(!isBusy, CanChangeBet && betIndex > 0, CanChangeBet && canRaiseBet);
            lever.SetInteractable(!isBusy);
        }
    }
}
