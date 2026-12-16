using QueryMutilator.Core.Randomness;
using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.Tests.Randomness
{
    [TestClass]
    public class SeedInformationTests
    {
        [TestMethod]
        public void Create_GeneratesImplicitSeed()
        {
            var created = SeedInformation.Create();

            Assert.IsNotNull(created);
            Assert.AreEqual(SeedAssignmentMechanism.Implicit, created.Origin);
        }

        [TestMethod]
        public void Create_WithSeed_UsesExplicitOrigin()
        {
            var created = SeedInformation.Create(123456);

            Assert.IsNotNull(created);
            Assert.AreEqual(SeedAssignmentMechanism.Explicit, created.Origin);
        }

        [TestMethod]
        public void Create_WithNullSeed_UsesImplicitOrigin()
        {
            var created = SeedInformation.Create(null);

            Assert.IsNotNull(created);
            Assert.AreEqual(SeedAssignmentMechanism.Implicit, created.Origin);
        }

        [TestMethod]
        public void Create_WithSeed_PreservesValue()
        {
            int seed = 1234;
            var created = SeedInformation.Create(seed);

            Assert.IsNotNull(created);
            Assert.AreEqual(seed, created.Value);
        }
    }
}
