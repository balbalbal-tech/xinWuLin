using System;
using UnityEngine;

public class ObjectController : MonoAdapter
{
	private ObjectBehaviour m_behaviour;

	public ObjectBehaviour behaviour => m_behaviour;

	public void Initialize(ObjectBehaviour clsInst)
	{
		m_behaviour = clsInst;
		Initialize((MonoBehaviour)(object)clsInst);
	}

	public static T GetController<T>(Component go) where T : ObjectController
	{
		ObjectBehaviour component = go.GetComponent<ObjectBehaviour>();
		if (!Object.op_Implicit((Object)(object)component))
		{
			return null;
		}
		return component.Instance as T;
	}

	public static T GetController<T>(GameObject go) where T : ObjectController
	{
		ObjectBehaviour component = go.GetComponent<ObjectBehaviour>();
		if (!Object.op_Implicit((Object)(object)component))
		{
			return null;
		}
		return component.Instance as T;
	}

	public static T GetControllerInParent<T>(GameObject go) where T : ObjectController
	{
		ObjectBehaviour componentInParent = go.GetComponentInParent<ObjectBehaviour>();
		if (!Object.op_Implicit((Object)(object)componentInParent))
		{
			return null;
		}
		return componentInParent.Instance as T;
	}

	public void Show()
	{
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
	}

	public void Hide()
	{
		if (base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(false);
		}
	}

	[Obsolete("This method is obsolete.")]
	public new void Invoke(string methodName, float time)
	{
	}

	[Obsolete("This method is obsolete.")]
	public void CancelInvoke(string coroutine)
	{
	}

	[Obsolete("This method is obsolete.")]
	public void CancelInvoke()
	{
	}
}
