namespace SlotGame.Core
{
    /// <summary>Every symbol that can appear on a reel.</summary>
    /// <remarks>Values are serialized in assets, so append new symbols instead of reordering.</remarks>
    public enum SymbolId
    {
        Cherry = 0,
        Bell = 1,
        Bar = 2,
        Seven = 3
    }
}
