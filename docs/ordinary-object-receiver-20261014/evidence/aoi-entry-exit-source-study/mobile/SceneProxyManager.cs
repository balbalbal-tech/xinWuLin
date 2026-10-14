using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneProxyManager : MonoBehaviour
{
	public Vector4 fogInfo;

	public Color fogColor1;

	public Color fogColor2;

	public Color fogColor3;

	public bool IsLinear;

	public string[] proxySceneName;

	public GameObject bianJieGo;

	public GameObject flyBiaoJieGo;

	private static SceneProxyManager mInstance;

	private SceneLoader[] mSceneLoaders;

	private bool mIsLoginScene;

	private List<SceneLoader> mNeedLoading = new List<SceneLoader>();

	private List<SceneLoader> mNeedRemove = new List<SceneLoader>();

	private SceneLoader m_CurrentProxyScene;

	public static SceneProxyManager Instance => mInstance;

	public bool EnableVertexFog { get; set; }

	private void Awake()
	{
		mInstance = this;
		if ((Object)(object)bianJieGo != (Object)null)
		{
			bianJieGo.gameObject.SetActive(false);
		}
		if ((Object)(object)flyBiaoJieGo != (Object)null)
		{
			flyBiaoJieGo.gameObject.SetActive(false);
		}
	}

	private void Start()
	{
		mSceneLoaders = ((Component)this).GetComponentsInChildren<SceneLoader>();
	}

	public static int SortScene(SceneLoader a, SceneLoader b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Bounds sceneBounds = a.SceneBounds;
		Vector3 positionReal = Hero.Instance.Controller.PositionReal;
		if (positionReal.x <= ((Bounds)(ref sceneBounds)).max.x && positionReal.x >= ((Bounds)(ref sceneBounds)).min.x && positionReal.z <= ((Bounds)(ref sceneBounds)).max.z && positionReal.z >= ((Bounds)(ref sceneBounds)).min.z)
		{
			return 1;
		}
		sceneBounds = b.SceneBounds;
		if (positionReal.x <= ((Bounds)(ref sceneBounds)).max.x && positionReal.x >= ((Bounds)(ref sceneBounds)).min.x && positionReal.z <= ((Bounds)(ref sceneBounds)).max.z && positionReal.z >= ((Bounds)(ref sceneBounds)).min.z)
		{
			return -1;
		}
		return 0;
	}

	private void Update()
	{
		SetGlobalParam();
		if (!(Hero.Instance.Controller == null))
		{
			for (int i = 0; i < mSceneLoaders.Length; i++)
			{
				mSceneLoaders[i].Check();
			}
			if ((Object)(object)m_CurrentProxyScene == (Object)null && mNeedRemove.Count > 0)
			{
				m_CurrentProxyScene = mNeedRemove[0];
				m_CurrentProxyScene.BeginRemoveScene();
				mNeedRemove.Remove(m_CurrentProxyScene);
			}
			else if ((Object)(object)m_CurrentProxyScene == (Object)null && mNeedLoading.Count > 0)
			{
				mNeedLoading.Sort(SortScene);
				m_CurrentProxyScene = mNeedLoading[0];
				m_CurrentProxyScene.BeginLoadScene();
				mNeedLoading.Remove(m_CurrentProxyScene);
			}
		}
	}

	public void FinishedScene(SceneLoader sceneLoader)
	{
		if ((Object)(object)sceneLoader == (Object)(object)m_CurrentProxyScene)
		{
			m_CurrentProxyScene = null;
		}
	}

	public void RequestLoadingScene(SceneLoader sceneLoader)
	{
		if (!mNeedLoading.Contains(sceneLoader))
		{
			mNeedRemove.Remove(sceneLoader);
			mNeedLoading.Add(sceneLoader);
		}
	}

	public void RequestRemoveScene(SceneLoader sceneLoader)
	{
		if (!mNeedRemove.Contains(sceneLoader))
		{
			mNeedLoading.Remove(sceneLoader);
			mNeedRemove.Add(sceneLoader);
		}
	}

	public void SetGlobalParam()
	{
	}

	public bool IsPlayerInSceneProxyLoading()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (mSceneLoaders == null)
		{
			return true;
		}
		for (int i = 0; i < mSceneLoaders.Length; i++)
		{
			Bounds sceneBounds = mSceneLoaders[i].SceneBounds;
			Vector3 positionReal = Hero.Instance.Controller.PositionReal;
			if (positionReal.x <= ((Bounds)(ref sceneBounds)).max.x && positionReal.x >= ((Bounds)(ref sceneBounds)).min.x && positionReal.z <= ((Bounds)(ref sceneBounds)).max.z && positionReal.z >= ((Bounds)(ref sceneBounds)).min.z)
			{
				return mSceneLoaders[i].IsLoading;
			}
		}
		return false;
	}

	public void OnSceneLoadFinished(Scene scene)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		Bounds val = default(Bounds);
		for (int i = 0; i < mSceneLoaders.Length; i++)
		{
			if (mSceneLoaders[i].sceneName == ((Scene)(ref scene)).name)
			{
				val = mSceneLoaders[i].SceneBounds;
				break;
			}
		}
		if (Hero.Instance.Controller != null && Hero.Instance.Controller.PositionReal.x <= ((Bounds)(ref val)).max.x && Hero.Instance.Controller.PositionReal.x >= ((Bounds)(ref val)).min.x && Hero.Instance.Controller.PositionReal.z <= ((Bounds)(ref val)).max.z && Hero.Instance.Controller.PositionReal.z >= ((Bounds)(ref val)).min.z)
		{
			Hero.Instance.Controller.SetPosition(Hero.Instance.Controller.PositionReal + new Vector3(0f, 10f, 0f), isNeedCheckPhysics: true);
		}
		Dictionary<ObjGUID, LocatableController>.Enumerator enumerator = AppGame.Instance.m_Dir.GetEnumerator();
		while (enumerator.MoveNext())
		{
			MoveableController moveableController = enumerator.Current.Value as MoveableController;
			if (moveableController == null)
			{
				break;
			}
			if (enumerator.Current.Value.PositionReal.x <= ((Bounds)(ref val)).max.x && enumerator.Current.Value.PositionReal.x >= ((Bounds)(ref val)).min.x && enumerator.Current.Value.PositionReal.z <= ((Bounds)(ref val)).max.z && enumerator.Current.Value.PositionReal.z >= ((Bounds)(ref val)).min.z)
			{
				moveableController.SetPosition(moveableController.PositionReal + new Vector3(0f, 10f, 0f), isNeedCheckPhysics: true);
			}
		}
	}

	public void EnableBianJie(bool isEnable)
	{
		if ((Object)(object)bianJieGo != (Object)null)
		{
			bianJieGo.gameObject.SetActive(isEnable);
		}
	}

	public void EnableFlyBianJie(bool isEnable)
	{
		if ((Object)(object)flyBiaoJieGo != (Object)null)
		{
			flyBiaoJieGo.gameObject.SetActive(isEnable);
		}
	}

	public static int GetWallLayerMask()
	{
		return 1 << LayerMask.NameToLayer("WallLayer");
	}

	public static int GetGroundLayerMask()
	{
		return (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("RefractLayer"));
	}
}
