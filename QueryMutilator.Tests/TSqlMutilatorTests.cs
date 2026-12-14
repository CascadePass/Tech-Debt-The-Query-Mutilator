using QueryMutilator.Core;
using System;

namespace QueryMutilator.Test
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
