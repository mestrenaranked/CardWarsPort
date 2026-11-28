using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Boo.Lang.Runtime;
using CompilerGenerated;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class KFFNetwork : MonoBehaviour
{
	[Serializable]
	public enum ErrorID
	{
		None,
		Generic,
		NotLoggedIn,
		InvalidClientVersion
	}

	[Serializable]
	[XmlRoot("RequestResult")]
	public class WWWRequestResult : KFFDictionary
	{
		public override bool isValid()
		{
			return IsValid();
		}

		public virtual bool IsValid()
		{
			int num;
			if (entries.Count < 2)
			{
				num = 0;
			}
			else
			{
				KFFDictionaryEntry kFFDictionaryEntry = entries[0];
				if (kFFDictionaryEntry.key != "ERROR_ID")
				{
					num = 0;
				}
				else if (int.Parse(kFFDictionaryEntry.value) != 0)
				{
					num = 0;
				}
				else
				{
					kFFDictionaryEntry = entries[1];
					num = ((!(kFFDictionaryEntry.key != "ERROR_MSG")) ? 1 : 0);
				}
			}
			return (byte)num != 0;
		}
	}

	[Serializable]
	public class WWWInfo
	{
		public WWW www;

		public __WWWInfo_callback_0024callable1_002464_32__ callback;

		public object callbackParam;

		public string url;

		public WWWForm form;

		public bool rawRequest;

		public byte[] postData;

		public Dictionary<string, string> headers;

		public bool queued;

		public bool active;

		public int version;

		public WWWInfo()
		{
			version = -1;
			form = null;
			rawRequest = false;
			postData = null;
			headers = null;
		}
	}

	[NonSerialized]
	public static __KFFNetwork_deserializeJSONCallback_0024callable0_002419_53__ deserializeJSONCallback;

	private List<WWWInfo> wwwList;

	private int activeRequestCount;

	private int currSleepTimeout;

	[NonSerialized]
	private static KFFNetwork the_instance;

	[NonSerialized]
	public static int MAX_CONCURRENT_WWW_REQUEST_COUNT = 3;

	public KFFNetwork()
	{
		wwwList = new List<WWWInfo>();
	}

	public static KFFNetwork GetInstance()
	{
		if (!the_instance)
		{
			the_instance = (KFFNetwork)UnityEngine.Object.FindObjectOfType(typeof(KFFNetwork));
		}
		if (Application.isPlaying && !the_instance)
		{
			GameObject gameObject = new GameObject();
			if ((bool)gameObject)
			{
				the_instance = (KFFNetwork)gameObject.AddComponent(typeof(KFFNetwork));
			}
			if ((bool)gameObject)
			{
				gameObject.transform.position = new Vector3(999999f, 999999f, 999999f);
				gameObject.name = "AutomaticallyCreatedNetwork";
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}
		return the_instance;
	}

	public virtual WWWInfo SendWWWRequest(string url, __WWWInfo_callback_0024callable1_002464_32__ WWWRequestCallback, object callbackParam)
	{
		return SendWWWRequestWithForm(null, url, WWWRequestCallback, callbackParam, false);
	}

	public virtual WWWInfo SendWWWRequestWithForm(WWWForm form, string url, __WWWInfo_callback_0024callable1_002464_32__ WWWRequestCallback, object callbackParam)
	{
		return SendWWWRequestWithForm(form, url, WWWRequestCallback, callbackParam, false);
	}

	public virtual WWWInfo SendWWWRequestWithForm(WWWForm form, string url, __WWWInfo_callback_0024callable1_002464_32__ WWWRequestCallback, object callbackParam, bool rawrequest)
	{
		return SendWWWRequestWithForm(form, url, WWWRequestCallback, callbackParam, rawrequest, null, null);
	}

	public virtual WWWInfo SendWWWRequestWithForm(WWWForm form, string url, __WWWInfo_callback_0024callable1_002464_32__ WWWRequestCallback, object callbackParam, bool rawrequest, byte[] postData, Dictionary<string, string> headers)
	{
		WWWInfo wWWInfo = null;
		if (activeRequestCount < MAX_CONCURRENT_WWW_REQUEST_COUNT)
		{
			WWW wWW = null;
			if (!RuntimeServices.EqualityOperator(postData, null) && !RuntimeServices.EqualityOperator(headers, null))
			{
				wWW = new WWW(url, postData, headers);
			}
			else
			{
				wWW = ((!RuntimeServices.EqualityOperator(form, null)) ? new WWW(url, form) : new WWW(url));
			}
			if (!RuntimeServices.EqualityOperator(wWW, null))
			{
				wWWInfo = new WWWInfo();
				wWWInfo.www = wWW;
				wWWInfo.queued = false;
				wWWInfo.active = true;
				activeRequestCount++;
			}
		}
		else
		{
			wWWInfo = new WWWInfo();
			wWWInfo.www = null;
			wWWInfo.queued = true;
			wWWInfo.active = false;
		}
		if (!RuntimeServices.EqualityOperator(wWWInfo, null))
		{
			wWWInfo.callback = WWWRequestCallback;
			wWWInfo.callbackParam = callbackParam;
			wWWInfo.url = url;
			wWWInfo.form = form;
			wWWInfo.rawRequest = rawrequest;
			wWWInfo.postData = postData;
			wWWInfo.headers = headers;
			wwwList.Add(wWWInfo);
		}
		else if (WWWRequestCallback != null)
		{
			WWWRequestCallback(null, null, null, callbackParam);
		}
		return wWWInfo;
	}

	public virtual WWWInfo LoadFromCacheOrDownload(string url, int version, __WWWInfo_callback_0024callable1_002464_32__ WWWRequestCallback, object callbackParam)
	{
		WWWInfo wWWInfo = null;
		if (activeRequestCount < MAX_CONCURRENT_WWW_REQUEST_COUNT)
		{
			WWW wWW = WWW.LoadFromCacheOrDownload(url, version);
			if (!RuntimeServices.EqualityOperator(wWW, null))
			{
				wWWInfo = new WWWInfo();
				wWWInfo.www = wWW;
				wWWInfo.queued = false;
				wWWInfo.active = true;
				wWWInfo.version = version;
				activeRequestCount++;
			}
		}
		else
		{
			wWWInfo = new WWWInfo();
			wWWInfo.www = null;
			wWWInfo.queued = true;
			wWWInfo.active = false;
			wWWInfo.version = version;
		}
		if (!RuntimeServices.EqualityOperator(wWWInfo, null))
		{
			wWWInfo.callback = WWWRequestCallback;
			wWWInfo.callbackParam = callbackParam;
			wWWInfo.url = url;
			wWWInfo.form = null;
			wWWInfo.rawRequest = true;
			wwwList.Add(wWWInfo);
		}
		else if (WWWRequestCallback != null)
		{
			WWWRequestCallback(null, null, null, callbackParam);
		}
		return wWWInfo;
	}

	public virtual void CancelWWWRequest(WWWInfo info)
	{
		if (!RuntimeServices.EqualityOperator(info, null))
		{
			if ((info.active || info.queued) && info.callback != null)
			{
				info.callback(info, null, null, info.callbackParam);
			}
			if (info.active && activeRequestCount > 0)
			{
				activeRequestCount--;
			}
			wwwList.Remove(info);
		}
	}

	public virtual void Update()
	{
		int num = ((wwwList.Count > 0) ? (-1) : (-2));
		if (currSleepTimeout != num)
		{
			currSleepTimeout = num;
			Screen.sleepTimeout = num;
		}
		for (int num2 = wwwList.Count - 1; num2 >= 0; num2--)
		{
			WWWInfo wWWInfo = wwwList[num2];
			if (wWWInfo.queued)
			{
				if (activeRequestCount < MAX_CONCURRENT_WWW_REQUEST_COUNT)
				{
					string url = wWWInfo.url;
					WWW wWW = null;
					if (wWWInfo.version >= 0)
					{
						wWW = WWW.LoadFromCacheOrDownload(url, wWWInfo.version);
					}
					else if (!RuntimeServices.EqualityOperator(wWWInfo.postData, null) && !RuntimeServices.EqualityOperator(wWWInfo.headers, null))
					{
						wWW = new WWW(url, wWWInfo.postData, wWWInfo.headers);
					}
					else
					{
						wWW = ((!RuntimeServices.EqualityOperator(wWWInfo.form, null)) ? new WWW(url, wWWInfo.form) : new WWW(url));
					}
					if (!RuntimeServices.EqualityOperator(wWW, null))
					{
						wWWInfo.www = wWW;
						wWWInfo.queued = false;
						wWWInfo.active = true;
						activeRequestCount++;
					}
					else
					{
						if (wWWInfo.callback != null && wWWInfo.callback != null)
						{
							wWWInfo.callback(wWWInfo, null, null, wWWInfo.callbackParam);
						}
						wwwList.RemoveAt(num2);
					}
				}
			}
			else if (RuntimeServices.EqualityOperator(wWWInfo.www, null) || wWWInfo.www.isDone || !string.IsNullOrEmpty(wWWInfo.www.error))
			{
				object arg = null;
				string text = null;
				bool flag = true;
				if (!RuntimeServices.EqualityOperator(wWWInfo.www, null) && wWWInfo.www.error == null)
				{
					if (wWWInfo.rawRequest)
					{
						arg = wWWInfo.www;
						text = ((wWWInfo.www != null) ? wWWInfo.www.error : null);
					}
					else
					{
						try
						{
							object obj = null;
							if (deserializeJSONCallback != null)
							{
								obj = deserializeJSONCallback(wWWInfo.www.text);
							}
							Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
							WWWRequestResult wWWRequestResult = null;
							if (!RuntimeServices.EqualityOperator(dictionary, null))
							{
								wWWRequestResult = new WWWRequestResult();
								IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(dictionary.Keys);
								while (enumerator.MoveNext())
								{
									object obj2 = enumerator.Current;
									if (!(obj2 is string))
									{
										obj2 = RuntimeServices.Coerce(obj2, typeof(string));
									}
									string text2 = (string)obj2;
									if (!RuntimeServices.EqualityOperator(dictionary[text2], null))
									{
										if (RuntimeServices.EqualityOperator(dictionary[text2].GetType(), typeof(float)))
										{
											float value = RuntimeServices.UnboxSingle(dictionary[text2]);
											UnityRuntimeServices.Update(enumerator, text2);
											wWWRequestResult.SetValue(text2, value);
											UnityRuntimeServices.Update(enumerator, text2);
										}
										else if (RuntimeServices.EqualityOperator(dictionary[text2].GetType(), typeof(long)))
										{
											int value2 = RuntimeServices.UnboxInt32(dictionary[text2]);
											UnityRuntimeServices.Update(enumerator, text2);
											wWWRequestResult.SetValue(text2, value2);
											UnityRuntimeServices.Update(enumerator, text2);
										}
										else if (RuntimeServices.EqualityOperator(dictionary[text2].GetType(), typeof(string)))
										{
											wWWRequestResult.SetValue(text2, dictionary[text2] as string);
											UnityRuntimeServices.Update(enumerator, text2);
										}
									}
									else
									{
										wWWRequestResult.SetValue(text2, null);
										UnityRuntimeServices.Update(enumerator, text2);
									}
								}
							}
							text = ((!RuntimeServices.EqualityOperator(wWWInfo.www, null)) ? wWWInfo.www.error : null);
							if (!RuntimeServices.EqualityOperator(wWWRequestResult, null))
							{
								arg = wWWRequestResult;
								wWWRequestResult.CreateDictionary();
							}
						}
						catch (Exception ex)
						{
							text = string.Concat("Error parsing JSON: ", wWWInfo.url, "\n\nerror: ", ex, "\n\nwww.text:\n", wWWInfo.www.text);
						}
					}
				}
				else
				{
					text = ((wWWInfo.www != null) ? wWWInfo.www.error : null);
				}
				if (wWWInfo.callback != null && flag)
				{
					wWWInfo.callback(wWWInfo, arg, text, wWWInfo.callbackParam);
				}
				wwwList.RemoveAt(num2);
				activeRequestCount--;
			}
		}
	}

	public static void SetMaxConcurrentWWWRequestCount(int count)
	{
		MAX_CONCURRENT_WWW_REQUEST_COUNT = count;
	}

	public static int GetMaxConcurrentWWWRequestCount()
	{
		return MAX_CONCURRENT_WWW_REQUEST_COUNT;
	}

	public virtual void Main()
	{
	}
}
