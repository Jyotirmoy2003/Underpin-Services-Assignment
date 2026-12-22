using System.Collections.Generic;
using SlotGame.Core;

namespace SlotGame.Tests
{
    /// <summary>Returns a prepared list of numbers, so a test can choose where the reels stop.</summary>
    internal sealed class ScriptedRandomSource : IRandomSource
    {
        private readonly Queue<int> _values;

        public ScriptedRandomSource(params int[] values) => _values = new Queue<int>(values);

        public int NextInt(int maxExclusive) => _values.Dequeue();
    }
}
