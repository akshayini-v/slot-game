using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>Shows numbers and messages, and reports button clicks. It has no game rules.</summary>
    public class SlotUI : MonoBehaviour
    {
        [Header("Texts")]
        [SerializeField] private Text balanceText;
        [SerializeField] private Text betText;
        [SerializeField] private Text freeSpinsText;
        [SerializeField] private Text messageText;
        [SerializeField] private Text winText;

        [Header("Buttons")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button betDownButton;
        [SerializeField] private Button betUpButton;
        [SerializeField] private Button cashOutButton;

        [SerializeField] private float countUpDuration = 0.9f;

        public event Action SpinClicked;
        /// <summary>-1 = lower the bet, +1 = raise the bet.</summary>
        public event Action<int> BetChangeClicked;
        public event Action CashOutClicked;

        private void Awake()
        {
            spinButton.onClick.AddListener(() => SpinClicked?.Invoke());
            betDownButton.onClick.AddListener(() => BetChangeClicked?.Invoke(-1));
            betUpButton.onClick.AddListener(() => BetChangeClicked?.Invoke(1));
            cashOutButton.onClick.AddListener(() => CashOutClicked?.Invoke());
        }

        // "N0" adds commas: 1000 -> 1,000
        public void ShowBalance(int balance) => balanceText.text = balance.ToString("N0");
        public void ShowBet(int bet) => betText.text = bet.ToString("N0");
        public void ShowFreeSpins(int count) => freeSpinsText.text = count.ToString();
        public void ShowMessage(string message) => messageText.text = message;
        public void ShowWin(int amount) => winText.text = "WIN " + amount.ToString("N0");

        /// <summary>Makes the win number grow from 0 to the full amount.</summary>
        public IEnumerator CountUpWin(int amount)
        {
            for (float time = 0f; time < countUpDuration; time += Time.deltaTime)
            {
                ShowWin(Mathf.RoundToInt(amount * time / countUpDuration));
                yield return null;
            }

            ShowWin(amount);
        }

        public void SetControls(bool canSpin, bool canLowerBet, bool canRaiseBet)
        {
            spinButton.interactable = canSpin;
            cashOutButton.interactable = canSpin;
            betDownButton.interactable = canLowerBet;
            betUpButton.interactable = canRaiseBet;
        }
    }
}
