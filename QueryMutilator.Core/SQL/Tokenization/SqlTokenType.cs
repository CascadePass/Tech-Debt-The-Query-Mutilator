namespace QueryMutilator.Core.SQL.Tokenization
{
    public enum SqlTokenType
    {
        None,

        Text,

        KeyWord,

        StringLiteral,

        Identifier,

        Comment,

        Whitespace,

        Punctuation,

        Operator,
    }
}
