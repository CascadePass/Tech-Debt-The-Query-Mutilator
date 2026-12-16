using System.Diagnostics;

namespace Assumption.Tests
{
    [TestClass]
    public sealed class WhitespaceAssumptionTests
    {
        [TestMethod]
        [DataRow(" ")]
        [DataRow("\t")]
        [DataRow("\n")]
        [DataRow("                                                          ")]
        [DataRow("                                                          " + "\r\n\t               ")]
        [DataRow("Benchmark")]
        [DataRow(" Benchmark")]
        [DataRow(" \t\r\n \t\r\n \t\r\n \t\r\n \t\r\n \t\r\n \t\r\n \t\r\n \t\r\n \t\r\n \t\r\n \t\r\nBenchmark")]
        [TestCategory("Benchmark")]
        public void IsNullOrWhitespace_Is_Fast(string input)
        {
            int iterations = 1000000;
            Stopwatch stopwatch = Stopwatch.StartNew();

            for(int i = 0; i < iterations; i++)
            {
                bool result = string.IsNullOrWhiteSpace(input);
            }

            stopwatch.Stop();

            var bcl_implementation = stopwatch.ElapsedMilliseconds;

            stopwatch.Restart();

            for (int i = 0; i < iterations; i++)
            {
                bool result = true;

                foreach (char c in input)
                {
                    if (!char.IsWhiteSpace(c))
                    {
                        result = false;
                        break;
                    }
                }
            }

            var manual = stopwatch.ElapsedMilliseconds;

            Console.WriteLine($"IsNullOrWhiteSpace took {bcl_implementation}, manual took {manual} over {iterations:N} iterations.");
            Assert.IsTrue(bcl_implementation <= manual);
        }

        [TestMethod]
        public void Tab_Is_Whitespace()
        {
            Assert.IsTrue(string.IsNullOrWhiteSpace("\t"));
        }

        [TestMethod]
        public void Newline_Is_Whitespace()
        {
            Assert.IsTrue(string.IsNullOrWhiteSpace("\n"));
        }

        [TestMethod]
        public void CarrageReturn_Is_Whitespace()
        {
            Assert.IsTrue(string.IsNullOrWhiteSpace("\r"));
        }


        [TestMethod]
        public void CR_LF_Is_Whitespace()
        {
            Assert.IsTrue(string.IsNullOrWhiteSpace("\r\n"));
        }
    }
}
