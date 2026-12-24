using System.Reflection;
using UnityEngine;

[AddComponentMenu("AVPro QuickTime/Texture Apply")]
public class AVProQuickTimeTextureApply : MonoBehaviour
{
	public AVProQuickTimeMovie _movie;

	public Component _component;

	public string _fieldName = "texture";

	private void Start()
	{
		if (_movie != null && _movie.OutputTexture != null)
		{
			ApplyMapping(_movie.OutputTexture);
		}
	}

	private void Update()
	{
		if (_movie != null && _movie.OutputTexture != null)
		{
			ApplyMapping(_movie.OutputTexture);
		}
	}

	private void ApplyMapping(Texture texture)
	{
		if (!(_component != null))
		{
			return;
		}
		FieldInfo[] fields = _component.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.Name == _fieldName)
			{
				fieldInfo.SetValue(_component, texture);
				break;
			}
		}
	}

	public void OnDisable()
	{
		ApplyMapping(null);
	}
}
