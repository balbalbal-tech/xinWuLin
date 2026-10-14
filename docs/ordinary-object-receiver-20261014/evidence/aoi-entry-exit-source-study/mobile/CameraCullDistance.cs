using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraCullDistance : MonoBehaviour
{
	private Camera m_Camera;

	public float m_DefaultLayerCullDist;

	public float m_MiddleLayerCullDist;

	public float m_FarLayerCullDist;

	public LayerMask m_MiddleLayer;

	public LayerMask m_FarLayer;

	public LayerMask m_NeverCullLayer;

	public float[] distances;

	private void Start()
	{
		m_Camera = ((Component)this).gameObject.GetComponent<Camera>();
		SetCullDistance(set: true);
	}

	public void SetCullDistance(bool set, float percent = 1f)
	{
		if (set)
		{
			if (!Object.op_Implicit((Object)(object)m_Camera))
			{
				return;
			}
			for (int i = 0; i < 32; i++)
			{
				if ((((LayerMask)(ref m_NeverCullLayer)).value & (1 << i)) != 0)
				{
					distances[i] = 0f;
				}
				else if ((((LayerMask)(ref m_FarLayer)).value & (1 << i)) != 0)
				{
					distances[i] = m_FarLayerCullDist * percent;
				}
				else if ((((LayerMask)(ref m_MiddleLayer)).value & (1 << i)) != 0)
				{
					distances[i] = m_MiddleLayerCullDist * percent;
				}
				else
				{
					distances[i] = m_DefaultLayerCullDist * percent;
				}
			}
			m_Camera.layerCullDistances = distances;
		}
		else if (Object.op_Implicit((Object)(object)m_Camera))
		{
			for (int j = 0; j < 32; j++)
			{
				distances[j] = 0f;
			}
			m_Camera.layerCullDistances = distances;
		}
	}

	public void SetCullDistanceDirectly(float[] dists)
	{
		if (dists != null && dists.Length == 32 && Object.op_Implicit((Object)(object)m_Camera))
		{
			m_Camera.layerCullDistances = dists;
		}
	}

	public void SetToCutSceneDistance()
	{
		if (!Object.op_Implicit((Object)(object)m_Camera))
		{
			return;
		}
		float[] array = new float[32];
		for (int i = 0; i < 32; i++)
		{
			if ((((LayerMask)(ref m_NeverCullLayer)).value & (1 << i)) != 0 || (((LayerMask)(ref m_FarLayer)).value & (1 << i)) != 0 || (((LayerMask)(ref m_MiddleLayer)).value & (1 << i)) != 0)
			{
				array[i] = distances[i];
			}
			else
			{
				array[i] = 80f;
			}
		}
		m_Camera.layerCullDistances = array;
	}

	private void Update()
	{
	}

	public CameraCullDistance()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		m_MiddleLayer = LayerMask.op_Implicit(0);
		m_FarLayer = LayerMask.op_Implicit(0);
		m_NeverCullLayer = LayerMask.op_Implicit(0);
		distances = new float[32];
		((MonoBehaviour)this)._002Ector();
	}
}
