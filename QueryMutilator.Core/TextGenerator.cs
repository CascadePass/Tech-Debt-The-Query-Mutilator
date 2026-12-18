using QueryMutilator.Core.Randomness;
using System;
using System.Text;

namespace QueryMutilator.Core
{
    public class SyntheticTextGenerator : IRandomParticipant
    {
        #region Constructors

        public SyntheticTextGenerator()
        {
            this.RandomProvider = new RandomProvider();
        }

        public SyntheticTextGenerator(int randomSeed)
        {
            this.RandomProvider = new RandomProvider(randomSeed);
        }

        public SyntheticTextGenerator(IRandomProvider randomGenerator)
        {
            this.RandomProvider = randomGenerator;
        }

        #endregion

        #region Properties

        internal IRandomProvider RandomProvider { get; }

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

        #region Filename

        public string MaybeFilename() => this.Maybe() ? this.GenerateFilename() : string.Empty;

        public string MaybeFilename(int odds) => this.Maybe(odds) ? this.GenerateFilename() : string.Empty;

        public string MaybeFilename(double percentage) => this.Maybe(percentage) ? this.GenerateFilename() : string.Empty;

        public string GenerateFilename()
        {
            StringBuilder result = new();

            result.Append(this.RandomProvider.GetString(StringLengthOptions.ShortWordlike, CharacterType.Alphanumeric));

            // 80% of the time, add a file extension.
            // Extensionless files are allowed, but rare in practice.
            if (this.Maybe(80D))
            {
                result.Append('.');
                result.Append(this.GenerateFileExtension());
            }

            return result.ToString();
        }

        public string GenerateFileExtension()
        {
            StringBuilder result = new();

            result.Append(this.RandomProvider.GetString(StringLengthOptions.FileExtensionLike, CharacterType.LowercaseLetter));

            // Occasionally add a digit to the file extension, e.g. ".mp3" or ".html5".
            if (this.Maybe(3))
            {
                result.Append(this.RandomProvider.GetChar(CharacterType.Digit));
            }

            return result.ToString();
        }

        #endregion

        #region File Path

        public string MaybeFilePath() => this.Maybe() ? this.GenerateFilePath() : string.Empty;

        public string MaybeFilePath(int odds) => this.Maybe(odds) ? this.GenerateFilePath() : string.Empty;

        public string MaybeFilePath(double percentage) => this.Maybe(percentage) ? this.GenerateFilePath() : string.Empty;

        public string GenerateFilePath()
        {
            throw new NotImplementedException();
        }

        #endregion

        #endregion
    }
}
