namespace ConsoleApp1
{
    /// <summary>
    /// Одномерный массив целых чисел (вариант 14, задания 1 и 2).
    /// Поля класса: число элементов в массиве и сам массив.
    /// </summary>
    public class IntegerArray
    {
        private readonly int[] _items;

        public IntegerArray(int[] items)
        {
            if (items is null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            _items = (int[])items.Clone();
            Count = _items.Length;
        }

        /// <summary>Число элементов в массиве.</summary>
        public int Count { get; }

        /// <summary>Копия массива элементов.</summary>
        public int[] Items => (int[])_items.Clone();

        /// <summary>Сортирует массив по возрастанию методом выбора.</summary>
        public void SortBySelection()
        {
            for (int i = 0; i < _items.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < _items.Length; j++)
                {
                    if (_items[j] < _items[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    (_items[i], _items[minIndex]) = (_items[minIndex], _items[i]);
                }
            }
        }

        /// <summary>Сортирует массив по возрастанию методом быстрой сортировки.</summary>
        public void SortByQuick()
        {
            if (_items.Length > 1)
            {
                QuickSort(0, _items.Length - 1);
            }
        }

        /// <summary>Подсчитывает сумму элементов массива.</summary>
        public long Sum()
        {
            long sum = 0;
            foreach (int value in _items)
            {
                sum += value;
            }

            return sum;
        }

        /// <summary>Подсчитывает число чётных элементов массива.</summary>
        public int CountEven()
        {
            int count = 0;
            foreach (int value in _items)
            {
                if (value % 2 == 0)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Подсчитывает число нечётных элементов массива.</summary>
        public int CountOdd()
        {
            int count = 0;
            foreach (int value in _items)
            {
                if (value % 2 != 0)
                {
                    count++;
                }
            }

            return count;
        }

        private void QuickSort(int left, int right)
        {
            if (left >= right)
            {
                return;
            }

            int i = left;
            int j = right;
            int pivot = _items[left + (right - left) / 2];

            while (i <= j)
            {
                while (_items[i] < pivot)
                {
                    i++;
                }

                while (_items[j] > pivot)
                {
                    j--;
                }

                if (i <= j)
                {
                    (_items[i], _items[j]) = (_items[j], _items[i]);
                    i++;
                    j--;
                }
            }

            if (left < j)
            {
                QuickSort(left, j);
            }

            if (i < right)
            {
                QuickSort(i, right);
            }
        }
    }
}
