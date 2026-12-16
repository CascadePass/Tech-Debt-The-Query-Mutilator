namespace QueryMutilator.Core.Randomness
{
    /// <summary>
    /// Describes how a generation seed was assigned.
    /// </summary>
    public enum SeedAssignmentMechanism
    {
        /// <summary>
        /// The seed was generated automatically by the system.
        /// </summary>
        Implicit,

        /// <summary>
        /// The seed was provided explicitly by a caller.
        /// </summary>
        Explicit,
    }
}
