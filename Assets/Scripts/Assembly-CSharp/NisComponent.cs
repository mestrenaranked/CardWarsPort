using System;
using UnityEngine;

public class NisComponent : MonoBehaviour
{
	private bool _showSkipPrompt;

	public bool ShowSkipPrompt
	{
		get
		{
			return _showSkipPrompt;
		}
	}

	public event Action<NisComponent> onComplete;

	public event Action<NisComponent, bool> onShowSkipPrompt;

	public NisComponent(bool showSkipPromptInitial = true)
	{
		_showSkipPrompt = showSkipPromptInitial;
	}

	protected virtual void SetShowSkipPrompt(bool showPrompt)
	{
		if (showPrompt != _showSkipPrompt)
		{
			_showSkipPrompt = showPrompt;
			if (onShowSkipPrompt != null)
			{
				onShowSkipPrompt(this, showPrompt);
			}
		}
	}

	protected virtual void SetComplete()
	{
		if (onComplete != null)
		{
			onComplete(this);
		}
	}
}
