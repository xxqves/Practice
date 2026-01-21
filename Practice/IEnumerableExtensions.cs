namespace Practice
{
    internal static class IEnumerableExtensions
    {
        public static IEnumerable<T> MyWhere<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
        {
            foreach (var item in collection)
            {
                if (predicate(item))
                {
                    yield return item;
                }
            }
        }

        public static IEnumerable<TOut> MySelect<TIn, TOut>(this IEnumerable<TIn> enumerable, Func<TIn, TOut> selector)
        {
            foreach (var e in enumerable)
            {
                yield return selector(e);
            }
        }

        public static List<T> MyToList<T>(this IEnumerable<T> enumerable)
        {
            var list = new List<T>();
            foreach (var e in enumerable)
            {
                list.Add(e);
            }
            return list;
        }

        public static T MyFirstOrDefault<T>(this IEnumerable<T> source, Func<T, bool> filter)
        {
            foreach (var e in source)
            {
                if (filter(e))
                    return e;
            }

            return default(T)!;
        }

        public static IEnumerable<T> MyTake<T>(this IEnumerable<T> source, int count)
        {
            if (count >= source.Count())
            {
                foreach (var e in source)
                {
                    yield return e;
                }
                yield break;
            }

            foreach (var e in source)
            {
                yield return e;
                count--;
                if (count == 0)
                {
                    yield break;
                }
            }
        }
    }
}
