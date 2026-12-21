using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.App.Tests
{
    [TestClass]
    public class QueryMutilatorApplicationTests
    {
        /// <summary>
        /// This test verifies the application can be created with no
        /// global state being necessary.
        /// </summary>
        [TestMethod]
        public void Can_Instantiate()
        {
            QueryMutilatorApplication instance = new();
        }
    }
}
