namespace QueryMutilator.Core.SQL.Tokenization
{
    public enum SqlTokenType
    {
        None,

        Instruction,

        StringLiteral,

        Identifier,

        Comment,

        Whitespace,
    }
}
