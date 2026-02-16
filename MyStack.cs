using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomStackQueue
{
    public class MyStack<T> : IEnumerable<T>
    {
        private const int DefaultCapacity = 4;

        private T[] _items;
        private int _count;

        public int Count => _count;

        public MyStack(int initial = DefaultCapacity)
        {
            if (initial < 0)
                throw new ArgumentOutOfRangeException(nameof(initial), "Initial capacity must be non-negative.");

            _items = initial == 0 ? Array.Empty<T>() : new T[initial];
            _count = 0;
        }

        public void Push(T item)
        {
            EnsureCapacity();
            _items[_count] = item;
            _count++;
        }

        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Cannot peek an empty stack.");

            return _items[_count - 1];
        }

        public T Pop()
        {
            if (_count == 0)
                throw new InvalidOperationException("Cannot pop an empty stack.");

            int lastIndex = _count - 1;
            T value = _items[lastIndex];

            _items[lastIndex] = default!;
            _count--;

            return value;
        }

        public void Clear()
        {
            if (_count == 0)
                return;

            Array.Clear(_items, 0, _count);
            _count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = _count - 1; i >= 0; i--)
                yield return _items[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private void EnsureCapacity()
        {
            if (_items.Length > _count)
                return;

            int newCapacity = _items.Length == 0 ? DefaultCapacity : checked(_items.Length * 2);

            var newArray = new T[newCapacity];
            Array.Copy(_items, newArray, _count);

            _items = newArray;
        }
    }
}
