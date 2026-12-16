namespace QueryMutilator.Core.Randomness
{
    public interface ICharacterAvailability
    {
        string Alphanumeric { get; }
        string Digits { get; set; }
        string LowercaseLetters { get; set; }
        string Punctuation { get; set; }
        string UppercaseLetters { get; set; }
        string Whitespace { get; set; }
    }
}