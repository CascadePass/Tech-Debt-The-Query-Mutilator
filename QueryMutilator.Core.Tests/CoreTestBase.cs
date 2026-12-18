using QueryMutilator.Core.SQL.Tokenization;
using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.Core.Tests
{
    public abstract class CoreTestBase
    {
        protected CoreTestBase(TestContext testContext)
        {
            this.TestContext = testContext;
        }

        protected TestContext TestContext { get; }

        protected void WriteLine(string line)
        {
            this.TestContext.WriteLine(line);
        }

        protected void WriteTokens(IEnumerable<SqlToken> tokens)
        {
            foreach (var token in tokens)
            {
                this.TestContext.WriteLine(
                    $"{token.Type}: [{token.Text}]");
            }
        }
    }
}
