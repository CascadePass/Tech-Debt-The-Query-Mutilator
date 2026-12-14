namespace QueryMutilator.Core
{
    public class ScriptingLanguage
    {
        public string Name { get; set; }

        public bool IsWhitespaceSemantic { get; set; }

        public bool IsCaseSensitive { get; set; }

        public bool AreCommentsAllowed { get; set; }

        public bool AreMultilineCommentsAllowed { get; set; }

        public static ScriptingLanguage TSQL => new ScriptingLanguage
        {
            Name = "T-SQL",
            IsWhitespaceSemantic = false,
            IsCaseSensitive = false,
            AreCommentsAllowed = true,
            AreMultilineCommentsAllowed = true,
        };
    }
}
