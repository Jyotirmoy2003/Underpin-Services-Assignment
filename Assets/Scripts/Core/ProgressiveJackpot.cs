using System;

namespace SlotGame.Core
{
    /// <summary>
    /// A prize pool that grows with every paid spin.
    /// </summary>
    /// <remarks>
    /// The share a player wins is proportional to the bet (the maximum bet wins the whole pool).
    /// Otherwise the minimum bet would be the best value, as it would chase the same prize for less.
    /// </remarks>
    public sealed class ProgressiveJackpot
    {
        private readonly double _seed;
        private readonly double _contributionRate;
        private readonly int _maxBet;

        public ProgressiveJackpot(double seed, double contributionRate, int maxBet, double? currentPool = null)
        {
            if (maxBet <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxBet));
            }

            _seed = seed;
            _contributionRate = contributionRate;
            _maxBet = maxBet;
            Pool = Math.Max(seed, currentPool ?? seed);
        }

        /// <summary>Kept fractional so that small bets still add their exact contribution.</summary>
        public double Pool { get; private set; }

        public void Contribute(int bet) => Pool += bet * _contributionRate;

        /// <summary>Whole credits a win at this bet would pay right now.</summary>
        public long PrizeFor(int bet) => (long)Math.Floor(Pool * Math.Min(bet, _maxBet) / _maxBet);

        /// <summary>Takes the prize out of the pool, which never drops below its seed value.</summary>
        public long Claim(int bet)
        {
            long prize = PrizeFor(bet);
            Pool = Math.Max(_seed, Pool - prize);
            return prize;
        }
    }
}
