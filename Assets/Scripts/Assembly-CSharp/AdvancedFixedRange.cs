using System;
using UnityEngine;

[Serializable]
public class AdvancedFixedRange
{
	[SerializeField]
	public float left;

	[SerializeField]
	public float right;

	[SerializeField]
	public float up;

	[SerializeField]
	public float down;

	public AdvancedFixedRange(AdvancedFixedRange range)
	{
		left = range.left;
		right = range.right;
		up = range.up;
		down = range.down;
	}

	public AdvancedFixedRange(float l, float r, float u, float d)
	{
		left = l;
		right = r;
		up = u;
		down = d;
	}

	public override string ToString()
	{
		return "(Left: " + left + ", right: " + right + ", up: " + up + ", down: " + down + ")";
	}

	public static AdvancedFixedRange operator *(AdvancedFixedRange fixedRange, float fl)
	{
		AdvancedFixedRange advancedFixedRange = new AdvancedFixedRange(fixedRange);
		advancedFixedRange.left *= fl;
		advancedFixedRange.right *= fl;
		advancedFixedRange.up *= fl;
		advancedFixedRange.down *= fl;
		return advancedFixedRange;
	}

	public static AdvancedFixedRange operator +(AdvancedFixedRange fixedRange, AdvancedFixedRange otherRange)
	{
		AdvancedFixedRange advancedFixedRange = new AdvancedFixedRange(fixedRange);
		advancedFixedRange.left += otherRange.left;
		advancedFixedRange.right += otherRange.right;
		advancedFixedRange.up += otherRange.up;
		advancedFixedRange.down += otherRange.down;
		return advancedFixedRange;
	}
}
