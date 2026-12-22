using QueryMutilator.Core.SQL.Tokenization;

namespace QueryMutilator.Core.Tests.SQL.Tokenization
{
    [TestClass]
    public class SqlTokenTests
    {
        [TestMethod]
        public void Constructor_Preserves_OriginalQuery()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Instruction);

            Assert.AreEqual(sql, token.SourceText);
        }

        [TestMethod]
        public void Constructor_Preserves_TokenType()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Instruction);

            Assert.AreEqual(SqlTokenType.Instruction, token.Type);
        }

        [TestMethod]
        public void Constructor_Preserves_SpanRanges()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Instruction);

            Assert.AreEqual(9, token.StartIndex);
            Assert.AreEqual(4, token.Length);
        }

        [TestMethod]
        public void Constructor_Captures_SpanText()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Instruction);

            Assert.AreEqual(sql.Substring(9, 4), token.Text);
        }

        [TestMethod]
        public void ToString_ContainsTokenText()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 9, 4, SqlTokenType.Instruction);

            Assert.Contains(token.Text, "From");
        }
    }
}
