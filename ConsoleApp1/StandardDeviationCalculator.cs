namespace ConsoleApp1
{
    /// <summary>
    /// Вычисление среднеквадратичного отклонения (вариант 14, задание 3).
    /// </summary>
    public static class StandardDeviationCalculator
    {
        /// <summary>
        /// Вычисляет среднеквадратичное отклонение элементов массива
        /// и округляет результат до заданного числа знаков после запятой.
        /// </summary>
        /// <param name="values">Одномерный массив вещественных чисел.</param>
        /// <param name="precision">Число знаков после запятой (от 0 до 15).</param>
        public static double Calculate(double[] values, int precision)
        {
            ValidateValues(values);
            if (precision < 0 || precision > 15)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(precision),
                    "Точность должна быть от 0 до 15 знаков после запятой.");
            }

            double deviation = CalculateRaw(values);
            return Math.Round(deviation, precision, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Вычисляет среднеквадратичное отклонение элементов массива
        /// и округляет результат до значения, кратного заданной точности.
        /// </summary>
        /// <param name="values">Одномерный массив вещественных чисел.</param>
        /// <param name="accuracy">Положительный шаг точности (например, 0.01).</param>
        public static double Calculate(double[] values, double accuracy)
        {
            ValidateValues(values);
            if (double.IsNaN(accuracy) || double.IsInfinity(accuracy) || accuracy <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(accuracy),
                    "Точность должна быть положительным конечным числом.");
            }

            double deviation = CalculateRaw(values);
            return Math.Round(deviation / accuracy, MidpointRounding.AwayFromZero) * accuracy;
        }

        private static void ValidateValues(double[] values)
        {
            if (values is null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            if (values.Length == 0)
            {
                throw new ArgumentException("Массив не должен быть пустым.", nameof(values));
            }

            foreach (double value in values)
            {
                if (double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new ArgumentException(
                        "Массив не должен содержать NaN или бесконечные значения.",
                        nameof(values));
                }
            }
        }

        private static double CalculateRaw(double[] values)
        {
            double mean = 0;
            foreach (double value in values)
            {
                mean += value;
            }

            mean /= values.Length;

            double sumOfSquares = 0;
            foreach (double value in values)
            {
                double difference = value - mean;
                sumOfSquares += difference * difference;
            }

            return Math.Sqrt(sumOfSquares / values.Length);
        }
    }
}
