using QueryMutilator.Core.SQL.Tokenization;
using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.Core.Tests.SQL.Tokenization
{
    [TestClass]
    public class SqlTokenizerSanityTests : CoreTestBase
    {
        public SqlTokenizerSanityTests(TestContext testContext) : base(testContext) { }

        [TestMethod]
        public void Tokenize_EmptyString_ReturnsEmptyList()
        {
            var parser = new SqlTokenizer();

            List<SqlToken> tokens = parser.Tokenize(string.Empty);

            Assert.IsNotNull(tokens);
            Assert.IsEmpty(tokens);
        }

        [TestMethod]
        public void Tokenize_NullString_ThrowsArgumentNullException()
        {
            var parser = new SqlTokenizer();
            Assert.Throws<ArgumentNullException>(() => parser.Tokenize(null));
        }

        [TestMethod]
        public void Tokenize_PreservesSourceString()
        {
            string input = "Select * From sys.objects;";

            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(input);

            Assert.IsNotNull(tokens);
            Assert.IsGreaterThanOrEqualTo(1, tokens.Count);
            Assert.AreEqual(input, tokens[0].SourceText);
        }

        /// <summary>
        /// Verifies that a query can be tokenized into multiple pieces and
        /// reconstructed without losing or modifying the original text.
        /// </summary>
        [TestMethod]
        public void Tokenize_IsReversible_RoundTrip()
        {
            string input = "Select * From sys.objects;";

            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(input);

            Assert.IsNotNull(tokens);

            if (tokens.Count <= 1)
            {
                Assert.Inconclusive("This test requires multiple tokens to reconstruct.");
            }

            StringBuilder stringBuilder = new();
            foreach (var token in tokens)
            {
                stringBuilder.Append(token.Text);
            }

            var reconstructedInput = stringBuilder.ToString();

            if (!string.Equals(input, reconstructedInput))
            {
                // Unit tests are also for debugging.

                this.WriteLine("FAIL: Tokenize_IsReversible_RoundTrip");
                this.WriteLine($"Input: {input}");
                this.WriteLine($"Output: {reconstructedInput}");
                this.WriteTokens(tokens);
            }

            Assert.AreEqual(input, reconstructedInput);
        }
    }
}
