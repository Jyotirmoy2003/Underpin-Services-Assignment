using System;
using System.Security.Cryptography;

namespace SlotGame.Core
{
    /// <summary>
    /// Cryptographically secure random numbers. Unlike UnityEngine.Random there is no seed
    /// a player could recover, so past spins say nothing about future ones.
    /// </summary>
    public sealed class CryptoRandomSource : IRandomSource, IDisposable
    {
        private const ulong UIntRange = 1UL << 32;

        private readonly RandomNumberGenerator _generator = RandomNumberGenerator.Create();
        private readonly byte[] _buffer = new byte[sizeof(uint)];

        public int NextInt(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "Must be greater than zero.");
            }

            // A plain "value % max" favours small results whenever 2^32 is not a multiple of max.
            // Rejecting values above the largest exact multiple keeps every result equally likely.
            ulong limit = UIntRange - UIntRange % (ulong)maxExclusive;
            uint value;
            do
            {
                _generator.GetBytes(_buffer);
                value = BitConverter.ToUInt32(_buffer, 0);
            }
            while (value >= limit);

            return (int)(value % (uint)maxExclusive);
        }

        public void Dispose() => _generator.Dispose();
    }
}
