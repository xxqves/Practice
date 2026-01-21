using System.Collections;

namespace Practice
{
    internal class MyList<T> : IEnumerable<T>
    {
        private T[] _array;
        private int _count;

        public int Count { get { return _count; } }

        public MyList()
        {
            _array = new T[100];
        }

        private void Enlarge()
        {
            T[] newArray = new T[_count * 2];
            Array.Copy(_array, newArray, _count);
            _array = newArray;
        }

        public void Add(T item)
        {
            if (_count == _array.Length)
            {
                Enlarge();
            }

            _array[_count] = item;
            _count++;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
            {
                yield return _array[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public T this[int index]
        {
            get 
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException();
                }
                return _array[index]; 
            }
            set 
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException();
                }
                _array[index] = value;
            }
        }

        public bool Contains(T item)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_array[i]!.Equals(item))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
