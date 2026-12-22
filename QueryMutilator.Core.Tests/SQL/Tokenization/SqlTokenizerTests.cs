using QueryMutilator.Core.SQL.Tokenization;
using System.Linq;

namespace QueryMutilator.Core.Tests.SQL.Tokenization
{
    [TestClass]
    public class SqlTokenizerTests : CoreTestBase
    {
        public SqlTokenizerTests(TestContext testContext) : base(testContext) { }

        [TestMethod]
        [DataRow(" ")]
        [DataRow("\t")]
        [DataRow("\r\n")]
        [DataRow("   \r\n\t")]
        public void Tokenize_WhitespaceOnly_CharactersAreRecognized(string whitespaceText)
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(whitespaceText);

            Assert.IsNotNull(tokens);
            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[0].Type);
            Assert.AreEqual(whitespaceText, tokens[0].Text);
        }

        /// <summary>
        /// Verifies that consecutive whitespace characters are grouped
        /// into a single token without modifying their contents.
        /// </summary>
        [TestMethod]
        [DataRow("  ")]
        [DataRow("\t\t")]
        [DataRow("\r\n")]
        [DataRow(" \t")]
        public void Tokenize_WhitespaceOnly_CharactersAreGrouped(string whitespaceText)
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(whitespaceText);

            Assert.IsNotNull(tokens);

            // There are 2 whitespace characters, that should NOT result in 2 tokens.
            Assert.AreNotEqual(whitespaceText.Length, tokens.Count);
        }

        /// <summary>
        /// This test proves the input is not being trimmed.  It should
        /// be preserved exactly.
        /// </summary>
        [TestMethod]
        public void Tokenize_Preserves_LeadingAndTrailing_Whitespace()
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize("\tSelect\r\n\t");

            Assert.IsNotNull(tokens);

            if (tokens.Count != 3)
            {
                this.WriteLine("FAIL Tokenize_Preserves_LeadingAndTrailing_Whitespace");
                this.WriteTokens(tokens);
            }

            Assert.HasCount(3, tokens, "Expected 3 tokens:  (Whitespace), (Select), (Whitespace)");

            Assert.AreEqual(SqlTokenType.Whitespace, tokens[0].Type);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[1].Type);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[2].Type);

            Assert.AreEqual("\t", tokens[0].Text);
            Assert.AreEqual("Select", tokens[1].Text);
            Assert.AreEqual("\r\n\t", tokens[2].Text);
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

        /// <summary>
        /// SQL uses apostrophe characters to denote string literals, and
        /// two in a row to escape a single apostrophe into the string.
        /// <see cref="SqlTokenizer"/> must process this correctly.
        /// </summary>
        [TestMethod]
        public void Tokenize_StringLiteralWithEscapedChar_ReturnsStringLiteralToken()
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize("SELECT 'Fred''s Lake' AS Destination");

            Assert.IsNotNull(tokens);

            if (tokens.Count != 7)
            {
                this.WriteLine("FAIL Tokenize_StringLiteralWithEscapedChar_ReturnsStringLiteralToken");
                this.WriteTokens(tokens);
            }

            Assert.HasCount(7, tokens);

            Assert.AreEqual(SqlTokenType.Instruction, tokens[0].Type);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[1].Type);
            Assert.AreEqual(SqlTokenType.StringLiteral, tokens[2].Type);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[3].Type);

            Assert.AreEqual("'Fred''s Lake'", tokens[2].Text);
        }

        [TestMethod]
        [DataRow("N'Hello'")]
        [DataRow("N''")]
        [DataRow("N'Fred''s Lake'")]
        [DataRow("N'/* Not a comment */'")]
        [DataRow("N'-- Not a comment'")]
        public void Tokenize_UnicodeStringLiteral_ReturnsSingleToken(string input)
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(input);

            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.StringLiteral, tokens[0].Type);
            Assert.AreEqual(input, tokens[0].Text);
        }

        [TestMethod]
        public void Tokenize_UnicodeLiteralAfterParenthesis_PreservesPrefix()
        {
            var parser = new SqlTokenizer();

            var tokens = parser.Tokenize("SELECT(N'Hello')");

            Assert.HasCount(3, tokens);
            Assert.AreEqual("SELECT(", tokens[0].Text);
            Assert.AreEqual("N'Hello'", tokens[1].Text);
            Assert.AreEqual(SqlTokenType.StringLiteral, tokens[1].Type);
            Assert.AreEqual(")", tokens[2].Text);
        }

        [TestMethod]
        public void Tokenize_BracketedIdentifier_ReturnsIdentifierToken()
        {
            var sqlText = "SELECT [Order Details]";
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(sqlText);

            if (!tokens.Any(t => t.Type == SqlTokenType.Identifier))
            {
                this.WriteLine("FAIL Tokenize_BracketedIdentifier_ReturnsIdentifierToken");
                this.WriteLine(sqlText);
                this.WriteTokens(tokens);
            }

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
        public void Tokenize_SimpleQuery_ReturnsExpectedTokens()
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

            if (tokens is not null && tokens.Count != 7)
            {
                this.WriteLine("FAIL Tokenize_SimpleQuery_ReturnsExpectedTokens");
                this.WriteTokens(tokens);
            }

            Assert.HasCount(7, tokens);

            Assert.AreEqual("Select", tokens[0].Text);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[0].Type);

            Assert.AreEqual(" ", tokens[1].Text);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[1].Type);

            Assert.AreEqual("SomeColumn", tokens[2].Text);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[2].Type);

            Assert.AreEqual(" ", tokens[3].Text);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[3].Type);

            Assert.AreEqual("From", tokens[4].Text);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[4].Type);

            Assert.AreEqual(" ", tokens[5].Text);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[5].Type);

            Assert.AreEqual("SomeTable", tokens[6].Text);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[6].Type);
        }

        [TestMethod]
        public void Simple_Query_With_Underscores_In_Names()
        {
            var parser = new SqlTokenizer();

            var tokens = parser.Tokenize("Select Some_Column From Some_Table");

            if (tokens is not null && tokens.Count != 7)
            {
                this.WriteLine("FAIL Simple_Query_With_Underscores_In_Names");
                this.WriteTokens(tokens);
            }

            Assert.HasCount(7, tokens);

            Assert.AreEqual("Select", tokens[0].Text);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[0].Type);

            Assert.AreEqual(" ", tokens[1].Text);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[1].Type);

            Assert.AreEqual("Some_Column", tokens[2].Text);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[2].Type);

            Assert.AreEqual(" ", tokens[3].Text);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[3].Type);

            Assert.AreEqual("From", tokens[4].Text);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[4].Type);

            Assert.AreEqual(" ", tokens[5].Text);
            Assert.AreEqual(SqlTokenType.Whitespace, tokens[5].Type);

            Assert.AreEqual("Some_Table", tokens[6].Text);
            Assert.AreEqual(SqlTokenType.Instruction, tokens[6].Type);
        }

        [TestMethod]
        [DataRow("-- Hello")]
        [DataRow("--")]
        [DataRow("-- SELECT * FROM sys.objects")]
        public void Tokenize_SingleLineComment_ReturnsCommentToken(string input)
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(input);

            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.Comment, tokens[0].Type);
            Assert.AreEqual(input, tokens[0].Text);
        }

        [TestMethod]
        [DataRow("-- Comment\nSELECT", "\n")]
        [DataRow("-- Comment\rSELECT", "\r")]
        [DataRow("-- Comment\r\nSELECT", "\r\n")]
        public void Tokenize_SingleLineComment_PreservesLineEnding(string input, string expectedWhitespace)
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(input);

            Assert.HasCount(3, tokens);

            Assert.AreEqual(SqlTokenType.Comment, tokens[0].Type);
            Assert.AreEqual("-- Comment", tokens[0].Text);

            Assert.AreEqual(SqlTokenType.Whitespace, tokens[1].Type);
            Assert.AreEqual(expectedWhitespace, tokens[1].Text);

            Assert.AreEqual(SqlTokenType.Instruction, tokens[2].Type);
            Assert.AreEqual("SELECT", tokens[2].Text);
        }        

        [TestMethod]
        public void Tokenize_NestedBlockComments_ReturnsSingleCommentToken()
        {
            string input = "/* Outer /* Inner */ Outer */";

            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(input);

            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.Comment, tokens[0].Type);
            Assert.AreEqual(input, tokens[0].Text);
        }

        [TestMethod]
        public void Tokenize_NestedBlockComment_ResumesTokenization()
        {
            string input = "/* Outer /* Inner */ Outer */SELECT";

            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(input);

            Assert.HasCount(2, tokens);

            Assert.AreEqual(SqlTokenType.Comment, tokens[0].Type);
            Assert.AreEqual("/* Outer /* Inner */ Outer */", tokens[0].Text);

            Assert.AreEqual(SqlTokenType.Instruction, tokens[^1].Type);
            Assert.AreEqual("SELECT", tokens[1].Text);
        }

        [TestMethod]
        [DataRow("'-- Not a comment'")]
        [DataRow("'/* Also not a comment */'")]
        [DataRow("'Fred''s /* Lake */'")]
        public void Tokenize_CommentSyntaxInsideStringLiteral_IsNotComment(string input)
        {
            var parser = new SqlTokenizer();
            var tokens = parser.Tokenize(input);

            Assert.HasCount(1, tokens);
            Assert.AreEqual(SqlTokenType.StringLiteral, tokens[0].Type);
            Assert.AreEqual(input, tokens[0].Text);
        }
    }
}
