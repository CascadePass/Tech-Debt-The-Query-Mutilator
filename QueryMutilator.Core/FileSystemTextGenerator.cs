using QueryMutilator.Core.Randomness;
using System;
using System.Text;

namespace QueryMutilator.Core
{
    public class FileSystemTextGenerator : SyntheticTextGenerator
    {
        #region Constructors

        public FileSystemTextGenerator() : base()
        {
        }

        public FileSystemTextGenerator(int randomSeed) : base(randomSeed)
        {
        }

        public FileSystemTextGenerator(IRandomProvider randomGenerator) : base(randomGenerator)
        {
        }

        #endregion

        #region Filename

        public string MaybeFilename() => this.Maybe() ? this.GenerateFilename() : string.Empty;

        public string MaybeFilename(int odds) => this.Maybe(odds) ? this.GenerateFilename() : string.Empty;

        public string MaybeFilename(double percentage) => this.Maybe(percentage) ? this.GenerateFilename() : string.Empty;

        public string GenerateFilename()
        {
            return this.GenerateFilename(80D);
        }

        public string GenerateFilename(double percentageChanceOfIncludingExtension)
        {
            if (this.Maybe(percentageChanceOfIncludingExtension))
            {
                return this.GenerateFilename(true);
            }

            return this.GenerateFilename(false);
        }

        public string GenerateFilename(bool includeExtension)
        {
            StringBuilder result = new();

            result.Append(this.RandomProvider.GetString(StringLengthOptions.ShortWordlike, CharacterType.Alphanumeric));

            if (includeExtension)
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
    }
}
