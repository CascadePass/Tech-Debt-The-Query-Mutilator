namespace QueryMutilator.Core.Randomness
{
    public class CharacterAvailability : ICharacterAvailability
    {
        public CharacterAvailability()
        {
            this.UppercaseLetters = new("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            this.LowercaseLetters = new("abcdefghijklmnopqrstuvwxyz");
            this.Digits = new("0123456789");

            this.Whitespace = new(" \t\n\r");
            this.Punctuation = new("!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~");
        }

        public string UppercaseLetters { get; set; }

        public string LowercaseLetters { get; set; }

        public string Digits { get; set; }

        public string Alphanumeric => new(
                UppercaseLetters +
                LowercaseLetters +
                Digits);

        public string Whitespace { get; set; }

        public string Punctuation { get; set; }
    }
}
