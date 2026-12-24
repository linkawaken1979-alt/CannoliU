using System;

public class PriorityQueue<T>
{
	private Heap<T> heap;

	public PriorityQueue(Func<T, T, bool> firstIsBetterOrEqual)
	{
		heap = new Heap<T>(firstIsBetterOrEqual);
	}

	public void Add(T element)
	{
		heap.Add(element);
	}

	public T GetBest()
	{
		return heap.Pop();
	}

	public bool IsEmpty()
	{
		return heap.IsEmpty();
	}

	public T Peek()
	{
		return heap.Peek();
	}

	public void HigherPriority(T element)
	{
		heap.HigherPriority(element);
	}

	public bool Contains(T t)
	{
		return heap.Contains(t);
	}

	public override string ToString()
	{
		return heap.ToString();
	}
}
