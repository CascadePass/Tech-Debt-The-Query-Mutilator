namespace QueryMutilator.App
{
    /// <summary>
    /// Represents the application's catalogue of glyphs.
    /// </summary>
    /// <remarks>
    /// All glyphs in Tech Debt: The Query Mutilator are
    /// Segoe MDL2 Assets, for easier Windows 10 compatibility.
    /// </remarks>
    public static class TechDebtGlyph
    {
        #region File

        /// <summary>
        /// Gets a character code representing File -> New.
        /// </summary>
        public const string NewFile = "\uE160";

        /// <summary>
        /// Gets a character code representing File -> Open.
        /// </summary>
        public const string OpenFile = "\uE188";

        /// <summary>
        /// Gets a character code representing File -> Save.
        /// </summary>
        public const string SaveFile = "\uE105";

        #endregion

        #region Mutilations

        public const string RemoveWhitespace = "\uE123";

        public const string AddWhitespace = "\uE18A";

        public const string RemoveComments = "\uE134";

        public const string AddComments = "\uE15F";

        #endregion

        public const string Snapshot = "\uE114";

        public const string DatabaseSchema = "\uE965"; // replace this

        public const string Expander = "\uE00F";
    }
}
