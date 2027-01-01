namespace QueryMutilator.Core
{
    public enum MutilationCategory
    {
        /// <summary>
        /// Changes readability without affecting execution.
        /// </summary>
        /// <example>
        /// Inject misleading comments.
        /// </example>
        Cosmetic,

        /// <summary>
        /// Changes query structure.
        /// </summary>
        /// <remarks>
        /// A structural transformation is intented not to
        /// change query results, but it can change execution
        /// plans and performance characteristics.
        /// </remarks>
        /// <example>
        /// Introduce redundant correlated subqueries.
        /// </example>
        Structural,

        /// <summary>
        /// Deliberately changes behavior.
        /// </summary>
        /// <example>
        /// Introduce time-dependent failures.
        /// </example>
        Destructive
    }

}
