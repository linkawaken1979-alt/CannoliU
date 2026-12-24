using System;
using System.Collections.Generic;
using System.Text;

public static class StringCharExtensions
{
	public static string TrimRange(this string str, int startIndex, int endIndex)
	{
		char[] array = str.ToCharArray();
		int num = endIndex;
		int num2 = array.Length - 1;
		if (num2 < num)
		{
			num = num2;
		}
		StringBuilder stringBuilder = new StringBuilder(endIndex - startIndex + 1);
		for (int i = startIndex; i <= num; i++)
		{
			stringBuilder.Append(array[i]);
		}
		return stringBuilder.ToString();
	}

	public static string InverseBackSlashes(this string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		string[] array = str.Split(new string[1] { "\\" }, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i]);
			if (i != array.Length - 1)
			{
				stringBuilder.Append("/");
			}
		}
		return stringBuilder.ToString();
	}

	public static string InverseSlashes(this string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		string[] array = str.Split(new string[1] { "/" }, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i]);
			if (i != array.Length - 1)
			{
				stringBuilder.Append("\\");
			}
		}
		return stringBuilder.ToString();
	}

	public static bool ContainsStringOf(this string str, string[] strArr)
	{
		for (int i = 0; i < strArr.Length; i++)
		{
			if (str.Contains(strArr[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasStringOf(this string str, string[] strArr)
	{
		for (int i = 0; i < strArr.Length; i++)
		{
			if (str == strArr[i])
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsString(this string[] stringArr, string strValue)
	{
		for (int i = 0; i < stringArr.Length; i++)
		{
			if (stringArr[i].Contains(strValue))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasString(this string[] stringArr, string strValue)
	{
		for (int i = 0; i < stringArr.Length; i++)
		{
			if (stringArr[i] == strValue)
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindCharacter(this List<char[]> charList, char toBeFoundChar)
	{
		for (int i = 0; i < charList.Count; i++)
		{
			if (charList[i].FindCharacter(toBeFoundChar))
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindCharacter(this char[] charArr, char toBeFoundChar)
	{
		for (int i = 0; i < charArr.Length; i++)
		{
			if (charArr[i] == toBeFoundChar)
			{
				return true;
			}
		}
		return false;
	}
}
