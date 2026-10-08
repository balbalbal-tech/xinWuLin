using System;
using UnityEngine;

public class LocatableController : ObjectController
{
	public enum LoadMeshStep
	{
		Check_Load,
		Begin_Load,
		Load_Finished
	}

	public Locatable m_locatable;

	private Vector3 m_realDir;

	private Quaternion m_realQuat;

	public static readonly Vector3 Scale;

	public static readonly Quaternion AmendQuat;

	public static readonly Quaternion AmendQuat_inverse;

	public static readonly Renderer[] emptyRenderers;

	protected LoadMeshStep m_eLoadMeshStep;

	[HideInInspector]
	public GameObject m_MeshObject;

	[HideInInspector]
	public bool m_bShowSelfMesh;

	[HideInInspector]
	public bool m_isActive;

	[HideInInspector]
	public float OutOfRangDisTime;

	private GameObject m_modelObj;

	private GameObject m_characterController;

	private bool m_isLoadCompleted;

	protected GameObject m_heightTopGO;

	protected GameObject m_centerGO;

	protected Transform[] m_points;

	protected float m_NameHeight;

	[HideInInspector]
	public SpriteRendererBase pSpriteRendererComponent;

	[HideInInspector]
	public SpriteRendererEffect pSpriteRendererEffect;

	[HideInInspector]
	public FramesComponent m_FramesComponent;

	[HideInInspector]
	public GameObject mGoNoRotation;

	protected bool m_visiableByPlayer = true;

	public ObjGUID Guid { get; set; }

	public bool isLoadCompleted => m_isLoadCompleted;

	public Action OnLoadCompleted { get; set; }

	public GameObject CenterGO => m_centerGO;

	public Transform[] Points => m_points;

	public float NameHeight
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (m_NameHeight == 0f)
			{
				if ((Object)(object)m_heightTopGO != (Object)null)
				{
					m_NameHeight = m_heightTopGO.transform.position.y * 0.5f;
				}
				else
				{
					m_NameHeight = 0.325f;
				}
			}
			return m_NameHeight;
		}
	}

	public Vector3 PositionReal
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return base.transform.position;
		}
		set
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			value.y = 0f;
			base.transform.position = value;
		}
	}

	public Quaternion RotationReal
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_realQuat;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			if (m_realQuat != value)
			{
				m_realQuat = value;
				m_realDir = m_realQuat * Vector3.forward;
				if ((Object)(object)m_MeshObject != (Object)null)
				{
					m_MeshObject.transform.rotation = AmendQuat * m_realQuat;
				}
			}
		}
	}

	public Vector3 DirectionReal
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_realDir;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			if (m_realDir != value)
			{
				m_realDir = value;
				m_realDir.y = 0f;
				m_realQuat = Quaternion.LookRotation(m_realDir);
				if ((Object)(object)m_MeshObject != (Object)null)
				{
					m_MeshObject.transform.rotation = AmendQuat * m_realQuat;
				}
			}
		}
	}

	public Locatable locatable()
	{
		return m_locatable;
	}

	public T GetLocatable<T>() where T : Locatable
	{
		return m_locatable as T;
	}

	protected virtual void Awake()
	{
		OutOfRangDisTime = 0f;
	}

	protected virtual void Start()
	{
	}

	public virtual void LoadComplete(Object obj, LoadFinishedProcessor _customParams)
	{
		Renderer[] componentsInChildren = m_MeshObject.GetComponentsInChildren<Renderer>();
		foreach (Renderer obj2 in componentsInChildren)
		{
			obj2.sortingLayerID = SpriteFrameDef.modleLayer;
			obj2.sortingOrder = 0;
		}
		m_eLoadMeshStep = LoadMeshStep.Load_Finished;
		m_modelObj = (GameObject)(object)((obj is GameObject) ? obj : null);
		NGUITools.SetLayer(m_modelObj, base.gameObject.layer);
		GameObject gameObjectInDescendants = UnityUtils.GetGameObjectInDescendants(base.gameObject, "hit");
		if ((Object)(object)gameObjectInDescendants != (Object)null)
		{
			m_points = gameObjectInDescendants.GetComponentsInChildren<Transform>();
		}
		DisplaySelf();
		RenderSFXComponent.EnableShadow(base.gameObject, isEnable: false);
		m_isLoadCompleted = true;
		OnLoadCompleted?.Invoke();
	}

	public virtual void Update()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (m_locatable.m_attachGuid != ObjGUID.ObjGUID_NULL)
		{
			LocatableController controller = AppGame.Instance.GetController<LocatableController>(m_locatable.m_attachGuid);
			if (controller != null)
			{
				PositionReal = controller.PositionReal;
			}
		}
	}

	public virtual void SetLogicActive(bool isActive)
	{
		if (m_isActive != isActive || base.gameObject.activeInHierarchy != isActive)
		{
			m_isActive = isActive;
			base.gameObject.SetActive(isActive);
			ShowSelf(m_isActive);
		}
	}

	public virtual void ConfigComponent()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		PositionReal = m_locatable.m_netPosition;
		DirectionReal = m_locatable.m_netDirection;
		if ((Object)(object)mGoNoRotation == (Object)null)
		{
			mGoNoRotation = new GameObject("NoRotation");
			mGoNoRotation.layer = base.gameObject.layer;
			mGoNoRotation.transform.parent = base.gameObject.transform;
			mGoNoRotation.transform.localScale = Vector3.one;
			mGoNoRotation.transform.localPosition = Vector3.zero;
			mGoNoRotation.transform.localRotation = AmendQuat;
		}
	}

	public virtual void PostInit()
	{
	}

	protected virtual bool CanTouch()
	{
		return true;
	}

	protected virtual void OnDestroy()
	{
		m_bShowSelfMesh = false;
		if (UnitIcon2DManager.Instance != null)
		{
			UnitIcon2DManager.Instance.RemoveUnitIcon(this);
		}
		ShowMiniIcon();
		StopAllCoroutines();
	}

	public void RemoveUnitIcon()
	{
		if (UnitIcon2DManager.Instance != null)
		{
			UnitIcon2DManager.Instance.RemoveUnitIcon(this);
		}
	}

	private void DisplaySelf()
	{
		if ((Object)(object)m_MeshObject != (Object)null && m_MeshObject.activeSelf != m_bShowSelfMesh)
		{
			m_MeshObject.SetActive(m_bShowSelfMesh);
		}
	}

	public void ShowSelf(bool isShowSelf)
	{
		bool bShowSelfMesh = isShowSelf;
		m_bShowSelfMesh = bShowSelfMesh;
		DisplaySelf();
		if (CanTouch())
		{
			ShowMiniIcon();
		}
	}

	public bool IsShow()
	{
		return m_bShowSelfMesh;
	}

	public void ShowMiniIcon()
	{
	}

	public virtual void OnSceneLoadFinished()
	{
		if (m_bShowSelfMesh)
		{
			ShowMiniIcon();
		}
	}

	public virtual void OnClick()
	{
		Hero.Instance.Controller.FaceToTarget(base.gameObject);
		Hero.Instance.Controller.ShowChoosedEffect(this, display: true, force: false);
	}

	public void LoadResPathId(uint resourceId, bool isNpc = false, bool isAddShadow = true)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (resourceId != 0)
		{
			if ((Object)(object)m_MeshObject == (Object)null)
			{
				m_MeshObject = new GameObject("MeshGo");
				m_MeshObject.layer = base.gameObject.layer;
				m_MeshObject.transform.parent = base.transform;
				m_MeshObject.transform.localScale = (isNpc ? Vector3.one : Scale);
				m_MeshObject.transform.rotation = AmendQuat * RotationReal;
				m_MeshObject.transform.localPosition = Vector3.zero;
				GameObject obj = Object.Instantiate<GameObject>(AppGame.Instance.mCreaturecollider);
				obj.transform.SetParent(base.transform);
				obj.transform.localPosition = Vector3.zero;
				obj.transform.localRotation = AmendQuat * RotationReal;
				obj.layer = m_MeshObject.layer;
			}
			if ((Object)(object)m_modelObj != (Object)null)
			{
				AddressableManager.Destroy(m_modelObj);
				m_modelObj = null;
			}
			ResourceModel entry = DBMgr.Instance.tblResourceModel.GetEntry(resourceId);
			AddressableManager.Instance.Instantiate(entry.strFile, m_MeshObject, delegate(GameObject go)
			{
				LoadComplete((Object)(object)go, null);
			});
		}
	}

	public virtual void LoadFormPacket(NetPacket recvPacket)
	{
		m_locatable.ReadFromCreatePacket(recvPacket);
	}

	public void RelocateRealTransform(Vector3 pos, Vector3 dir)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		PositionReal = pos;
		DirectionReal = dir;
	}

	public void FaceRealTransform(Vector3 dir)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DirectionReal = dir;
	}

	public bool IsVisiableByPlayer()
	{
		return m_visiableByPlayer;
	}

	public virtual void VisiableByPlayer(bool isVisiable)
	{
		bool visiableByPlayer = m_visiableByPlayer;
		m_visiableByPlayer = isVisiable;
		if (visiableByPlayer == isVisiable)
		{
			return;
		}
		if (isVisiable)
		{
			m_eLoadMeshStep = LoadMeshStep.Check_Load;
			return;
		}
		AssetBundleRefHolder component = m_MeshObject.GetComponent<AssetBundleRefHolder>();
		if ((Object)(object)component != (Object)null)
		{
			Object.DestroyImmediate((Object)(object)component);
		}
	}

	public virtual void UnLoadAssetBundle()
	{
		MonoBehaviour[] componentsInChildren = base.gameObject.GetComponentsInChildren<MonoBehaviour>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			(componentsInChildren[i] as AssetBundleRefHolder)?.UnLoadAssetBundle();
		}
	}

	public float GetDistance(Vector3 pos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = PositionReal - pos;
		return ((Vector3)(ref val)).magnitude;
	}

	public float GetDistanceSq(Vector3 pos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = PositionReal - pos;
		return ((Vector3)(ref val)).sqrMagnitude;
	}

	public float GetDistance(LocatableController obj)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = PositionReal - obj.PositionReal;
		return ((Vector3)(ref val)).magnitude;
	}

	public float GetDistanceSq(LocatableController obj)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = PositionReal - obj.PositionReal;
		return ((Vector3)(ref val)).sqrMagnitude;
	}

	public bool IsInInteractiveArea(float range = -1f)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (range == -1f)
		{
			range = 1.5f;
		}
		Vector3 val = PositionReal - Hero.Instance.Controller.PositionReal;
		if (((Vector3)(ref val)).sqrMagnitude > range * range)
		{
			return false;
		}
		return true;
	}

	public void ShowBubble(string text, float lifeTime)
	{
		if ((Object)(object)base.gameObject != (Object)null)
		{
			NpcBubblingManager.Instance.PopMsgBox(Guid, m_locatable.Name, text, base.gameObject, lifeTime);
		}
	}

	static LocatableController()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Scale = Vector3.one;
		AmendQuat = Quaternion.Euler(60f, 0f, 0f);
		AmendQuat_inverse = Quaternion.Euler(-60f, 0f, 0f);
		emptyRenderers = (Renderer[])(object)new Renderer[0];
	}
}
