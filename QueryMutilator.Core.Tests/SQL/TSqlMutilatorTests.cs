using QueryMutilator.Core.SQL;
using System;

namespace QueryMutilator.Core.Tests.SQL
{
    [TestClass]
    public class TSqlMutilatorTests
    {
        [TestMethod]
        public void DefaultConstructor_CreatesCorrectLanguage()
        {
            var mutilator = new TSqlMutilator();
            Assert.AreEqual(ScriptingLanguage.TSQL.Name, mutilator.Language.Name);
        }

        [TestMethod]
        public void Constructor_ThrowsArgumentNullException_WhenTextGeneratorIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new TSqlMutilator(null));
        }

        [TestMethod]
        public void GenerateSetOptionsXml_SameSeed_ProducesSameResult()
        {
            //TODO: This test (and probably code being tested) belongs somewhere else
            var first = new TSqlTextGenerator(123);
            var second = new TSqlTextGenerator(123);

            Assert.AreEqual(
                first.GenerateSetOptionsXml(),
                second.GenerateSetOptionsXml());
        }

        [TestMethod]
        public void RemoveUnnecessaryWhitespace_RemovesWS()
        {
            var mutilator = new TSqlMutilator();

            string sql = @"

Select
    t.name,
    c.name,
    c.user_type

From
    sys.tables t Join
    sys.columns c
        On t.object_id = c.object_id

Where
    schema_name(schema_id) = 'dbo';

";

            var result = mutilator.RemoveUnnecessaryWhitespace(sql);
            var expected = "Select t.name, c.name, c.user_type From sys.tables t Join sys.columns c On t.object_id = c.object_id Where schema_name(schema_id) = 'dbo';";

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow("SELECT-- explanation\r\n1", "SELECT \r\n1")]
        [DataRow("SELECT/* explanation */1", "SELECT 1")]
        public void RemoveComments_EdgeCases(string sql, string expected)
        {
            var mutilator = new TSqlMutilator();

            string result = mutilator.RemoveComments(sql);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void RemoveComments_CommentSyntaxInsideStringLiteral_IsPreserved()
        {
            var mutilator = new TSqlMutilator();

            string input = "SELECT '-- Not a comment'";

            string result = mutilator.RemoveComments(input);

            Assert.AreEqual(input, result);
        }
    }
}
