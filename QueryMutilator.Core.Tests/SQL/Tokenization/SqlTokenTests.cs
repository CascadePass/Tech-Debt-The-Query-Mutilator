using QueryMutilator.Core.SQL.Tokenization;
using System;

namespace QueryMutilator.Core.Tests.SQL.Tokenization
{
    [TestClass]
    public class SqlTokenTests
    {
        [TestMethod]
        public void Constructor_Preserves_OriginalQuery()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Text);

            Assert.AreEqual(sql, token.FullText);
        }

        [TestMethod]
        public void Constructor_Preserves_TokenType()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Text);

            Assert.AreEqual(SqlTokenType.Text, token.Type);
        }

        [TestMethod]
        public void Constructor_Preserves_SpanRanges()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Text);

            Assert.AreEqual(9, token.StartIndex);
            Assert.AreEqual(4, token.Length);
        }

        [TestMethod]
        public void Constructor_Captures_SpanText()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Text);

            Assert.AreEqual(sql.Substring(9, 4), token.Text);
        }

        #region Edge Cases

        [TestMethod]
        public void Handles_Single_Token_In_FullString()
        {
            string sql = "Select";
            SqlToken token = new(sql, 0, 6, SqlTokenType.Text);

            Assert.AreEqual(sql, token.Text);
        }

        [TestMethod]
        public void Handles_First_Character()
        {
            string sql = "\tSelect @@identity;";
            SqlToken token = new(sql, 0, 1, SqlTokenType.Whitespace);

            // This has nothing to do with tokenization, I want to make
            // sure the SubString call in Text doesn't have an off by
            // one bug.

            Assert.AreEqual("\t", token.Text);
        }

        [TestMethod]
        public void Handles_Last_Character()
        {
            string sql = "Select @@identity i";
            SqlToken token = new(sql, sql.Length - 1, 1, SqlTokenType.Whitespace);

            // This has nothing to do with tokenization, I want to make
            // sure the SubString call in Text doesn't have an off by
            // one bug.

            Assert.AreEqual("i", token.Text);
        }

        #endregion

        #region Sanity Check Tests

        [TestMethod]
        public void Constructor_NullString_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new SqlToken(null, 0, 0, SqlTokenType.Identifier));
        }

        [TestMethod]
        public void Constructor_NegativeStartIndex_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SqlToken(" ", -1, 0, SqlTokenType.Identifier));
        }

        [TestMethod]
        public void Constructor_NegativeLength_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SqlToken(" ", 0, -2, SqlTokenType.Identifier));
        }

        [TestMethod]
        public void Constructor_StartBeyondStringSize_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SqlToken(" ", 100, 1, SqlTokenType.Identifier));
        }

        [TestMethod]
        public void Constructor_LengthBeyondStringSize_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SqlToken(" ", 1, 200, SqlTokenType.Identifier));
        }

        #endregion
    }
}
