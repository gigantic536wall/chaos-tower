using ChaosTower.Core.Utils;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class NumberFormatTests
    {
        [TestCase(0, "0,0 м")]
        [TestCase(9, "0,0 м")]
        [TestCase(1425, "14,2 м")]
        [TestCase(1499, "14,9 м")]
        [TestCase(10000, "100,0 м")]
        [TestCase(-50, "0,0 м")]
        public void WriteHeight_FloorsToDecimetres(int centimeters, string expected)
        {
            var buffer = new char[NumberFormat.HeightBufferSize];
            int length = NumberFormat.WriteHeight(centimeters, buffer);
            Assert.That(new string(buffer, 0, length), Is.EqualTo(expected));
        }

        [Test]
        public void WriteHeight_UsesGivenSeparatorAndUnit()
        {
            var buffer = new char[NumberFormat.HeightBufferSize];
            int length = NumberFormat.WriteHeight(2345, buffer, decimalSeparator: '.', unit: "m");
            Assert.That(new string(buffer, 0, length), Is.EqualTo("23.4 m"));
        }

        [TestCase(0, "0")]
        [TestCase(7, "7")]
        [TestCase(1234567, "1234567")]
        public void WriteInt_WritesDigits(int value, string expected)
        {
            var buffer = new char[16];
            int end = NumberFormat.WriteInt(value, buffer, 2);
            Assert.That(new string(buffer, 2, end - 2), Is.EqualTo(expected));
        }
    }
}
