using QueryMutilator.Core.Randomness;
using System;

namespace QueryMutilator.Tests.Randomness
{
    [TestClass]
    public class RandomProviderTests
    {
        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(42)]
        [DataRow(123)]
        [DataRow(-1)]
        [DataRow(int.MaxValue)]
        public void RandomProvider_UsesSeedDeterministically(int seed)
        {
            var first = new RandomProvider(seed);
            var second = new RandomProvider(seed);

            Assert.AreEqual(
                first.GetString(20),
                second.GetString(20));

            string fist_result = first.GetString(20);
            string second_result = second.GetString(20);

            Assert.AreEqual(
                fist_result,
                second_result);

            Console.WriteLine($"Pass: genrated string = '{fist_result}'");
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(42)]
        public void RandomProvider_DifferentSeeds_ProduceDifferentResults(int seed)
        {
            var first = new RandomProvider(seed);
            var second = new RandomProvider(seed + 1);

            Assert.AreNotEqual(first.GetString(50), second.GetString(50));
        }

        [TestMethod]
        public void RandomProvider_UsesSeedDeterministically_ForDates()
        {
            var first = new RandomProvider(123);
            var second = new RandomProvider(123);

            DateTime firstDate =
                first.GetDate(
                    new DateTime(2020, 1, 1),
                    new DateTime(2030, 1, 1));

            DateTime secondDate =
                second.GetDate(
                    new DateTime(2020, 1, 1),
                    new DateTime(2030, 1, 1));

            Assert.AreEqual(
                firstDate,
                secondDate);
        }

        [TestMethod]
        public void GetDate_ReturnsDateWithinRange()
        {
            var randomProvider = new RandomProvider(123);
            DateTime minimumValue = new DateTime(2020, 1, 1);
            DateTime maximumValue = new DateTime(2030, 1, 1);
            DateTime result = randomProvider.GetDate(minimumValue, maximumValue);
            Assert.IsTrue(result >= minimumValue && result <= maximumValue);
        }

        [TestMethod]
        public void GetDate_WithTimeSpan_ReturnsRecentDate()
        {
            var randomProvider = new RandomProvider(123);
            TimeSpan maximumAge = TimeSpan.FromDays(365);
            DateTime result = randomProvider.GetDate(maximumAge);
            Assert.IsTrue(result >= DateTime.Now - maximumAge && result <= DateTime.Now);
        }

        [TestMethod]
        public void GetDate_UsesSeedDeterministically()
        {
            var first = new RandomProvider(123);
            var second = new RandomProvider(123);

            DateTime minimum = new DateTime(2020, 1, 1);
            DateTime maximum = new DateTime(2030, 1, 1);

            DateTime firstDate = first.GetDate(minimum, maximum);
            DateTime secondDate = second.GetDate(minimum, maximum);

            Assert.AreEqual(firstDate, secondDate);
        }

        [TestMethod]
        public void GetDate_WithMaximumAge_ReturnsDateWithinRange()
        {
            var provider = new RandomProvider(123);

            TimeSpan maximumAge = TimeSpan.FromDays(365);

            DateTime now = DateTime.Now;
            DateTime date = provider.GetDate(maximumAge);

            Assert.IsTrue(date <= now);
            Assert.IsTrue(date >= now - maximumAge);
        }

        [TestMethod]
        public void Constructor_WithSeed_AllowsGeneration()
        {
            var provider = new RandomProvider(123);

            string value = provider.GetString(10);

            Assert.IsFalse(string.IsNullOrEmpty(value));
        }

        [TestMethod]
        public void Constructor_WithoutSeed_AllowsGeneration()
        {
            var provider = new RandomProvider();

            string value = provider.GetString(10);

            Assert.IsFalse(string.IsNullOrEmpty(value));
        }

        [TestMethod]
        public void Constructor_WithNullSeed_AllowsGeneration()
        {
            var provider = new RandomProvider((int?)null);

            string value = provider.GetString(10);

            Assert.IsFalse(string.IsNullOrEmpty(value));
        }

        [TestMethod]
        public void AvailableCharcters_InstantiatedByConstructor()
        {
            var provider = new RandomProvider();

            Assert.IsNotNull(provider.AvailableCharcters);

            Assert.IsFalse(string.IsNullOrWhiteSpace(provider.AvailableCharcters.Digits));
            Assert.IsFalse(string.IsNullOrWhiteSpace(provider.AvailableCharcters.UppercaseLetters));
            Assert.IsFalse(string.IsNullOrWhiteSpace(provider.AvailableCharcters.LowercaseLetters));
            Assert.IsFalse(string.IsNullOrWhiteSpace(provider.AvailableCharcters.Punctuation));
            Assert.IsFalse(string.IsNullOrEmpty(provider.AvailableCharcters.Whitespace));
        }

        [TestMethod]
        public void AvailableCharcters_ConstructorUsesProvidedValue()
        {
            var chars = new CharacterAvailability();

            var provider1 = new RandomProvider(chars);
            var provider2 = new RandomProvider(123, chars);

            Assert.AreSame(chars, provider1.AvailableCharcters);
            Assert.AreSame(chars, provider2.AvailableCharcters);
        }

        [TestMethod]
        public void GetDigit_NoDigitsAvailable_ReturnsEmptyString()
        {
            var provider =
                new RandomProvider(
                    new CharacterAvailability
                    {
                        Digits = string.Empty
                    });

            string result = provider.GetDigit();

            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void Choose_SingleItem_AlwaysReturnsItem()
        {
            var provider = new RandomProvider(123);

            string result = provider.Choose(["mdy"]);

            Assert.AreEqual("mdy", result);
        }

        [TestMethod]
        public void Choose_EmptyCollection_ThrowsArgumentException()
        {
            var provider = new RandomProvider(123);

            Assert.Throws<ArgumentException>(
                () => provider.Choose(Array.Empty<string>()));
        }

        [TestMethod]
        public void Choose_SameSeed_ProducesSameSequence()
        {
            var first = new RandomProvider(123);
            var second = new RandomProvider(123);

            string[] values = ["mdy", "dmy", "ymd", "ydm", "myd", "dym"];

            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(
                    first.Choose(values),
                    second.Choose(values));
            }
        }

    }
}
