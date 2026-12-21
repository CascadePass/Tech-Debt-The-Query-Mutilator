using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.Core.Randomness
{
    public class RandomProvider : IRandomProvider, IRandomParticipant
    {
        #region Private fields

        private readonly Random random;

        #endregion

        #region Constructors

        public RandomProvider()
        {
            this.Seed = SeedInformation.Create();
            this.random = new Random(this.Seed.Value);
            this.AvailableCharcters = new CharacterAvailability();
        }

        public RandomProvider(int? seed)
        {
            this.Seed = SeedInformation.Create(seed);
            this.random = new Random(this.Seed.Value);
            this.AvailableCharcters =new CharacterAvailability();
        }

        public RandomProvider(int? seed, CharacterAvailability characterSet)
        {
            this.Seed = SeedInformation.Create(seed);
            this.random = new Random(this.Seed.Value);
            this.AvailableCharcters = characterSet;
        }

        public RandomProvider(CharacterAvailability characterSet)
        {
            this.Seed = SeedInformation.Create();
            this.random = new Random(this.Seed.Value);
            this.AvailableCharcters = characterSet;
        }

        #endregion

        #region Properties

        public SeedInformation Seed { get; }

        private Random Random => this.random;

        public ICharacterAvailability AvailableCharcters { get; set; }

        #endregion

        #region Methods

        #region API: Get a random value

        #region Boolean

        public bool GetBool()
        {
            return this.Random.Next(0, 2) == 1;
        }

        public bool GetBool(int odds)
        {
            if (odds < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(odds), "odds must be a positive integer.");
            }

            return this.Random.Next(0, odds) == 0;
        }

        public bool GetBool(double percentage)
        {
            if (percentage < 0D || percentage > 100D)
            {
                throw new ArgumentOutOfRangeException(nameof(percentage), "percentage must be between 0 and 100.");
            }

            return this.GetNumber(0D, 100D) < percentage;
        }

        #endregion

        #region Numeric

        public short GetNumber(short minValue, short maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minValue),
                    "minValue must be less than or equal to maxValue.");
            }

            return (short)this.Random.Next(minValue, maxValue);
        }

        public int GetNumber(int minValue, int maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minValue),
                    "minValue must be less than or equal to maxValue.");
            }

            return this.Random.Next(minValue, maxValue);
        }

        public long GetNumber(long minValue, long maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minValue),
                    "minValue must be less than or equal to maxValue.");
            }

            return this.Random.NextInt64(minValue, maxValue);
        }

        public double GetNumber(double minValue, double maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minValue),
                    "minValue must be less than or equal to maxValue.");
            }

            return this.Random.NextDouble() * (maxValue - minValue) + minValue;
        }

        public float GetNumber(float minValue, float maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minValue),
                    "minValue must be less than or equal to maxValue.");
            }

            return (float)this.Random.NextDouble() * (maxValue - minValue) + minValue;
        }

        #endregion

        #region DateTime

        public DateTime GetDate(TimeSpan maximumAge)
        {
            if (maximumAge < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximumAge),
                    "maximumAge must be a positive TimeSpan.");
            }

            DateTime now = DateTime.Now;
            DateTime minimumValue = now - maximumAge;

            return this.GetDate(minimumValue, now);
        }

        public DateTime GetDate(DateTime minimumValue, DateTime maximumValue)
        {
            if (minimumValue > maximumValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minimumValue),
                    "minimumValue must be less than or equal to maximumValue.");
            }

            long ticks = this.GetNumber(
                minimumValue.Ticks,
                maximumValue.Ticks);

            return new DateTime(
                ticks,
                minimumValue.Kind);
        }

        #endregion

        #region Char (returned as string to support nullability)

        public string GetChar(CharacterType characterType)
        {
            string chars = this.GetAvailableCharacters(characterType);

            if (string.IsNullOrEmpty(chars))
            {
                return string.Empty;
            }

            char found = chars[this.Random.Next(chars.Length)];

            return found.ToString();
        }

        public string GetChar() => this.GetChar(CharacterType.Any);

        public string GetLetter() => this.GetChar(CharacterType.Letter);

        public string GetUppercaseLetter() => this.GetChar(CharacterType.UppercaseLetter);

        public string GetLowercaseLetter() => this.GetChar(CharacterType.LowercaseLetter);

        public string GetDigit() => this.GetChar(CharacterType.Digit);

        #endregion

        #region String

        public string GetString(int length) => this.GetString(length, CharacterType.Alphanumeric);

        public string GetString(int length, CharacterType characterType)
        {
            string chars = this.GetAvailableCharacters(characterType);

            if (string.IsNullOrEmpty(chars))
            {
                return string.Empty;
            }

            var stringChars = new char[length];

            for (int i = 0; i < length; i++)
            {
                stringChars[i] = chars[this.Random.Next(chars.Length)];
            }

            return new string(stringChars);
        }

        public string GetString(StringLengthOptions lengthOptions, CharacterType characterType)
        {
            int length = this.GetNumber(lengthOptions.MinimumLength, lengthOptions.MaximumLength);
            return this.GetString(length, characterType);
        }

        public string GetString(RandomTextOptions randomTextOptions)
        {
            int length = this.GetNumber(randomTextOptions.Length.MinimumLength, randomTextOptions.Length.MaximumLength);
            return this.GetString(length, randomTextOptions.CharacterType);
        }

        #endregion

        #endregion


        public T Choose<T>(params T[] args)
        {
            return this.Choose((IReadOnlyList<T>)args);
        }

        public T Choose<T>(IReadOnlyList<T> values)
        {
            ArgumentNullException.ThrowIfNull(values);

            if (values.Count == 0)
            {
                throw new ArgumentException("The collection must contain at least one item.", nameof(values));
            }

            int index = this.GetNumber(0, values.Count - 1);

            return values[index];
        }


        #region Internal utility methods

        internal string GetAvailableCharacters(CharacterType characterType)
        {
            var builder = new StringBuilder();

            if (characterType.HasFlag(CharacterType.UppercaseLetter))
            {
                builder.Append(this.AvailableCharcters.UppercaseLetters);
            }

            if (characterType.HasFlag(CharacterType.LowercaseLetter))
            {
                builder.Append(this.AvailableCharcters.LowercaseLetters);
            }

            if (characterType.HasFlag(CharacterType.Digit))
            {
                builder.Append(this.AvailableCharcters.Digits);
            }

            if (characterType.HasFlag(CharacterType.Punctuation))
            {
                builder.Append(this.AvailableCharcters.Punctuation);
            }

            if (characterType.HasFlag(CharacterType.Whitespace))
            {
                builder.Append(this.AvailableCharcters.Whitespace);
            }

            return builder.ToString();
        }

        #endregion

        #endregion
    }
}
