using System;

public class EventDispatcher<T, U>
{
	private event Action<T, U> eventListener;

	public Delegate[] GetInvocationList()
	{
		return eventListener.GetInvocationList();
	}

	public void AddListener(Action<T, U> value)
	{
		if (value == null)
		{
			return;
		}
		if (eventListener == null)
		{
			eventListener = (Action<T, U>)Delegate.Combine(eventListener, value);
			return;
		}
		Delegate[] invocationList = eventListener.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			if (invocationList[i] == value)
			{
				return;
			}
		}
		eventListener = (Action<T, U>)Delegate.Combine(eventListener, value);
	}

	public void RemoveListener(Action<T, U> value)
	{
		if (eventListener != null)
		{
			eventListener = (Action<T, U>)Delegate.Remove(eventListener, value);
		}
	}

	public void ClearListeners()
	{
		eventListener = null;
	}

	public void FireEvent(T arg1, U arg2)
	{
		if (eventListener != null)
		{
			eventListener(arg1, arg2);
		}
	}
}
public class EventDispatcher<T>
{
	private event Action<T> eventListener;

	public void SetListener(Action<T> value)
	{
		eventListener = value;
	}

	public Action<T> GetListener()
	{
		return eventListener;
	}

	public void AddListener(Action<T> value)
	{
		if (value == null)
		{
			return;
		}
		if (eventListener == null)
		{
			eventListener = (Action<T>)Delegate.Combine(eventListener, value);
			return;
		}
		Delegate[] invocationList = eventListener.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			if (invocationList[i] == value)
			{
				return;
			}
		}
		eventListener = (Action<T>)Delegate.Combine(eventListener, value);
	}

	public void RemoveListener(Action<T> value)
	{
		if (eventListener != null)
		{
			eventListener = (Action<T>)Delegate.Remove(eventListener, value);
		}
	}

	public void ClearListeners()
	{
		eventListener = null;
	}

	public void FireEvent(T message)
	{
		if (eventListener != null)
		{
			eventListener(message);
		}
	}
}
public class EventDispatcher
{
	public bool HasListeners
	{
		get
		{
			return eventListener != null;
		}
	}

	private event Action eventListener;

	public virtual void AddListener(Action value)
	{
		if (value == null)
		{
			return;
		}
		if (eventListener == null)
		{
			eventListener = (Action)Delegate.Combine(eventListener, value);
			return;
		}
		Delegate[] invocationList = eventListener.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			if (invocationList[i] == value)
			{
				return;
			}
		}
		eventListener = (Action)Delegate.Combine(eventListener, value);
	}

	public virtual void RemoveListener(Action value)
	{
		if (eventListener != null)
		{
			eventListener = (Action)Delegate.Remove(eventListener, value);
		}
	}

	public void ClearListeners()
	{
		eventListener = null;
	}

	public virtual void FireEvent()
	{
		if (eventListener != null)
		{
			eventListener();
		}
	}
}
