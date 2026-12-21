using QueryMutilator.Core;
using QueryMutilator.Core.Randomness;
using System;

namespace QueryMutilator.Tests
{
    [TestClass]
    public class SyntheticTextGeneratorTests
    {
        [TestMethod]
        [DataRow(-317)]
        [DataRow(12345)]
        [DataRow(68)]
        [DataRow(4)]
        public void MaybeWhitespace_OnlyReturnsWhitespace(int seed)
        {
            // Explicitly seed the P-RNG so each test run is identical.
            RandomProvider randomProvider = new RandomProvider(seed);
            SyntheticTextGenerator textGenerator = new SyntheticTextGenerator(randomProvider);

            int generatedEmpty = 0, generatedContent = 0, executions = 0;

            for (int i = 0; i < 100; i++)
            {
                executions += 1;
                string whitespace = textGenerator.MaybeWhitespace();

                if(string.IsNullOrEmpty(whitespace))
                {
                    generatedEmpty += 1;
                }
                else
                {
                    generatedContent += 1;
                }

                Assert.IsTrue(string.IsNullOrEmpty(whitespace) || whitespace.Length == 1 && char.IsWhiteSpace(whitespace[0]));
            }

            Console.WriteLine($"Generated empty: {generatedEmpty}, Generated content: {generatedContent}, Executions: {executions}");

            // In theory these should be very close to 50/50 but there will
            // be a tolerance and this test is about white space.  It's enough
            // to ensure both code paths happened.
            Assert.IsGreaterThan(0, generatedEmpty, "Expected empty strings returned");
            Assert.IsGreaterThan(0, generatedContent, "Expected whitespace strings returned");
        }
    }
}
