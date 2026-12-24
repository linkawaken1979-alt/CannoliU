using System;

public class HintType
{
	public string TextId { get; private set; }

	private string Button1Id { get; set; }

	private string Button2Id { get; set; }

	public float MinShowTime
	{
		get
		{
			return 2f;
		}
	}

	public bool ShowGlobally
	{
		get
		{
			return Button1Id == null && Button2Id == null;
		}
	}

	public HintType(string textId, string button1Id = null, string button2Id = null)
	{
		TextId = textId;
		Button1Id = button1Id;
		Button2Id = button2Id;
	}

	public Func<string, string> GetTextFunction(string playerControllerId)
	{
		return (string text) =>
		{
			if (Button2Id != null)
			{
				string text2 = playerControllerId + "_" + Button2Id;
				text = ((!cInput.IsKeyDefined(text2)) ? text.Replace("<2>", "None") : text.Replace("<2>", Data.RawKeyFormatToText(cInput.GetText(text2), text2)));
			}
			if (Button1Id != null)
			{
				string text3 = playerControllerId + "_" + Button1Id;
				text = ((!cInput.IsKeyDefined(text3)) ? text.Replace("<1>", "None") : text.Replace("<1>", Data.RawKeyFormatToText(cInput.GetText(text3), text3)));
			}
			return text;
		};
	}
}
