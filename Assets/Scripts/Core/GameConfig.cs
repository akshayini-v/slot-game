using System.Collections.Generic;
using UnityEngine;

namespace SlotGame
{
    /// <summary>All the rules of the game in one asset: coins, bets, symbols and free spins.</summary>
    [CreateAssetMenu(menuName = "Slot Game/Game Config", fileName = "GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [SerializeField] private int startingBalance = 1000;

        [Tooltip("The bets the player can choose, from smallest to biggest.")]
        [SerializeField] private int[] betOptions = { 10, 50, 100 };

        [SerializeField] private SymbolData[] symbols;

        [Header("Bonus: free spins")]
        [SerializeField] private int wildsNeededForFreeSpins = 2;
        [SerializeField] private int freeSpinsAwarded = 5;

        public int StartingBalance => startingBalance;
        public IReadOnlyList<int> BetOptions => betOptions;
        public IReadOnlyList<SymbolData> Symbols => symbols;
        public int WildsNeededForFreeSpins => wildsNeededForFreeSpins;
        public int FreeSpinsAwarded => freeSpinsAwarded;
    }
}
