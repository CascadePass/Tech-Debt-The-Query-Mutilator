using QueryMutilator.Core.SQL.Tokenization;

namespace QueryMutilator.Core.Tests.SQL.Tokenization
{
    [TestClass]
    public class SqlTokenEdgeCaseTests
    {
        [TestMethod]
        public void Handles_Single_Token_In_FullString()
        {
            string sql = "Select";
            SqlToken token = new(sql, 0, 6, SqlTokenType.Instruction);

            Assert.AreEqual(sql, token.Text);
        }

        [TestMethod]
        public void ZeroLength_IsAccepted()
        {
            string sql = "Select * From sys.objects;";
            SqlToken token = new(sql, 7, 0, SqlTokenType.Instruction);

            Assert.AreEqual(0, token.Length);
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
    }
}
