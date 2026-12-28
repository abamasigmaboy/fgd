namespace ConsoleApp1
{
    /// <summary>
    /// Проверка симметрии квадратной матрицы (вариант 14, задание 4).
    /// </summary>
    public static class MatrixSymmetry
    {
        /// <summary>
        /// Определяет, симметрична ли квадратная матрица целых чисел
        /// относительно побочной диагонали.
        /// </summary>
        public static bool IsSymmetricAboutSecondaryDiagonal(int[,] matrix)
        {
            if (matrix is null)
            {
                throw new ArgumentNullException(nameof(matrix));
            }

            int size = matrix.GetLength(0);
            if (size != matrix.GetLength(1))
            {
                throw new ArgumentException("Матрица должна быть квадратной.", nameof(matrix));
            }

            for (int row = 0; row < size; row++)
            {
                for (int column = 0; column < size; column++)
                {
                    // Отражение элемента (row, column) относительно побочной диагонали:
                    // (size - 1 - column, size - 1 - row).
                    if (matrix[row, column] != matrix[size - 1 - column, size - 1 - row])
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
