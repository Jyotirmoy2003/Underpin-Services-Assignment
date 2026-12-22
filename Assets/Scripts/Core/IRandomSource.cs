namespace SlotGame.Core
{
    /// <summary>
    /// Source of random integers. Abstracted so tests can replace it with a scripted
    /// sequence and check exact outcomes.
    /// </summary>
    public interface IRandomSource
    {
        /// <summary>Returns a uniformly distributed integer in the range [0, maxExclusive).</summary>
        int NextInt(int maxExclusive);
    }
}
