using ConsoleApp1;

namespace Exp2
{
    /// <summary>
    /// Вариант 14, задание 1: класс «одномерный массив целых чисел»,
    /// сортировка методом выбора и методом быстрой сортировки.
    /// </summary>
    [TestClass]
    public sealed class IntegerArraySortingTests
    {
        [TestMethod]
        public void TC01_SortBySelection_MixedValues_SortsAscending()
        {
            int[] source = { 5, -2, 9, 0, 5, 1, -7 };
            var array = new IntegerArray(source);

            array.SortBySelection();

            Assert.AreEqual(7, array.Count);
            CollectionAssert.AreEqual(new[] { -7, -2, 0, 1, 5, 5, 9 }, array.Items);
            CollectionAssert.AreEqual(new[] { 5, -2, 9, 0, 5, 1, -7 }, source);
        }

        [TestMethod]
        public void TC02_SortByQuick_MixedValues_SortsAscending()
        {
            int[] source = { 10, 3, -1, 3, 0, 8, -5, 2 };
            var array = new IntegerArray(source);

            array.SortByQuick();

            Assert.AreEqual(8, array.Count);
            CollectionAssert.AreEqual(new[] { -5, -1, 0, 2, 3, 3, 8, 10 }, array.Items);
        }

        [TestMethod]
        public void TC03_SortBySelection_AlreadySorted_KeepsOrder()
        {
            var array = new IntegerArray(new[] { 1, 2, 3, 4, 5 });

            array.SortBySelection();

            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, array.Items);
        }

        [TestMethod]
        public void TC04_SortByQuick_ReverseSorted_SortsAscending()
        {
            var array = new IntegerArray(new[] { 9, 7, 5, 3, 1, 0, -3 });

            array.SortByQuick();

            CollectionAssert.AreEqual(new[] { -3, 0, 1, 3, 5, 7, 9 }, array.Items);
        }

        [TestMethod]
        public void TC05_SortBySelection_SingleElement_LeavesArrayUnchanged()
        {
            var array = new IntegerArray(new[] { 42 });

            array.SortBySelection();

            Assert.AreEqual(1, array.Count);
            CollectionAssert.AreEqual(new[] { 42 }, array.Items);
        }

        [TestMethod]
        public void TC06_SortByQuick_EmptyArray_LeavesArrayEmpty()
        {
            var array = new IntegerArray(Array.Empty<int>());

            array.SortByQuick();

            Assert.AreEqual(0, array.Count);
            CollectionAssert.AreEqual(Array.Empty<int>(), array.Items);
        }

        [TestMethod]
        public void TC07_SortByQuick_AllEqualValues_SortsWithoutLoop()
        {
            var array = new IntegerArray(new[] { 7, 7, 7, 7 });

            array.SortByQuick();

            CollectionAssert.AreEqual(new[] { 7, 7, 7, 7 }, array.Items);
        }

        [TestMethod]
        public void TC08_SortBySelection_ExtremeValues_SortsAscending()
        {
            var array = new IntegerArray(new[] { int.MaxValue, 0, -1, int.MinValue, 0 });

            array.SortBySelection();

            CollectionAssert.AreEqual(
                new[] { int.MinValue, -1, 0, 0, int.MaxValue },
                array.Items);
        }

        [TestMethod]
        public void TC09_Constructor_NullArray_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new IntegerArray(null!));
        }
    }
}
