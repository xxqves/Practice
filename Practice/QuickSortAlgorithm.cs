namespace Practice
{
    public static class QuickSortAlgorithm
    {
        // Основной метод для вызова сортировки
        public static void QuickSort(int[] array)
        {
            if (array == null || array.Length <= 1) return;
            QuickSort(array, 0, array.Length - 1);
        }

        // Рекурсивный метод сортировки
        private static void QuickSort(int[] array, int left, int right)
        {
            if (left < right)
            {
                // Получаем индекс опорного элемента после разделения
                int pivotIndex = Partition(array, left, right);

                // Рекурсивно сортируем левую и правую части
                QuickSort(array, left, pivotIndex - 1);
                QuickSort(array, pivotIndex + 1, right);
            }
        }

        // Метод для разделения массива относительно опорного элемента
        private static int Partition(int[] array, int left, int right)
        {
            // Выбираем опорный элемент (в данном случае - последний)
            int pivot = array[right];
            int i = left - 1; // Индекс меньшего элемента

            for (int j = left; j < right; j++)
            {
                // Если текущий элемент меньше или равен опорному
                if (array[j] <= pivot)
                {
                    i++;
                    // Меняем местами array[i] и array[j]
                    Swap(array, i, j);
                }
            }

            // Помещаем опорный элемент на правильную позицию
            Swap(array, i + 1, right);
            return i + 1; // Возвращаем индекс опорного элемента
        }

        // Вспомогательный метод для обмена элементов
        private static void Swap(int[] array, int i, int j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }

        // Альтернативная версия с выбором опорного элемента по середине
        public static void QuickSortMiddlePivot(int[] array)
        {
            if (array == null || array.Length <= 1) return;
            QuickSortMiddlePivot(array, 0, array.Length - 1);
        }

        private static void QuickSortMiddlePivot(int[] array, int left, int right)
        {
            if (left < right)
            {
                int pivotIndex = PartitionMiddlePivot(array, left, right);
                QuickSortMiddlePivot(array, left, pivotIndex - 1);
                QuickSortMiddlePivot(array, pivotIndex, right);
            }
        }

        private static int PartitionMiddlePivot(int[] array, int left, int right)
        {
            // Выбираем опорный элемент по середине
            int pivot = array[(left + right) / 2];
            int i = left;
            int j = right;

            while (i <= j)
            {
                // Ищем элемент слева, который больше опорного
                while (array[i] < pivot) i++;

                // Ищем элемент справа, который меньше опорного
                while (array[j] > pivot) j--;

                // Если нашли пару для обмена
                if (i <= j)
                {
                    Swap(array, i, j);
                    i++;
                    j--;
                }
            }

            return i; // Возвращаем границу разделения
        }
    }
}
