using QueryMutilator.Core.Parser;
using System;
using System.Collections.Generic;

namespace QueryMutilator.Tests
{
    [TestClass]
    public class SqlTokenizerTests
    {
        #region Sanity Check Tests

        [TestMethod]
        public void Parse_EmptyString_ReturnsEmptyList()
        {
            var parser = new SqlTokenizer();

            List<SqlToken> tokens = parser.Tokenize(string.Empty);

            Assert.IsNotNull(tokens);
            Assert.IsEmpty(tokens);
        }

        [TestMethod]
        public void Parse_NullString_ThrowsArgumentNullException()
        {
            var parser = new SqlTokenizer();
            Assert.Throws<ArgumentNullException>(() => parser.Tokenize(null));
        }

        #endregion

        [TestMethod]
        public void Parse_WhitespaceOnly_ReturnsWhitespaceToken()
        {
            // Is this really the desired behavior or should I call string.split before tokenizing?

            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize("   ");

            Assert.IsNotNull(tokens);
            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[0].Type);
            Assert.AreEqual("   ", tokens[0].Text);
        }

        [TestMethod]
        public void Parse_StringLiteral_ReturnsStringLiteralToken()
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize("'hello world'");

            Assert.IsNotNull(tokens);
            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.StringLiteral, tokens[0].Type);
            Assert.AreEqual("'hello world'", tokens[0].Text);
        }

        [TestMethod]
        public void Simple_Query_Is_Split_Correctly()
        {
            var parser = new SqlTokenizer();

            var tokens = parser.Tokenize("Select SomeColumn From SomeTable");

            // Expected result:
            // 1: Select
            // 2: (space)
            // 3: SomeColumn
            // 4: (space)
            // 5: From
            // 6: (space)
            // 7: SomeTable

            Assert.HasCount(7, tokens);
        }

        [TestMethod]
        public void Simple_Query_With_Underscores_In_Names()
        {
            var parser = new SqlTokenizer();

            var tokens = parser.Tokenize("Select Some_Column From Some_Table");

            // Expected result:
            // 1: Select
            // 2: (space)
            // 3: Some_Column
            // 4: (space)
            // 5: From
            // 6: (space)
            // 7: Some_Table

            Assert.HasCount(7, tokens);
        }

        [TestMethod]
        public void Parse_BracketedIdentifier_ReturnsIdentifierToken()
        {
            var parser = new SqlTokenizer();

            var tokens = parser.Tokenize("SELECT [Order Details]");

            Assert.Contains(t => t.Type == SqlTokenType.Identifier, tokens);
        }
    }
}
