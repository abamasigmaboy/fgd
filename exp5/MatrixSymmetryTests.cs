using ConsoleApp1;

namespace exp5
{
    /// <summary>
    /// Вариант 14, задание 4: симметрия квадратной матрицы целых чисел
    /// относительно побочной диагонали.
    /// </summary>
    [TestClass]
    public sealed class MatrixSymmetryTests
    {
        [TestMethod]
        public void TC01_3x3SecondarySymmetricNotMain_ReturnsTrue()
        {
            int[,] matrix =
            {
                { 1, 2, 3 },
                { 4, 5, 2 },
                { 1, 4, 1 }
            };

            Assert.IsTrue(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC02_4x4SecondarySymmetric_ReturnsTrue()
        {
            int[,] matrix =
            {
                { 10, 20, 30, 40 },
                { 50, 60, 70, 30 },
                { 80, 90, 60, 20 },
                { 1, 80, 50, 10 }
            };

            Assert.IsTrue(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC03_2x2SecondarySymmetric_ReturnsTrue()
        {
            int[,] matrix =
            {
                { 1, 5 },
                { 7, 1 }
            };

            Assert.IsTrue(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC04_1x1Matrix_ReturnsTrue()
        {
            int[,] matrix = { { 42 } };

            Assert.IsTrue(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC05_ZeroMatrix_ReturnsTrue()
        {
            int[,] matrix = new int[3, 3];

            Assert.IsTrue(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC06_EmptyMatrix_ReturnsTrue()
        {
            int[,] matrix = new int[0, 0];

            Assert.IsTrue(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC07_2x2Asymmetric_ReturnsFalse()
        {
            int[,] matrix =
            {
                { 1, 2 },
                { 3, 4 }
            };

            Assert.IsFalse(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC08_3x3MainDiagonalSymmetricOnly_ReturnsFalse()
        {
            int[,] matrix =
            {
                { 1, 2, 3 },
                { 2, 4, 5 },
                { 3, 5, 6 }
            };

            Assert.IsFalse(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC09_3x3OneMismatchedPair_ReturnsFalse()
        {
            int[,] matrix =
            {
                { 1, 2, 3 },
                { 4, 5, 2 },
                { 1, 4, 9 }
            };

            Assert.IsFalse(MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC10_NonSquareMatrix_ThrowsArgumentException()
        {
            int[,] matrix =
            {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            Assert.ThrowsException<ArgumentException>(
                () => MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix));
        }

        [TestMethod]
        public void TC11_NullMatrix_ThrowsArgumentNullException()
        {
            int[,]? matrix = null;

            Assert.ThrowsException<ArgumentNullException>(
                () => MatrixSymmetry.IsSymmetricAboutSecondaryDiagonal(matrix!));
        }
    }
}
