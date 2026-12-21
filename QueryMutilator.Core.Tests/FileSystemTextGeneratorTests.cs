using QueryMutilator.Core;
using QueryMutilator.Core.Randomness;
using System;
using System.IO;

namespace QueryMutilator.Tests
{
    [TestClass]
    public class FileSystemTextGeneratorTests
    {
        [TestMethod]
        public void GenerateFilename_WithSeed_IsDeterministic()
        {
            var first = new FileSystemTextGenerator(123456);
            var second = new FileSystemTextGenerator(123456);

            string fist_result = first.GenerateFilename();
            string second_result = second.GenerateFilename();

            Assert.AreEqual(fist_result, second_result);

            Console.WriteLine($"Pass: genrated filename = '{fist_result}'");
        }

        [TestMethod]
        public void GenerateFilename_WithRandomProvider_IsDeterministic()
        {
            var first = new FileSystemTextGenerator(new RandomProvider(123));
            var second = new FileSystemTextGenerator(new RandomProvider(123));

            string fist_result = first.GenerateFilename();
            string second_result = second.GenerateFilename();

            Assert.AreEqual(fist_result, second_result);

            Console.WriteLine($"Pass: genrated filename = '{fist_result}'");
        }

        [TestMethod]
        public void GenerateFilename_CanGenerateExtensionlessFile()
        {
            var textGenerator = new FileSystemTextGenerator(new RandomProvider(123));
            var filename = textGenerator.GenerateFilename(false);

            Assert.IsTrue(string.IsNullOrEmpty(Path.GetExtension(filename)), $"Expected a filename with no extension, received '{filename}'.");
            Assert.IsFalse(string.IsNullOrEmpty(filename));
        }

        [TestMethod]
        public void GenerateFilename_CanGenerateFileExtension()
        {
            var textGenerator = new FileSystemTextGenerator(new RandomProvider(123));
            var filename = textGenerator.GenerateFilename(true);

            Assert.IsFalse(string.IsNullOrEmpty(Path.GetExtension(filename)), $"Expected a filename with an extension, received '{filename}'.");
        }
    }
}
