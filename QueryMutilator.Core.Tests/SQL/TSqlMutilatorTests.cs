using QueryMutilator.Core;
using QueryMutilator.Core.SQL;
using System;

namespace QueryMutilator.Core.Tests.SQL
{
    [TestClass]
    public class TSqlMutilatorTests
    {
        [TestMethod]
        public void DefaultConstructorCreatesCorrectLanguage()
        {
            var mutilator = new TSqlMutilator();
            Assert.AreEqual(ScriptingLanguage.TSQL.Name, mutilator.Language.Name);
        }

        [TestMethod]
        public void Constructor_ThrowsArgumentNullException_WhenTextGeneratorIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new TSqlMutilator(null));
        }
    }
}
