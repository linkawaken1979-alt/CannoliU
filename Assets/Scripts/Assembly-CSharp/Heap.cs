using System;
using System.Collections.Generic;
using System.Text;

public class Heap<T>
{
	private List<T> elements = new List<T>();

	private Func<T, T, bool> firstIsBetterOrEqual;

	public Heap(Func<T, T, bool> firstIsBetterOrEqual)
	{
		this.firstIsBetterOrEqual = firstIsBetterOrEqual;
	}

	public void Add(T e)
	{
		int num = elements.Count;
		while (num > 0 && firstIsBetterOrEqual(e, elements[(num - 1) / 2]))
		{
			if (num >= elements.Count)
			{
				elements.Add(elements[(num - 1) / 2]);
			}
			else
			{
				elements[num] = elements[(num - 1) / 2];
			}
			num = (num - 1) / 2;
		}
		if (num >= elements.Count)
		{
			elements.Add(e);
		}
		else
		{
			elements[num] = e;
		}
	}

	public void HigherPriority(T e)
	{
		int num = elements.FindIndex((T el) => el.Equals(e));
		if (num >= 0)
		{
			while (num > 0 && firstIsBetterOrEqual(e, elements[(num - 1) / 2]))
			{
				elements[num] = elements[(num - 1) / 2];
				num = (num - 1) / 2;
			}
			elements[num] = e;
		}
	}

	public T Pop()
	{
		if (IsEmpty())
		{
			return default(T);
		}
		T result = elements[0];
		T val = elements[elements.Count - 1];
		int num = 0;
		while (true)
		{
			int num2 = 2 * num + 1;
			int num3 = 2 * num + 2;
			if (num2 >= elements.Count)
			{
				break;
			}
			if (num3 >= elements.Count)
			{
				T val2 = elements[num2];
				if (firstIsBetterOrEqual(val, val2))
				{
					break;
				}
				elements[num] = val2;
				num = num2;
				continue;
			}
			T val3 = elements[num2];
			T val4 = elements[num3];
			if (firstIsBetterOrEqual(val, val3))
			{
				if (firstIsBetterOrEqual(val, val4))
				{
					break;
				}
				elements[num] = val4;
				num = num3;
			}
			else if (firstIsBetterOrEqual(val4, val3))
			{
				elements[num] = val4;
				num = num3;
			}
			else
			{
				elements[num] = val3;
				num = num2;
			}
		}
		elements[num] = val;
		elements.RemoveAt(elements.Count - 1);
		return result;
	}

	public bool IsEmpty()
	{
		return elements.Count <= 0;
	}

	public bool Contains(T t)
	{
		return elements.Contains(t);
	}

	public T Peek()
	{
		if (IsEmpty())
		{
			return default(T);
		}
		return elements[0];
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < elements.Count; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(" ");
			}
			stringBuilder.Append(elements[i]);
		}
		return stringBuilder.ToString();
	}
}
