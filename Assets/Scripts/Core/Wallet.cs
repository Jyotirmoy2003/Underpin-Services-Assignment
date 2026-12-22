using System;

namespace SlotGame.Core
{
    /// <summary>The player's credits. The balance can never become negative.</summary>
    public sealed class Wallet
    {
        public Wallet(long balance)
        {
            if (balance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(balance));
            }

            Balance = balance;
        }

        public long Balance { get; private set; }

        public bool CanAfford(long amount) => amount <= Balance;

        public bool TryWithdraw(long amount)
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

        public void Deposit(long amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Balance += amount;
        }
    }
}
