# Bugs Found By Tests

One goal of this project is to demonstrate the practical value of unit testing.

The purpose of this document is not to argue that testing is important. Instead, it records actual defects discovered during development.

## Bug 1: Deterministic Date Generation Was Not Deterministic

A test was written to verify that identical seeds produced identical output.

```csharp
var first = new RandomProvider(123);
var second = new RandomProvider(123);

Assert.AreEqual(
    first.GetDate(recency),
    second.GetDate(recency));

The test failed.

The random number generator was deterministic, but the implementation depended on:

DateTime.Now

which changed between executions.

The fix was not in the test.

The fix was realizing that the clock was an implicit input.

This defect was discovered before any UI existed.

## Bug 2: Empty Character Sets Crashed Character Generation

The project allows character availability to be customized.

A test disabled an entire character category and attempted generation.

The code attempted to select a random character from an empty string and failed.

The defect was fixed by explicitly handling empty character sets.

if (string.IsNullOrEmpty(chars))
{
    return string.Empty;
}

## Lessons Learned

Many defects are not caused by complicated algorithms.

Several bugs found in this project were the result of reasonable assumptions that turned out to be incorrect.

The purpose of the test suite is not only to verify correctness but also to challenge assumptions.