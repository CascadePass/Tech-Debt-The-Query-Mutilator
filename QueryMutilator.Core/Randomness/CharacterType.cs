using System;

namespace QueryMutilator.Core.Randomness
{
    [Flags]
    public enum CharacterType
    {
        None = 0,

        UppercaseLetter = 1,
        LowercaseLetter = 2,

        Digit = 4,
        Punctuation = 8,
        Symbol = 16,
        Whitespace = 32,
        Extended = 64,

        Letter = UppercaseLetter | LowercaseLetter,

        Alphanumeric = Letter | Digit,

        Any = Letter | Digit | Punctuation | Symbol | Whitespace | Extended
    }
}
