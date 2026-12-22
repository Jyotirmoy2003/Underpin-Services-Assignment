using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SlotGame.Core;
using SlotGame.Data;
using UnityEditor;
using UnityEngine;

namespace SlotGame.Tests
{
    /// <summary>Checks the balancing of the config asset that ships with the game.</summary>
    public sealed class MachineConfigTests
    {
        private const string ConfigPath = "Assets/Data/SlotMachineConfig.asset";
        private const int ReelCount = 3;

        private SlotMachineConfig _config;

        [SetUp]
        public void LoadConfig()
        {
            _config = AssetDatabase.LoadAssetAtPath<SlotMachineConfig>(ConfigPath);
            Assert.IsNotNull(_config, $"Missing {ConfigPath}");
        }

        [Test]
        public void EverySymbolOnTheStrip_HasArtAndAPayout()
        {
            ReelStrip strip = _config.CreateReelStrip();
            for (int i = 0; i < strip.Length; i++)
            {
                SymbolDefinition symbol = _config.GetSymbol(strip[i]);
                Assert.IsNotNull(symbol.Sprite, symbol.name);
                Assert.Greater(symbol.BetMultiplier, 0, symbol.name);
            }
        }

        [Test]
        public void ReturnToPlayer_IsFairButFavoursTheHouse()
        {
            ReelStrip strip = _config.CreateReelStrip();
            double hitRate = 0;
            double lineReturn = 0;
            double freeSpinsPerSpin = 0;
            double jackpotChance = 0;
            foreach (PayoutRule rule in _config.CreatePayoutTable().Rules)
            {
                double chance = System.Math.Pow(strip.ProbabilityOf(rule.Symbol), ReelCount);
                hitRate += chance;
                lineReturn += chance * rule.BetMultiplier;
                freeSpinsPerSpin += chance * rule.FreeSpins;
                jackpotChance += rule.WinsJackpot ? chance : 0;
            }

            // Free spins can win more free spins, so the number of spins per bet is a geometric series.
            double spinsPerBet = 1 / (1 - freeSpinsPerSpin);

            // Over time the pool pays out what was put in, plus at most the seed each time it is refilled.
            double jackpotReturn = _config.JackpotContribution
                + jackpotChance * spinsPerBet * _config.JackpotSeed / _config.MaxBet;
            double total = lineReturn * spinsPerBet + jackpotReturn;

            Debug.Log($"Hit rate {hitRate:P1}, line return {lineReturn * spinsPerBet:P1}, "
                + $"jackpot return up to {jackpotReturn:P1}, total up to {total:P1}");
            Assert.That(total, Is.InRange(0.88, 0.97));
            Assert.That(hitRate, Is.GreaterThan(0.12));
        }

        [Test]
        public void SimulatedSpins_MatchTheTheoreticalHitRate()
        {
            const int spins = 200_000;
            ReelStrip strip = _config.CreateReelStrip();
            List<ReelStrip> reels = Enumerable.Repeat(strip, ReelCount).ToList();
            PayoutTable payouts = _config.CreatePayoutTable();
            double expected = payouts.Rules.Sum(r => System.Math.Pow(strip.ProbabilityOf(r.Symbol), ReelCount));

            int wins = 0;
            using (var random = new CryptoRandomSource())
            {
                var machine = new SlotMachine(
                    reels, payouts, random, new Wallet(long.MaxValue / 2),
                    new ProgressiveJackpot(_config.JackpotSeed, _config.JackpotContribution, _config.MaxBet));
                for (int i = 0; i < spins; i++)
                {
                    machine.TrySpin(_config.MinBet, out SpinResult result);
                    wins += result.IsWin ? 1 : 0;
                }
            }

            // The standard error is about 0.08 %, so 0.5 % leaves no room for a random failure.
            Assert.That(wins / (double)spins, Is.EqualTo(expected).Within(0.005));
        }
    }
}
