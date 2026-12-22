using System;

namespace SlotMachine
{
    /// <summary>
    /// Holds the player's simulated credits and how much they are up or down.
    /// The balance can never go below zero.
    /// </summary>
    public class Wallet
    {
        public int Balance { get; private set; }

        /// <summary>Credits won minus credits bet since the last deposit or withdrawal.</summary>
        public int NetEarned { get; private set; }

        public Wallet(int startingBalance)
        {
            Deposit(startingBalance);
        }

        public bool CanAfford(int amount) => amount <= Balance;

        /// <summary>Takes the bet from the balance, or returns false and changes nothing.</summary>
        public bool TryBet(int amount)
        {
            ThrowIfNegative(amount);

            if (!CanAfford(amount))
            {
                return false;
            }

            Balance -= amount;
            NetEarned -= amount;
            return true;
        }

        public void AddWinnings(int amount)
        {
            ThrowIfNegative(amount);
            Balance += amount;
            NetEarned += amount;
        }

        /// <summary>Adds credits from outside the game and starts the net count again.</summary>
        public void Deposit(int amount)
        {
            ThrowIfNegative(amount);
            Balance += amount;
            NetEarned = 0;
        }

        /// <summary>Takes out every credit, starts the net count again and returns the amount taken.</summary>
        public int WithdrawAll()
        {
            int amount = Balance;
            Balance = 0;
            NetEarned = 0;
            return amount;
        }

        private static void ThrowIfNegative(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
        }
    }
}
