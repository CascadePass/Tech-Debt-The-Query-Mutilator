using System;

namespace QueryMutilator.Core.Randomness
{
    /// <summary>
    /// Represents the seed used for a generation operation, including both the
    /// numeric seed value and information about how it was assigned.
    /// </summary>
    /// <remarks>
    /// This information allows generation runs to be reproduced and provides
    /// metadata that can be surfaced to callers or user interfaces.
    /// </remarks>
    public sealed class SeedInformation
    {
        /// <summary>
        /// Hides the parameterless constructor from callers.
        /// </summary>
        private SeedInformation() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="SeedInformation"/> class
        /// using the specified seed value and assignment mechanism.
        /// </summary>
        /// <param name="seedValue">
        /// The numeric seed value used to initialize a pseudo-random number generator.
        /// </param>
        /// <param name="origin">
        /// Indicates whether the seed was provided explicitly by a caller or
        /// generated automatically.
        /// </param>
        public SeedInformation(int seedValue, SeedAssignmentMechanism origin)
        {
            this.Value = seedValue;
            this.Origin = origin;
        }

        /// <summary>
        /// Gets the numeric seed value used during generation.
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Gets information describing how the seed was assigned.
        /// </summary>
        public SeedAssignmentMechanism Origin { get; }

        /// <summary>
        /// Creates a new seed using a randomly generated value.
        /// </summary>
        /// <returns>
        /// A <see cref="SeedInformation"/> instance whose origin is
        /// <see cref="SeedAssignmentMechanism.Implicit"/>.
        /// </returns>
        public static SeedInformation Create()
        {
            int seedValue = Random.Shared.Next();
            SeedInformation created = new(seedValue, SeedAssignmentMechanism.Implicit);

            return created;
        }

        /// <summary>
        /// Creates a new <see cref="SeedInformation"/> instance from the supplied
        /// seed value.
        /// </summary>
        /// <param name="seedValue">
        /// The caller-supplied seed value. If <c>null</c>, a seed is generated
        /// automatically.
        /// </param>
        /// <returns>
        /// A <see cref="SeedInformation"/> instance whose origin reflects whether
        /// the seed was supplied explicitly or generated implicitly.
        /// </returns>
        public static SeedInformation Create(int? seedValue)
        {
            int seed = seedValue ?? Random.Shared.Next();

            var origin =
                seedValue.HasValue
                    ? SeedAssignmentMechanism.Explicit
                    : SeedAssignmentMechanism.Implicit;

            SeedInformation seedInfo = new(seed, origin);

            return seedInfo;
        }
    }
}
