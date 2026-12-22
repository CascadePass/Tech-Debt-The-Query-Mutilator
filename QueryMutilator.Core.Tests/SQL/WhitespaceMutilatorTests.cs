using Microsoft.Testing.Platform.TestHostOrchestrator;
using QueryMutilator.Core.SQL;
using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.Core.Tests.SQL
{
    [TestClass]
    public class WhitespaceMutilatorTests
    {
        [TestMethod]
        [DataRow("   Select * From Table ")]
        [DataRow(" Select * From Table ")]
        [DataRow(" Select * From Table\r\n")]
        [DataRow(" Select * From Table      ")]
        [DataRow("\tSelect * From Table\r\n")]
        [DataRow("\r\nSelect * From Table\r\n")]
        [DataRow("\rSelect * From Table\t")]
        [DataRow("\nSelect * From Table\t")]
        public void Compress_NormalizesSurroundingWhitespace(string sql)
        {
            WhitespaceMutilator whitespaceMutilator = new(new(123456));

            Assert.AreEqual(sql.Trim(), whitespaceMutilator.Compress(sql));
        }

        //[TestMethod]
        //[DataRow("   Select * From Table ")]
        //[DataRow(" Select * From Table ")]
        //[DataRow(" Select * From Table\r\n")]
        //[DataRow("Select * From Table")]
        //public void Expand_Result_Is_Larger_Than_Input(string sql)
        //{
        //    WhitespaceMutilator whitespaceMutilator = new(new(7890));

        //    string expandedScript = whitespaceMutilator.Expand(sql);
        //    Assert.IsNotNull(expandedScript);
        //    Assert.IsNotEmpty(expandedScript);
        //    Assert.IsLessThan(expandedScript.Length, sql.Length);
        //}

        [TestMethod]
        [DataRow("Select * From Table")]
        [DataRow("SELECT 1")]
        public void Expand_AlwaysAddsNewlines_WhenProbabilityIs100(string sql)
        {
            WhitespaceMutilator mutilator = new(new(1234))
            {
                ProbabilityOfNewline = 100D,
                ProbabilityOfExtraneousSpace = 0D,
                ProbabilityOfTab = 0D,
                ProbabilityOfTabStorm = 0D
            };

            string result = mutilator.Expand(sql);

            Assert.IsGreaterThan(sql.Length, result.Length);
        }

        [TestMethod]
        public void Compress_PreservesWhitespaceInsideStringLiterals()
        {
            WhitespaceMutilator mutilator = new(new(5678));

            string input = "SELECT 'Fred   Lake'";

            string result = mutilator.Compress(input);

            Assert.AreEqual(input, result);
        }

        [TestMethod]
        public void Compress_PreservesWhitespaceInsideBlockComments()
        {
            WhitespaceMutilator mutilator = new(new(12345));

            string input = "SELECT /* This   is a comment */ 1";

            string result = mutilator.Compress(input);

            Assert.AreEqual(input, result);
        }

        [TestMethod]
        public void Compress_PreservesLineCommentTermination()
        {
            WhitespaceMutilator mutilator = new(new(67890));

            string input = "SELECT 1 -- Comment\r\nSELECT 2";

            string result = mutilator.Compress(input);

            Assert.AreEqual(
                $"SELECT 1 -- Comment{Environment.NewLine}SELECT 2",
                result);
        }

        [TestMethod]
        public void Compress_RemovesWhitespaceBetweenNormalTextAndStatementTerminator()
        {
            WhitespaceMutilator mutilator = new(new(-10));

            string input = "Select * From sys.objects ;";
            string expected = "Select * From sys.objects;";

            string result = mutilator.Compress(input);

            Assert.AreEqual(expected, result);

        }
    }
}
