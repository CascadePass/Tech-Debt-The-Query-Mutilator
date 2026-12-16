using QueryMutilator.Core.SQL.Tokenization;
using System;
using System.Collections.Generic;

namespace QueryMutilator.Core.Tests.SQL.Tokenization
{
    [TestClass]
    public class SqlTokenizerTests
    {
        #region Sanity Check Tests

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
            Assert.AreEqual(input, tokens[0].FullText);
        }

        #endregion

        [TestMethod]
        public void Tokenize_WhitespaceOnly_ReturnsWhitespaceToken()
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize("   ");

            Assert.IsNotNull(tokens);
            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[0].Type);
            Assert.AreEqual("   ", tokens[0].Text);
        }

        [TestMethod]
        public void Tokenize_StringLiteral_ReturnsStringLiteralToken()
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize("'hello world'");

            Assert.IsNotNull(tokens);
            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.StringLiteral, tokens[0].Type);
            Assert.AreEqual("'hello world'", tokens[0].Text);
        }

        [TestMethod]
        public void Tokenize_StringLiteralWithEscapedChar_ReturnsStringLiteralToken()
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize("'Fred''s Lake'");

            Assert.IsNotNull(tokens);
            Assert.HasCount(2, tokens);
            Assert.AreEqual(SqlTokenType.StringLiteral, tokens[0].Type);
            Assert.AreEqual("'Fred''s Lake'", tokens[0].Text);
        }

        [TestMethod]
        public void Tokenize_BracketedIdentifier_ReturnsIdentifierToken()
        {
            var parser = new SqlTokenizer();

            var tokens = parser.Tokenize("SELECT [Order Details]");

            Assert.Contains(t => t.Type == SqlTokenType.Identifier, tokens);
        }

        [TestMethod]
        public void Tokenize_QuotedIdentifier_ReturnsIdentifierToken()
        {
            var parser = new SqlTokenizer();

            var tokens = parser.Tokenize("SELECT \"Order Details\"");

            Assert.Contains(t => t.Type == SqlTokenType.Identifier, tokens);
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
    }
}
