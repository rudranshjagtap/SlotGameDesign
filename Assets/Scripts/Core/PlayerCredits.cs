using System;

namespace SlotMachine
{
    /// <summary>
    /// The player's simulated credits: a wallet outside the machine and the credits put into it.
    /// Neither can go below zero, and only bets and wins change the total.
    /// </summary>
    public class PlayerCredits
    {
        /// <summary>Credits outside the machine. They must be deposited before they can be bet.</summary>
        public int Wallet { get; private set; }

        /// <summary>Credits in the machine, ready to bet.</summary>
        public int Balance { get; private set; }

        public PlayerCredits(int wallet, int balance)
        {
            ThrowIfNegative(wallet);
            ThrowIfNegative(balance);
            Wallet = wallet;
            Balance = balance;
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
            return true;
        }

        public void AddWinnings(int amount)
        {
            ThrowIfNegative(amount);
            Balance += amount;
        }

        /// <summary>
        /// Moves credits from the wallet into the machine.
        /// Returns false and changes nothing if the wallet does not hold enough.
        /// </summary>
        public bool TryDeposit(int amount)
        {
            ThrowIfNegative(amount);

            if (amount > Wallet)
            {
                return false;
            }

            Wallet -= amount;
            Balance += amount;
            return true;
        }

        /// <summary>Moves every credit back to the wallet and returns the amount moved.</summary>
        public int WithdrawAll()
        {
            int amount = Balance;
            Wallet += amount;
            Balance = 0;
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
