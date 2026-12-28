using ConsoleApp1;

namespace Exp4
{
    /// <summary>
    /// Вариант 14, задание 3: среднеквадратичное отклонение элементов
    /// массива вещественных чисел с заданной точностью.
    /// </summary>
    [TestClass]
    public sealed class StandardDeviationTests
    {
        [TestMethod]
        public void TC01_NaturalNumbers_Precision2_ReturnsRoundedDeviation()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { 1.0, 2.0, 3.0, 4.0, 5.0 },
                2);

            Assert.AreEqual(1.41, actual, 1e-9);
        }

        [TestMethod]
        public void TC02_NaturalNumbers_Precision4_ReturnsRoundedDeviation()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { 1.0, 2.0, 3.0, 4.0, 5.0 },
                4);

            Assert.AreEqual(1.4142, actual, 1e-9);
        }

        [TestMethod]
        public void TC03_NaturalNumbers_Precision0_RoundsToInteger()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { 1.0, 2.0, 3.0, 4.0, 5.0 },
                0);

            Assert.AreEqual(1.0, actual, 1e-9);
        }

        [TestMethod]
        public void TC04_EvenDeviation_Precision2_ReturnsExactValue()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { 2.0, 4.0, 4.0, 4.0, 5.0, 5.0, 7.0, 9.0 },
                2);

            Assert.AreEqual(2.0, actual, 1e-9);
        }

        [TestMethod]
        public void TC05_FractionalValues_Precision2_ReturnsRoundedDeviation()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { 10.5, 12.0, 11.5 },
                2);

            Assert.AreEqual(0.62, actual, 1e-9);
        }

        [TestMethod]
        public void TC06_FractionalValues_Precision3_ReturnsRoundedDeviation()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { 10.5, 12.0, 11.5 },
                3);

            Assert.AreEqual(0.624, actual, 1e-9);
        }

        [TestMethod]
        public void TC07_SingleElement_ReturnsZero()
        {
            double actual = StandardDeviationCalculator.Calculate(new[] { 5.5 }, 2);

            Assert.AreEqual(0.0, actual, 1e-9);
        }

        [TestMethod]
        public void TC08_AllEqualValues_ReturnsZero()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { 7.1, 7.1, 7.1, 7.1 },
                4);

            Assert.AreEqual(0.0, actual, 1e-9);
        }

        [TestMethod]
        public void TC09_NegativeAndPositiveValues_Precision2_ReturnsRoundedDeviation()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { -2.5, 0.5, 1.5, 3.0 },
                2);

            Assert.AreEqual(2.01, actual, 1e-9);
        }

        [TestMethod]
        public void TC10_AccuracyOverload_Accuracy001_ReturnsRoundedDeviation()
        {
            double actual = StandardDeviationCalculator.Calculate(
                new[] { 1.0, 2.0, 3.0, 4.0, 5.0 },
                0.01);

            Assert.AreEqual(1.41, actual, 1e-9);
        }

        [TestMethod]
        public void TC11_NullArray_ThrowsArgumentNullException()
        {
            double[]? values = null;

            Assert.ThrowsException<ArgumentNullException>(
                () => StandardDeviationCalculator.Calculate(values!, 2));
        }

        [TestMethod]
        public void TC12_EmptyArray_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(
                () => StandardDeviationCalculator.Calculate(Array.Empty<double>(), 2));
        }

        [TestMethod]
        public void TC13_NegativePrecision_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => StandardDeviationCalculator.Calculate(new[] { 1.0, 2.0, 3.0 }, -1));
        }

        [TestMethod]
        public void TC14_PrecisionGreaterThan15_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => StandardDeviationCalculator.Calculate(new[] { 1.0, 2.0, 3.0 }, 16));
        }

        [TestMethod]
        public void TC15_NaNInArray_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(
                () => StandardDeviationCalculator.Calculate(new[] { 1.0, double.NaN, 3.0 }, 2));
        }

        [TestMethod]
        public void TC16_ZeroAccuracy_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => StandardDeviationCalculator.Calculate(new[] { 1.0, 2.0, 3.0 }, 0.0));
        }
    }
}
