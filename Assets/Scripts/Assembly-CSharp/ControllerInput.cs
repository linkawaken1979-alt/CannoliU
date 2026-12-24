using UnityEngine;

public static class ControllerInput
{
	public static bool AnyPressed()
	{
		if (WiiUControllerInput.AnyPressed)
		{
			return true;
		}
		for (int pad = 0; pad < 4; pad++)
		{
			KeybindingType bindingType = Data.KeybindingTypeId2Object((Data.KeybindingTypeId)((int)Data.KeybindingTypeId.PS4_CONTROLLER1 + pad));
			if (bindingType == null)
			{
				continue;
			}
			int count = bindingType.ActionDefaultKeyLinks.Length;
			for (int i = 0; i < count; i++)
			{
				string action = bindingType.GetAction(i);
				if (cInput.IsKeyDefined(action) && cInput.GetKeyDown(action))
				{
					return true;
				}
			}
		}
		return false;
	}
}
