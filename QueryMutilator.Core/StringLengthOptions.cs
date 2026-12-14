namespace QueryMutilator.Core
{
    public class StringLengthOptions
    {
        public int MinimumLength { get; set; }

        public int MaximumLength { get; set; }

        public static StringLengthOptions FileExtensionLike => new() { MinimumLength = 2, MaximumLength = 4 };

        public static StringLengthOptions ShortWordlike => new() { MinimumLength = 3, MaximumLength = 8 };
    }
}
