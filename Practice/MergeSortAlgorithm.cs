namespace Practice
{
    public static class MergeSortAlgorithm
    {
        private static int[]? temporaryArray;
        private static Random rnd = new Random();

        private static void Merge(int[] array, int start, int middle, int end)
        {
            var leftPtr = start;
            var rightPtr = middle + 1;
            var length = end - start + 1;
            for (int i = 0; i < length; i++)
            {
                if (rightPtr > end || (leftPtr <= middle && array[leftPtr] < array[rightPtr]))
                {
                    temporaryArray![i] = array[leftPtr];
                    leftPtr++;
                }
                else
                {
                    temporaryArray![i] = array[rightPtr];
                    rightPtr++;
                }
            }

            for (int i = 0; i < length; i++)
            {
                array[i + start] = temporaryArray![i];
            }
        }

        public static void MergeSort(int[] array, int start, int end)
        {
            if (start == end) return;

            var middle = (start + end) / 2;

            MergeSort(array, start, middle);
            MergeSort(array, middle + 1, end);
            Merge(array, start, middle, end);
        }

        public static void MergeSort(int[] array)
        {
            temporaryArray = new int[array.Length];
            MergeSort(array, 0, array.Length - 1);
        }

        public static int[] GenerateArray(int length)
        {
            var array = new int[length];
            for (int i = 0; i < array.Length; i++)
                array[i] = rnd.Next(1, 101);
            return array;
        }
    }
}
