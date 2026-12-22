using System;

namespace SlotMachine
{
    /// <summary>Holds the player's simulated credits. The balance can never go below zero.</summary>
    public class Wallet
    {
        public int Balance { get; private set; }

        public Wallet(int startingBalance)
        {
            Add(startingBalance);
        }

        public bool CanAfford(int amount) => amount <= Balance;

        /// <summary>Takes the amount from the balance, or returns false and changes nothing.</summary>
        public bool TrySpend(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            if (!CanAfford(amount))
            {
                return false;
            }

            Balance -= amount;
            return true;
        }

        public void Add(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Balance += amount;
        }
    }
}
