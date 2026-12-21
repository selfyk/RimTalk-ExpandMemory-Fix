using System;

namespace RimTalk.Memory.Utils;

public class RimRingBuffer<T>
{
	private readonly T[] _buffer;

	private readonly int _capacity;

	private readonly int _capacityMask;

	private int _head;

	private int _count;

	public int Count => _count;

	public T this[int index]
	{
		get
		{
			if (index < 0 || index >= _count)
			{
				throw new IndexOutOfRangeException($"Index {index} is out of range (Count: {_count})");
			}
			return _buffer[(_head + index) & _capacityMask];
		}
	}

	public RimRingBuffer(int newCapacity)
	{
		_capacity = NextPowerOfTwo(newCapacity);
		_buffer = new T[_capacity];
		_capacityMask = _capacity - 1;
	}

	private static int NextPowerOfTwo(int value)
	{
		if (value <= 1) return 1;
		int power = 1;
		while (power < value)
		{
			power <<= 1;
		}
		return power;
	}

	public void Add(T item)
	{
		_buffer[(_head + _count) & _capacityMask] = item;
		if (_count < _capacity)
		{
			_count++;
		}
		else
		{
			_head = (_head + 1) & _capacityMask;
		}
	}

	public void Clear()
	{
		_head = 0;
		_count = 0;
		Array.Clear(_buffer, 0, _buffer.Length);
	}
}
