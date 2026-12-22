using System;
using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>
    /// The rules of the game: takes the bet, draws the stops and pays the wins.
    /// </summary>
    /// <remarks>
    /// The outcome is final before any reel moves. Animation cannot influence a result, and
    /// closing the game in the middle of a spin cannot undo a loss or lose a win.
    /// </remarks>
    public sealed class SlotMachine
    {
        private readonly IReadOnlyList<ReelStrip> _reels;
        private readonly PayoutTable _payouts;
        private readonly IRandomSource _random;

        public SlotMachine(
            IReadOnlyList<ReelStrip> reels,
            PayoutTable payouts,
            IRandomSource random,
            Wallet wallet,
            ProgressiveJackpot jackpot,
            int freeSpinsRemaining = 0,
            int freeSpinBet = 0)
        {
            if (reels == null || reels.Count == 0)
            {
                throw new ArgumentException("The machine needs at least one reel.", nameof(reels));
            }

            _reels = reels;
            _payouts = payouts ?? throw new ArgumentNullException(nameof(payouts));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            Jackpot = jackpot ?? throw new ArgumentNullException(nameof(jackpot));

            // Free spins without a bet to play them at are worthless, so ignore such a state.
            FreeSpinsRemaining = freeSpinBet > 0 ? Math.Max(0, freeSpinsRemaining) : 0;
            FreeSpinBet = FreeSpinsRemaining > 0 ? freeSpinBet : 0;
        }

        public Wallet Wallet { get; }
        public ProgressiveJackpot Jackpot { get; }
        public int FreeSpinsRemaining { get; private set; }

        /// <summary>Free spins replay the bet that won them, so the bet cannot be raised afterwards.</summary>
        public int FreeSpinBet { get; private set; }

        public bool HasFreeSpins => FreeSpinsRemaining > 0;

        /// <summary>Plays one spin. Returns false, changing nothing, if the bet is not affordable.</summary>
        public bool TrySpin(int requestedBet, out SpinResult result)
        {
            result = null;
            if (requestedBet <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(requestedBet));
            }

            bool isFreeSpin = HasFreeSpins;
            int bet = isFreeSpin ? FreeSpinBet : requestedBet;

            if (isFreeSpin)
            {
                FreeSpinsRemaining--;
            }
            else
            {
                if (!Wallet.TryWithdraw(bet))
                {
                    return false;
                }

                Jackpot.Contribute(bet);
            }

            result = DrawOutcome(bet, isFreeSpin);
            Wallet.Deposit(result.TotalPayout);

            if (result.FreeSpinsAwarded > 0)
            {
                FreeSpinsRemaining += result.FreeSpinsAwarded;
                FreeSpinBet = bet;
            }

            return true;
        }

        private SpinResult DrawOutcome(int bet, bool isFreeSpin)
        {
            var stops = new int[_reels.Count];
            var payline = new SymbolId[_reels.Count];
            for (int i = 0; i < _reels.Count; i++)
            {
                stops[i] = _random.NextInt(_reels[i].Length);
                payline[i] = _reels[i][stops[i]];
            }

            if (!_payouts.TryGetWin(payline, out PayoutRule rule))
            {
                return new SpinResult(stops, payline, bet, isFreeSpin, null, 0, 0, 0);
            }

            long linePayout = (long)bet * rule.BetMultiplier;
            long jackpotPayout = rule.WinsJackpot ? Jackpot.Claim(bet) : 0;
            return new SpinResult(
                stops, payline, bet, isFreeSpin, rule.Symbol, linePayout, jackpotPayout, rule.FreeSpins);
        }
    }
}
