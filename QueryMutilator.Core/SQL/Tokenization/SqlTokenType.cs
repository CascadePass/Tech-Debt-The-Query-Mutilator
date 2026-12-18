namespace QueryMutilator.Core.SQL.Tokenization
{
    public enum SqlTokenType
    {
        None,

        Text,

        StringLiteral,

        Identifier,

        Comment,

        Whitespace,
    }
}
