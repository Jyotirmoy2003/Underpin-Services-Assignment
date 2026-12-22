using System;
using System.Linq;
using NUnit.Framework;
using SlotGame.Core;

namespace SlotGame.Tests
{
    public sealed class CoreRulesTests
    {
        private static readonly PayoutTable Payouts = new PayoutTable(new[]
        {
            new PayoutRule(SymbolId.Cherry, 3),
            new PayoutRule(SymbolId.Bell, 15, freeSpins: 5),
            new PayoutRule(SymbolId.Seven, 100, winsJackpot: true)
        });

        // Stop index equals the enum value, which keeps the scripted spins below readable.
        private static readonly ReelStrip Strip = new ReelStrip(new[]
        {
            SymbolId.Cherry, SymbolId.Bell, SymbolId.Bar, SymbolId.Seven
        });

        private static SlotMachine CreateMachine(long balance, params int[] stops) => new SlotMachine(
            new[] { Strip, Strip, Strip },
            Payouts,
            new ScriptedRandomSource(stops),
            new Wallet(balance),
            new ProgressiveJackpot(1000, 0.05, 100));

        [Test]
        public void ThreeMatchingSymbols_PayBetTimesMultiplier()
        {
            SlotMachine machine = CreateMachine(100, 0, 0, 0);

            Assert.IsTrue(machine.TrySpin(10, out SpinResult result));

            Assert.AreEqual(SymbolId.Cherry, result.WinningSymbol);
            Assert.AreEqual(30, result.TotalPayout);
            Assert.AreEqual(120, machine.Wallet.Balance);
        }

        [TestCase(0, 0, 1)]
        [TestCase(0, 1, 0)]
        [TestCase(1, 0, 0)]
        [TestCase(0, 1, 2)]
        public void AnyDifferentSymbol_Loses(int first, int second, int third)
        {
            SlotMachine machine = CreateMachine(100, first, second, third);

            machine.TrySpin(10, out SpinResult result);

            Assert.IsFalse(result.IsWin);
            Assert.AreEqual(90, machine.Wallet.Balance);
        }

        [Test]
        public void UnaffordableBet_IsRefusedWithoutSideEffects()
        {
            SlotMachine machine = CreateMachine(40);

            Assert.IsFalse(machine.TrySpin(50, out SpinResult result));

            Assert.IsNull(result);
            Assert.AreEqual(40, machine.Wallet.Balance);
            Assert.AreEqual(1000, machine.Jackpot.Pool);
        }

        [Test]
        public void ThreeBells_AwardFreeSpinsAtTheSameBetForNoCharge()
        {
            SlotMachine machine = CreateMachine(100, 1, 1, 1, 0, 1, 2);
            machine.TrySpin(10, out SpinResult bells);
            Assert.AreEqual(5, bells.FreeSpinsAwarded);
            long balance = machine.Wallet.Balance;

            // The larger request must be ignored: free spins stay at the bet that won them.
            machine.TrySpin(100, out SpinResult freeSpin);

            Assert.IsTrue(freeSpin.WasFreeSpin);
            Assert.AreEqual(10, freeSpin.Bet);
            Assert.AreEqual(balance, machine.Wallet.Balance);
            Assert.AreEqual(4, machine.FreeSpinsRemaining);
        }

        [Test]
        public void ThreeSevens_AtMaxBet_PayTheWholeJackpotAndResetIt()
        {
            SlotMachine machine = CreateMachine(100, 3, 3, 3);

            machine.TrySpin(100, out SpinResult result);

            Assert.IsTrue(result.IsJackpot);
            Assert.AreEqual(1005, result.JackpotPayout);
            Assert.AreEqual(100 * 100 + 1005, machine.Wallet.Balance);
            Assert.AreEqual(1000, machine.Jackpot.Pool);
        }

        [Test]
        public void JackpotPrize_IsProportionalToTheBet()
        {
            var jackpot = new ProgressiveJackpot(1000, 0.05, 100, 5000);

            Assert.AreEqual(500, jackpot.Claim(10));
            Assert.AreEqual(4500, jackpot.Pool);
        }

        [Test]
        public void ReelStrip_LoopsInBothDirections()
        {
            Assert.AreEqual(SymbolId.Cherry, Strip[4]);
            Assert.AreEqual(SymbolId.Seven, Strip[-1]);
            Assert.AreEqual(SymbolId.Seven, Strip[-5]);
        }

        [Test]
        public void Wallet_RejectsNegativeAmounts()
        {
            var wallet = new Wallet(10);

            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Deposit(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TryWithdraw(-1));
        }

        [Test]
        public void CryptoRandom_IsUniform()
        {
            const int buckets = 10;
            const int draws = 200_000;
            var counts = new int[buckets];
            using (var random = new CryptoRandomSource())
            {
                for (int i = 0; i < draws; i++)
                {
                    counts[random.NextInt(buckets)]++;
                }
            }

            // Chi-squared with 9 degrees of freedom: a fair source exceeds 40 about once in 100,000 runs.
            const double expected = draws / (double)buckets;
            double chiSquared = counts.Sum(count => Math.Pow(count - expected, 2) / expected);
            Assert.Less(chiSquared, 40);
        }
    }
}
