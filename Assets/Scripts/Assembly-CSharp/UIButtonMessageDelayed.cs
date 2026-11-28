using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Message Delayed")]
public class UIButtonMessageDelayed : UIButtonMessage
{
	public float delaySecs;

	protected override void Send()
	{
		StartCoroutine(DelayedSendCoroutine(delaySecs));
	}

	private IEnumerator DelayedSendCoroutine(float secs)
	{
		if (secs > 0f)
		{
			yield return new WaitForSeconds(secs);
		}
		_003CSend_003E__BaseCallProxy0();
	}

	[CompilerGenerated]
	[DebuggerHidden]
	private void _003CSend_003E__BaseCallProxy0()
	{
		base.Send();
	}
}
