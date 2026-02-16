using System;
using System.Collections;
using System.Collections.Generic;

namespace CustomStackQueue;

public class MyQueue<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;

    private T[] _items;
    private int _head;
    private int _tail;
    private int _count;

    public int Count => _count;

    public MyQueue(int initialCapacity = DefaultCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Initial capacity must be non-negative.");

        _items = initialCapacity == 0 ? Array.Empty<T>() : new T[initialCapacity];
        _head = 0;
        _tail = 0;
        _count = 0;
    }

    public void Enqueue(T item)
    {
        EnsureCapacityForOneMore();

        _items[_tail] = item;
        _tail = NextIndex(_tail);
        _count++;
    }

    public T Dequeue()
    {
        if (_count == 0)
           throw new InvalidOperationException("Cannot dequeue an empty queue.");

        T value = _items[_head];
        _items[_head] = default!;

        _head = NextIndex(_head);
        _count--;

        return value;
    }

    public T Peek()
    {
        if (_count == 0)
            throw new InvalidOperationException("Cannot peek an empty queue.");

        return _items[_head];
    }

    public void Clear()
    {
        if (_count == 0)
            return;

        if (_items.Length != 0)
        {
            if (_head < _tail)
            {
                Array.Clear(_items, _head, _count);
            }
            else
            {
                int rightSegmentLength = _items.Length - _head;
                Array.Clear(_items, _head, rightSegmentLength);
                Array.Clear(_items, 0, _tail);
            }
        }

        _head = 0;
        _tail = 0;
        _count = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
        {
            int index = _head + i;
            if ((uint)index >= (uint)_items.Length)
                index -= _items.Length;

            yield return _items[index];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private int NextIndex(int index)
    {
        index++;
        return index == _items.Length ? 0 : index;
    }

    private void EnsureCapacityForOneMore()
    {
        if (_items.Length > _count)
            return;

        int newCapacity = _items.Length == 0 ? DefaultCapacity : checked(_items.Length * 2);
        var newArray = new T[newCapacity];

        if (_count > 0)
        {
            if (_head < _tail)
            {
                Array.Copy(_items, _head, newArray, 0, _count);
            }
            else
            {
                int rightSegmentLength = _items.Length - _head;
                Array.Copy(_items, _head, newArray, 0, rightSegmentLength);
                Array.Copy(_items, 0, newArray, rightSegmentLength, _tail);
            }
        }

        _items = newArray;
        _head = 0;
        _tail = _count;
    }
}
