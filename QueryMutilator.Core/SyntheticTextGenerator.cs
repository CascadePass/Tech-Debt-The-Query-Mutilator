using QueryMutilator.Core.Randomness;
using System;

namespace QueryMutilator.Core
{
    public class SyntheticTextGenerator : IRandomParticipant
    {
        #region Constructors

        public SyntheticTextGenerator()
        {
            this.RandomProvider = new RandomProvider();
        }

        public SyntheticTextGenerator(int? randomSeed)
        {
            this.RandomProvider = new RandomProvider(randomSeed);
        }

        public SyntheticTextGenerator(IRandomProvider randomGenerator)
        {
            ArgumentNullException.ThrowIfNull(randomGenerator);
            
            this.RandomProvider = randomGenerator;
        }

        #endregion

        #region Properties

        internal IRandomProvider RandomProvider { get; init; }

        public SeedInformation Seed => this.RandomProvider.Seed;

        #endregion

        #region Methods

        #region Control Flow

        public bool Maybe() => this.RandomProvider.GetBool();

        public bool Maybe(int odds) => this.RandomProvider.GetBool(odds);

        public bool Maybe(double percentage)
        {
            if (percentage < 0D || percentage > 100D)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(percentage),
                    "percentage must be between 0 and 100.");
            }

            return this.RandomProvider.GetBool(percentage);
        }

        public bool Maybe(GeneratedTextOptionsBase probability)
        {
            return this.Maybe(probability.Probability);
        }

        #endregion

        #region Whitespace

        public string MaybeWhitespace() => this.Maybe() ? this.RandomProvider.GetChar(CharacterType.Whitespace).ToString() : string.Empty;

        public string MaybeWhitespace(int odds) => this.Maybe(odds) ? this.RandomProvider.GetChar(CharacterType.Whitespace).ToString() : string.Empty;

        public string MaybeWhitespace(double percentage) => this.Maybe(percentage) ? this.RandomProvider.GetChar(CharacterType.Whitespace).ToString() : string.Empty;

        #endregion

        #region Newline

        public string MaybeNewline() => this.Maybe() ? Environment.NewLine : string.Empty;

        public string MaybeNewline(int odds) => this.Maybe(odds) ? Environment.NewLine : string.Empty;

        public string MaybeNewline(double percentage) => this.Maybe(percentage) ? Environment.NewLine : string.Empty;

        #endregion

        #endregion
    }
}
