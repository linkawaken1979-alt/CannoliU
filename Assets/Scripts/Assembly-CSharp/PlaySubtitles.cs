using System.Text;
using UnityEngine;

public class PlaySubtitles
{
	private enum State
	{
		INITIAL = 0,
		PLAYING = 1,
		DONE = 2
	}

	private State state;

	private float startTime;

	private float timePaused;

	private int nextSubtitleIndex;

	private SubtitleType.SubtitleTiming currentSubtitle;

	private float lastPause;

	private bool paused;

	private UILabel label;

	private SubtitleType subtitleType;

	public PlaySubtitles(UILabel label, SubtitleType subtitleType)
	{
		this.label = label;
		this.subtitleType = subtitleType;
		if (subtitleType != null)
		{
			Play();
		}
		else
		{
			Debug.LogWarning("missing subtitles");
		}
	}

	public void Play()
	{
		if (state == State.INITIAL)
		{
			if (label != null)
			{
				label.text = string.Empty;
			}
			ChangeState(State.PLAYING);
			LevelGameState.Instance.EventApplicationFocus += OnApplicationGetFocus;
		}
	}

	public void Update(float timeElapsed)
	{
		if (state == State.PLAYING)
		{
			PlayUpdate(timeElapsed);
		}
	}

	public void Stop()
	{
		ChangeState(State.DONE);
	}

	public void OnApplicationGetFocus(bool focus)
	{
		if (paused == focus)
		{
			paused = !focus;
			if (focus)
			{
				timePaused += Time.realtimeSinceStartup - lastPause;
			}
			else
			{
				lastPause = Time.realtimeSinceStartup;
			}
		}
	}

	private float ElapsedTime()
	{
		if (paused)
		{
			return lastPause - startTime - timePaused;
		}
		return Time.realtimeSinceStartup - startTime - timePaused;
	}

	private void PlayUpdate(float timeElapsed)
	{
		if (subtitleType != null && nextSubtitleIndex < subtitleType.Subtitles.Length)
		{
			SubtitleType.SubtitleTiming subtitleTiming = subtitleType.Subtitles[nextSubtitleIndex];
			if (timeElapsed <= 0f)
			{
				timeElapsed = ElapsedTime();
			}
			if (subtitleTiming.ActivationTime <= timeElapsed)
			{
				nextSubtitleIndex++;
				currentSubtitle = subtitleTiming;
				if (label != null)
				{
					string text = Language.Get(currentSubtitle.TextId, "Sheet2").Replace("/n", "\n");
					if (!text.Contains("\n"))
					{
						int num = 60;
						StringBuilder stringBuilder = new StringBuilder(text);
						if (text.Length > num && text.Length < num * 2)
						{
							int num2 = text.IndexOf(' ', text.Length / 2 - 1);
							if (num2 >= 0)
							{
								stringBuilder[num2] = '\n';
							}
							text = stringBuilder.ToString();
						}
						else if (text.Length > num * 2)
						{
							int num3 = text.IndexOf(' ', (int)((float)text.Length * 0.333f) - 1);
							if (num3 >= 0)
							{
								stringBuilder[num3] = '\n';
							}
							num3 = text.IndexOf(' ', (int)((float)text.Length * 0.666f) - 1);
							if (num3 >= 0)
							{
								stringBuilder[num3] = '\n';
							}
							text = stringBuilder.ToString();
						}
					}
					label.text = text;
				}
			}
		}
		if (currentSubtitle != null && currentSubtitle.DisplayTime > 0f && currentSubtitle.ActivationTime + currentSubtitle.DisplayTime <= ElapsedTime())
		{
			if (label != null)
			{
				label.text = string.Empty;
			}
			currentSubtitle = null;
		}
	}

	private void ChangeState(State newState)
	{
		switch (newState)
		{
		case State.PLAYING:
			startTime = Time.realtimeSinceStartup;
			timePaused = 0f;
			nextSubtitleIndex = 0;
			break;
		case State.DONE:
			LevelGameState.Instance.EventApplicationFocus -= OnApplicationGetFocus;
			if (label != null)
			{
				label.text = string.Empty;
			}
			break;
		}
		state = newState;
	}
}
