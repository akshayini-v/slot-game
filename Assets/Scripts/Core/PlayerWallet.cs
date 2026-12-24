using System;

namespace SlotGame
{
    /// <summary>Keeps the player's coins. Only this class can change the balance.</summary>
    public class PlayerWallet
    {
        public PlayerWallet(int startingBalance)
        {
            Balance = startingBalance;
        }

        /// <summary>Called with the new balance every time it changes.</summary>
        public event Action<int> BalanceChanged;

        public int Balance { get; private set; }

        public bool CanAfford(int amount) => Balance >= amount;

        /// <summary>Takes the coins if there are enough. Returns false if there are not.</summary>
        public bool TrySpend(int amount)
        {
            if (!CanAfford(amount))
            {
                return false;
            }

            SetBalance(Balance - amount);
            return true;
        }

        public void Add(int amount) => SetBalance(Balance + amount);

        public void Reset(int amount) => SetBalance(amount);

        private void SetBalance(int newBalance)
        {
            Balance = newBalance;
            BalanceChanged?.Invoke(Balance);
        }
    }
}
