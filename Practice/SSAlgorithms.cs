namespace Practice
{
    public static class SSAlgorithms
    {
        public static Array Combine(params Array[] array)
        {
            if (array.Length == 0)
            {
                return null!;
            }
            else if (array.Length == 1)
            {
                return array[0];
            }

            Type eleType = array[0].GetType().GetElementType()!;

            int length = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].GetType().GetElementType() != eleType)
                {
                    return null!;
                }
                length += array[i].Length;
            }

            int counter = 0;

            Array result = Array.CreateInstance(eleType, length);

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    result.SetValue(array[j].GetValue(j), counter);
                    counter++;
                }
            }

            return result;
        }
    }
}
