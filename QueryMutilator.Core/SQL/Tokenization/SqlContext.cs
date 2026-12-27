namespace QueryMutilator.Core.SQL.Tokenization
{
    public enum SqlContext
    {
        Unknown,
        SelectList,
        FromClause,
        JoinCondition,
        WhereClause,
        GroupByClause,
        OrderByClause
    }
}
