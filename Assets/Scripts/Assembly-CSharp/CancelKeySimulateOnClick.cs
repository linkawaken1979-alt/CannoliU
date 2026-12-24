using UnityEngine;

public class CancelKeySimulateOnClick : MonoBehaviour
{
	public GameObject target;

	public new UICamera camera;

	public GameObject[] selectionExceptions;

	public static int lastFrameCount;

	private bool backBtnClicked;

	public void Update()
	{
		if (PlayerNameEntry.IsOpenOrJustClosed)
		{
			return;
		}
		backBtnClicked = WiiUControllerInput.IsWiiU && WiiUControllerInput.CancelPressed;
		if (!WiiUControllerInput.IsWiiU)
		{
			for (int i = 0; i < SettingsSave.playerKeybindingTypes.Length; i++)
			{
				KeybindingType bindingType = Data.KeybindingTypeId2Object((Data.KeybindingTypeId)SettingsSave.playerKeybindingTypes[i]);
				if (bindingType == null)
				{
					continue;
				}
				string backAction = bindingType.GetBackBtnAction();
				if (cInput.IsKeyDefined(backAction) && cInput.GetKeyDown(backAction))
				{
					backBtnClicked = true;
				}
			}
		}
		TryBack(backBtnClicked);
	}

	public void TryBack(bool backBtnClicked = false)
	{
		if (backBtnClicked && UIPopupList.selectedPopupList != null)
		{
			UIPopupList.selectedPopupList.Close();
		}
		else
		{
			if ((backBtnClicked && ManagePlayersWindowBase.ResetCounting()) || !(target != null) || Time.frameCount <= lastFrameCount || !backBtnClicked)
			{
				return;
			}
			if (selectionExceptions.Length > 0)
			{
				GameObject[] array = selectionExceptions;
				foreach (GameObject gameObject in array)
				{
					if (gameObject == UICamera.selectedObject)
					{
						return;
					}
				}
			}
			lastFrameCount = Time.frameCount;
			UIPlaySound.forceOnClickSound = true;
			target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
			UIPlaySound.forceOnClickSound = false;
		}
	}
}
