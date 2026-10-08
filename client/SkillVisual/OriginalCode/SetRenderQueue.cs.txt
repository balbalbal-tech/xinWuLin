using System;
using System.Collections.Generic;
using UnityEngine;

public class SetRenderQueue : MonoBehaviour
{
	public enum RenderOrder
	{
		FRONT,
		BACK
	}

	public enum RenderType
	{
		PARTICLES = 1,
		MESHES,
		MESHES_AND_PARTICLES
	}

	public UIWidget m_target;

	public RenderOrder m_order;

	public RenderType m_type = RenderType.PARTICLES;

	public int m_layerNum = 1;

	public bool m_IsSharedMaterial;

	public bool m_bResetScaleMode;

	public bool m_bPanelClip;

	public Action ResetUIRenderQueue;

	private List<ParticleSystem> ps = new List<ParticleSystem>();

	private List<ParticleSystemScalingMode> psMode = new List<ParticleSystemScalingMode>();

	private List<MeshFilter> meshes = new List<MeshFilter>();

	private List<SkinnedMeshRenderer> skinMeshes = new List<SkinnedMeshRenderer>();

	private int _lastQueue;

	private bool m_bIsStarted;

	private bool m_bReset;

	public UIWidget Target
	{
		get
		{
			return m_target;
		}
		set
		{
			m_target = value;
			_lastQueue = 0;
		}
	}

	public void RefreahLayer()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		ps.Clear();
		psMode.Clear();
		meshes.Clear();
		skinMeshes.Clear();
		ParticleSystem[] componentsInChildren = ((Component)this).GetComponentsInChildren<ParticleSystem>(true);
		if (componentsInChildren != null)
		{
			ps.AddRange(componentsInChildren);
			for (int i = 0; i < ps.Count; i++)
			{
				List<ParticleSystemScalingMode> list = psMode;
				MainModule main = ps[i].main;
				list.Add(((MainModule)(ref main)).scalingMode);
			}
		}
		MeshFilter[] componentsInChildren2 = ((Component)this).GetComponentsInChildren<MeshFilter>(true);
		if (componentsInChildren2 != null)
		{
			meshes.AddRange(componentsInChildren2);
		}
		SkinnedMeshRenderer[] componentsInChildren3 = ((Component)this).GetComponentsInChildren<SkinnedMeshRenderer>(true);
		skinMeshes.AddRange(componentsInChildren3);
		if (componentsInChildren3 != null)
		{
			skinMeshes.AddRange(componentsInChildren3);
		}
	}

	private void Awake()
	{
		if ((Object)(object)m_target != (Object)null && (Object)(object)m_target.panel != (Object)null)
		{
			m_bIsStarted = true;
		}
	}

	protected virtual void Start()
	{
		Reset();
	}

	protected virtual void OnDestroy()
	{
		ResetRenderQueue();
	}

	public void Refresh()
	{
		m_bReset = true;
	}

	private void Reset()
	{
		RefreahLayer();
		RefreshRenderQueue();
	}

	private void Update()
	{
		if ((Object)(object)m_target != (Object)null && (Object)(object)m_target.panel != (Object)null)
		{
			if (!m_bIsStarted)
			{
				UIPanel panel = m_target.panel;
				panel.onDrawCallUpdate = (UIPanel.OnDrawCallUpdate)Delegate.Combine(panel.onDrawCallUpdate, new UIPanel.OnDrawCallUpdate(UpdateDrawCall));
				m_bIsStarted = true;
			}
			if (m_bReset)
			{
				Reset();
				m_bReset = false;
			}
		}
	}

	public void RefreshRenderQueue()
	{
		_lastQueue = 0;
		UpdateDrawCall();
	}

	public void UpdateDrawCall()
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_target == (Object)null || ((Object)(object)m_target.drawCall == (Object)null && (Object)(object)m_target.panel == (Object)null))
		{
			return;
		}
		int num = (((Object)(object)m_target.drawCall != (Object)null) ? m_target.drawCall.renderQueue : (m_target.panel.startingRenderQueue + m_target.depth));
		num += ((m_order == RenderOrder.FRONT) ? m_layerNum : (-m_layerNum));
		if (_lastQueue == num)
		{
			return;
		}
		_lastQueue = num;
		if ((m_type & RenderType.PARTICLES) != 0)
		{
			for (int i = 0; i < ps.Count; i++)
			{
				if (!((Object)(object)ps[i] == (Object)null))
				{
					Renderer component = ((Component)ps[i]).GetComponent<Renderer>();
					if (!m_IsSharedMaterial)
					{
						component.material.renderQueue = _lastQueue;
					}
					else
					{
						component.sharedMaterial.renderQueue = Math.Max(component.sharedMaterial.renderQueue, _lastQueue);
					}
					if (m_bResetScaleMode)
					{
						MainModule main = ps[i].main;
						((MainModule)(ref main)).scalingMode = (ParticleSystemScalingMode)0;
					}
					if (((Object)component.material.shader).name.Contains("HDCaster"))
					{
						Material material = component.material;
						material.renderQueue += 500;
					}
				}
			}
		}
		if ((m_type & RenderType.MESHES) != 0)
		{
			for (int j = 0; j < meshes.Count; j++)
			{
				if ((Object)(object)meshes[j] == (Object)null)
				{
					continue;
				}
				Renderer component2 = ((Component)meshes[j]).GetComponent<Renderer>();
				if ((Object)(object)component2 == (Object)null)
				{
					continue;
				}
				Material[] materials = component2.materials;
				for (int k = 0; k < materials.Length; k++)
				{
					if ((Object)(object)materials[k] != (Object)null && (Object)(object)materials[k].shader != (Object)null)
					{
						if (materials[k].shader.renderQueue >= 2800)
						{
							materials[k].renderQueue = _lastQueue + 1;
						}
						else
						{
							materials[k].renderQueue = _lastQueue;
						}
						if (((Object)materials[k].shader).name.Contains("HDCaster"))
						{
							Material obj = materials[k];
							obj.renderQueue += 500;
						}
					}
				}
			}
			for (int l = 0; l < skinMeshes.Count; l++)
			{
				if ((Object)(object)skinMeshes[l] == (Object)null)
				{
					continue;
				}
				Material[] materials2 = ((Component)skinMeshes[l]).GetComponent<Renderer>().materials;
				for (int m = 0; m < materials2.Length; m++)
				{
					if ((Object)(object)materials2[m] != (Object)null && (Object)(object)materials2[m].shader != (Object)null)
					{
						if (materials2[m].shader.renderQueue >= 2800)
						{
							materials2[m].renderQueue = _lastQueue + 1;
						}
						else
						{
							materials2[m].renderQueue = _lastQueue;
						}
						if (((Object)materials2[m].shader).name.Contains("HDCaster"))
						{
							Material obj2 = materials2[m];
							obj2.renderQueue += 500;
						}
					}
				}
			}
		}
		if (ResetUIRenderQueue != null)
		{
			ResetUIRenderQueue();
		}
	}

	public void ResetRenderQueue()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if ((m_type & RenderType.PARTICLES) != 0)
		{
			for (int i = 0; i < ps.Count; i++)
			{
				if ((Object)(object)ps[i] == (Object)null)
				{
					continue;
				}
				if (m_bResetScaleMode)
				{
					MainModule main = ps[i].main;
					((MainModule)(ref main)).scalingMode = psMode[i];
				}
				Renderer component = ((Component)ps[i]).GetComponent<Renderer>();
				if (!m_IsSharedMaterial)
				{
					if ((Object)(object)component.material.shader != (Object)null)
					{
						component.material.renderQueue = component.sharedMaterial.shader.renderQueue;
					}
				}
				else if ((Object)(object)component.sharedMaterial.shader != (Object)null)
				{
					component.sharedMaterial.renderQueue = component.sharedMaterial.shader.renderQueue;
				}
			}
		}
		if ((m_type & RenderType.MESHES) == 0)
		{
			return;
		}
		for (int j = 0; j < meshes.Count; j++)
		{
			if ((Object)(object)meshes[j] == (Object)null)
			{
				continue;
			}
			UISfxClip component2 = ((Component)meshes[j]).gameObject.GetComponent<UISfxClip>();
			if ((Object)(object)component2 != (Object)null)
			{
				Object.DestroyImmediate((Object)(object)component2);
			}
			Renderer component3 = ((Component)meshes[j]).GetComponent<Renderer>();
			Material[] materials = component3.materials;
			for (int k = 0; k < materials.Length; k++)
			{
				if ((Object)(object)materials[k] != (Object)null && (Object)(object)materials[k].shader != (Object)null)
				{
					materials[k].renderQueue = component3.sharedMaterials[k].shader.renderQueue;
				}
			}
		}
		for (int l = 0; l < skinMeshes.Count; l++)
		{
			if ((Object)(object)skinMeshes[l] == (Object)null)
			{
				continue;
			}
			Renderer component4 = ((Component)skinMeshes[l]).GetComponent<Renderer>();
			Material[] materials2 = component4.materials;
			for (int m = 0; m < materials2.Length; m++)
			{
				if ((Object)(object)materials2[m] != (Object)null && (Object)(object)materials2[m].shader != (Object)null)
				{
					materials2[m].renderQueue = component4.sharedMaterials[m].shader.renderQueue;
				}
			}
		}
	}
}
