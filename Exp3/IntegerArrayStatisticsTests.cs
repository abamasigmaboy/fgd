using ConsoleApp1;

namespace Exp3
{
    /// <summary>
    /// Вариант 14, задание 2: класс «одномерный массив целых чисел»,
    /// сумма элементов, количество чётных и нечётных элементов.
    /// </summary>
    [TestClass]
    public sealed class IntegerArrayStatisticsTests
    {
        [TestMethod]
        public void TC01_MixedPositiveAndNegativeValues_ReturnsSumAndParityCounts()
        {
            var array = new IntegerArray(new[] { -3, -2, -1, 0, 1, 2, 3, 4 });

            Assert.AreEqual(4L, array.Sum());
            Assert.AreEqual(4, array.CountEven());
            Assert.AreEqual(4, array.CountOdd());
        }

        [TestMethod]
        public void TC02_AllEvenValues_ReturnsSumAndZeroOddCount()
        {
            var array = new IntegerArray(new[] { 2, 4, 6, 8, 10 });

            Assert.AreEqual(30L, array.Sum());
            Assert.AreEqual(5, array.CountEven());
            Assert.AreEqual(0, array.CountOdd());
        }

        [TestMethod]
        public void TC03_AllOddValues_ReturnsSumAndZeroEvenCount()
        {
            var array = new IntegerArray(new[] { 1, 3, 5, 7 });

            Assert.AreEqual(16L, array.Sum());
            Assert.AreEqual(0, array.CountEven());
            Assert.AreEqual(4, array.CountOdd());
        }

        [TestMethod]
        public void TC04_EmptyArray_ReturnsZeros()
        {
            var array = new IntegerArray(Array.Empty<int>());

            Assert.AreEqual(0L, array.Sum());
            Assert.AreEqual(0, array.CountEven());
            Assert.AreEqual(0, array.CountOdd());
        }

        [TestMethod]
        public void TC05_SingleZero_IsEven()
        {
            var array = new IntegerArray(new[] { 0 });

            Assert.AreEqual(0L, array.Sum());
            Assert.AreEqual(1, array.CountEven());
            Assert.AreEqual(0, array.CountOdd());
        }

        [TestMethod]
        public void TC06_SingleNegativeOdd_IsOdd()
        {
            var array = new IntegerArray(new[] { -7 });

            Assert.AreEqual(-7L, array.Sum());
            Assert.AreEqual(0, array.CountEven());
            Assert.AreEqual(1, array.CountOdd());
        }

        [TestMethod]
        public void TC07_LargeValues_SumDoesNotOverflow()
        {
            var array = new IntegerArray(new[] { int.MaxValue, int.MaxValue, 1 });

            Assert.AreEqual(4294967295L, array.Sum());
            Assert.AreEqual(0, array.CountEven());
            Assert.AreEqual(3, array.CountOdd());
        }

        [TestMethod]
        public void TC08_AllNegativeValues_ReturnsSumAndParityCounts()
        {
            var array = new IntegerArray(new[] { -8, -5, -4, -3 });

            Assert.AreEqual(-20L, array.Sum());
            Assert.AreEqual(2, array.CountEven());
            Assert.AreEqual(2, array.CountOdd());
        }

        [TestMethod]
        public void TC09_Constructor_NullArray_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new IntegerArray(null!));
        }
    }
}
