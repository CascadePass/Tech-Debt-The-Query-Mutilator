using QueryMutilator.Core.Randomness;
using System;

namespace Statistical.Tests
{
    [TestClass]
    public class RandomProviderTests
    {
        [TestMethod]
        [DataRow(int.MinValue)]
        [DataRow(-4)]
        [DataRow(-1)]
        [DataRow(1)]
        [DataRow(4)]
        [DataRow(12345)]
        [DataRow(int.MaxValue)]
        public void GetBool_Default(int seed)
        {
            RandomProvider randomProvider = new RandomProvider(seed);

            int trueCount = 0, falseCount = 0, executions = 0;

            for (int i = 0; i < 1000; i++)
            {
                executions += 1;
                bool result = randomProvider.GetBool();

                if (result)
                {
                    trueCount += 1;
                }
                else
                {
                    falseCount += 1;
                }
            }

            int diff = Math.Abs(trueCount - falseCount);
            var percentageDiff = (double)diff / executions * 100;

            Assert.IsLessThan(10, percentageDiff);
        }

        [TestMethod]
        [DataRow(int.MinValue)]
        [DataRow(-4000)]
        [DataRow(-100)]
        [DataRow(100)]
        [DataRow(4000)]
        [DataRow(12345)]
        [DataRow(int.MaxValue)]
        public void GetBool_Odds(int seed)
        {
            RandomProvider randomProvider = new RandomProvider(seed);

            int trueCount = 0, falseCount = 0, executions = 0;

            for (int i = 0; i < 1000; i++)
            {
                executions += 1;
                bool result = randomProvider.GetBool(2);

                if (result)
                {
                    trueCount += 1;
                }
                else
                {
                    falseCount += 1;
                }
            }

            int diff = Math.Abs(trueCount - falseCount);
            var percentageDiff = (double)diff / executions * 100;

            Assert.IsLessThan(10, percentageDiff);
        }

        [TestMethod]
        [DataRow(int.MinValue)]
        [DataRow(-4)]
        [DataRow(-1)]
        [DataRow(1)]
        [DataRow(4)]
        [DataRow(12345)]
        [DataRow(int.MaxValue)]
        public void GetBool_Percentage(int seed)
        {
            RandomProvider randomProvider = new RandomProvider(seed);

            int trueCount = 0, falseCount = 0, executions = 0;

            for (int i = 0; i < 1000; i++)
            {
                executions += 1;
                bool result = randomProvider.GetBool(50D);

                if (result)
                {
                    trueCount += 1;
                }
                else
                {
                    falseCount += 1;
                }
            }

            int diff = Math.Abs(trueCount - falseCount);
            var percentageDiff = (double)diff / executions * 100;

            Assert.IsLessThan(10, percentageDiff);
        }
    }
}
