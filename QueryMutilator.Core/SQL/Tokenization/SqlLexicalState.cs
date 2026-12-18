namespace QueryMutilator.Core.SQL.Tokenization
{
    public enum SqlLexicalState
    {
        Normal,
     
        StringLiteral,
        
        Identifier,

        Comment,
    }
}
