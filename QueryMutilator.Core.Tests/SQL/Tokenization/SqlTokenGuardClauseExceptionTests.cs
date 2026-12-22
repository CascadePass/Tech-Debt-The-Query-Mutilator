using QueryMutilator.Core.SQL.Tokenization;
using System;

namespace QueryMutilator.Core.Tests.SQL.Tokenization
{
    [TestClass]
    public class SqlTokenGuardClauseExceptionTests
    {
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

        [TestMethod]
        public void Constructor_StartIndexPlusLengthBeyondStringSize_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SqlToken("   ", 3, 2, SqlTokenType.Identifier));
        }

        [TestMethod]
        public void Constructor_TypeIsNone_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SqlToken(" ", 1, 2, SqlTokenType.None));
        }

    }
}
