using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using CodeHotfix;
using CodeShare;
using GameFramework;
using UnityEngine;

public class AppGame : MonoUniversalAdapter
{
	public enum UPDATEPLACE
	{
		UP_START,
		UP_INGAME,
		UP_ROLE_SELECT
	}

	public enum CLIENTRESTYPE
	{
		NONE,
		LV20,
		ALL
	}

	public delegate void AdaptIphoneXDelegate();

	[Serializable]
	public struct IphoneXAdaptInfo
	{
		public enum AdaptType
		{
			Left,
			Right
		}

		[SerializeField]
		public GameObject go;

		[SerializeField]
		public AdaptType type;

		[SerializeField]
		public Vector3 offset;

		[NonSerialized]
		public Vector3 oriPos;

		[NonSerialized]
		public Vector3 adaptPos;
	}

	[HideInInspector]
	public string identifer = "";

	[HideInInspector]
	public string appid = "";

	[HideInInspector]
	public string appkey = "";

	public uint channelType;

	public uint alChannelType;

	[HideInInspector]
	public CLIENTRESTYPE ResType = CLIENTRESTYPE.LV20;

	[HideInInspector]
	public bool _ShowCutSceneAtBegin;

	[HideInInspector]
	public Dictionary<ObjGUID, LocatableController> m_Dir = new Dictionary<ObjGUID, LocatableController>();

	public Dictionary<ObjGUID, LocatableController> m_NpcDir = new Dictionary<ObjGUID, LocatableController>();

	public Dictionary<ObjGUID, LocatableController> m_CreatureDir = new Dictionary<ObjGUID, LocatableController>();

	public Dictionary<ObjGUID, LocatableController> m_PlayersDir = new Dictionary<ObjGUID, LocatableController>();

	public Dictionary<ObjGUID, AuraObjectController> m_TrapsDir = new Dictionary<ObjGUID, AuraObjectController>();

	public Dictionary<ObjGUID, StaticObjectController> m_StaticDir = new Dictionary<ObjGUID, StaticObjectController>();

	public bool m_isEmulator;

	public int oneScreenPlayerNum = 100;

	private bool isHideTeamMembers;

	private bool isHideAllPet;

	public static float MAX_UPDATE_DT = 0.05f;

	[HideInInspector]
	public int m_nPopForceDownLevel = 20;

	[HideInInspector]
	public bool m_bPlayCG;

	public bool m_bCanCGSkip = true;

	[HideInInspector]
	public bool isShowFps;

	[HideInInspector]
	public bool NeedNewDLL;

	[HideInInspector]
	public string AppFileName = "";

	[HideInInspector]
	public string LittleDllName = "";

	[HideInInspector]
	public int AppFileSize;

	[HideInInspector]
	public int littleVersion;

	[HideInInspector]
	public string m_availMem = "";

	[HideInInspector]
	public int m_nAvailMem;

	[HideInInspector]
	public int m_nBatteryTemp;

	[HideInInspector]
	public int m_nBatteryPercent = 100;

	[HideInInspector]
	public int m_nLastBatteryPercent = 100;

	private bool m_bHasHintBatteryLow;

	[HideInInspector]
	public float m_nLastChatFormDelayTime;

	[HideInInspector]
	public string m_islow = "";

	[HideInInspector]
	public string m_allMem = "";

	[HideInInspector]
	public int m_nTotalMem;

	[HideInInspector]
	public UPDATEPLACE m_UpdatePlace;

	[HideInInspector]
	public CLIENTRESTYPE m_DownType = CLIENTRESTYPE.LV20;

	[HideInInspector]
	public CLIENTRESTYPE m_ClientResType;

	[HideInInspector]
	public int buildserverversion = 2002;

	[HideInInspector]
	public int buildclientversion = -1;

	public long byteCount;

	public float rPs;

	public float wPs;

	public float rPackCount;

	public int deltaTimePs;

	[HideInInspector]
	public bool bNeedRedrawModel;

	[HideInInspector]
	public int m_MapRTT;

	[HideInInspector]
	public float m_GameRTT;

	[HideInInspector]
	public float m_MapFreezeTime;

	public Cubemap m_GlobalCube;

	public Texture m_GlobalRainTex;

	[NonSerialized]
	[HideInInspector]
	public UnityPlugin m_UnityPlugin;

	[HideInInspector]
	public GameObject _UnitRoot;

	[HideInInspector]
	public GameObject _CacheRoot;

	[HideInInspector]
	public bool IsApplicationQuit;

	[HideInInspector]
	public bool IsDebugOpen;

	[HideInInspector]
	public bool mIsIphoneX;

	public AdaptIphoneXDelegate mAdaptIphoneXFunc;

	[HideInInspector]
	public bool m_IsUpLoadfinished;

	[HideInInspector]
	public int nUpdateResRandomVal = -1;

	private static AppGame mInstance = null;

	private bool m_isAutoControl;

	private float m_TeleportToWorldTimer;

	public float m_startPlayTime;

	private float m_lastTimeOutHintTime;

	[HideInInspector]
	public bool m_isChangeRole;

	private Object lock_;

	private FileStream writer_;

	[HideInInspector]
	public GameObject mCreaturecollider;

	private static float updateIphoneXInterval = 0f;

	private float m_TimeScaleTimer;

	private bool m_bTimerScale;

	private float FPS_REFRESH_TIME = 1f;

	private float FPS_fLastFps;

	private int FPS_nFrameCount;

	private float FPS_fDeltaTime;

	private float fUpdateDisplayQualityTime = -1f;

	private bool bBlockUpdateDisplayQuality;

	private bool m_bShouldEnterLoginScene;

	private float mCheckTime;

	private const float m_fDisPlayPlayerLimitRange = 900f;

	private List<ObjGUID> m_DisplayPlayerGuids = new List<ObjGUID>();

	private Dictionary<ObjGUID, float> m_DisplayDistance = new Dictionary<ObjGUID, float>();

	private List<LocatableController> _PlayerToCompares = new List<LocatableController>();

	private HashSet<PlayerController> m_DisplayNamePlayer = new HashSet<PlayerController>();

	private Queue<LocatableController> mAutoPlayer = new Queue<LocatableController>();

	private LoginCameraContoller m_loginCamController;

	public static int standard_width = 1920;

	public static int standard_height = 1080;

	public List<UIItemData> _localChatCacheErrLogMsg = new List<UIItemData>();

	public static AppGame Instance => mInstance;

	public bool IsAutoControl
	{
		get
		{
			return m_isAutoControl;
		}
		set
		{
			m_isAutoControl = value;
		}
	}

	public float TeleportToWorldTimer
	{
		get
		{
			return m_TeleportToWorldTimer;
		}
		set
		{
			m_TeleportToWorldTimer = value;
		}
	}

	public float m_timeOutHintPassed => Time.realtimeSinceStartup - m_lastTimeOutHintTime;

	public bool TimeScaling => m_bTimerScale;

	public int WalkableLayersMask => (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("RoadLayer"));

	public int CollisionLayer => LayerMask.NameToLayer("CollisionLayer");

	private void Awake()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		oneScreenPlayerNum = 100;
		isHideTeamMembers = false;
		isHideAllPet = false;
		Application.backgroundLoadingPriority = (ThreadPriority)2;
		littleVersion = 83;
		Debug.Log((object)("start littleVersion :" + littleVersion));
		Font.textureRebuilt += UILabel.OnFontTextureChanged;
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 45;
		Debug.Log((object)("graphicsDeviceID:" + SystemInfo.graphicsDeviceID));
		Debug.Log((object)("graphicsDeviceName:" + SystemInfo.graphicsDeviceName));
		Debug.Log((object)("graphicsDeviceType:" + SystemInfo.graphicsDeviceType));
		Debug.Log((object)("graphicsDeviceVendor:" + SystemInfo.graphicsDeviceVendor));
		Debug.Log((object)("graphicsDeviceVersion:" + SystemInfo.graphicsDeviceVersion));
		Debug.Log((object)("graphicsDeviceVendorID:" + SystemInfo.graphicsDeviceVendorID));
		Debug.Log((object)("graphicsMemorySize:" + SystemInfo.graphicsMemorySize));
		Debug.Log((object)("graphicsTextureMaxSize:" + SystemInfo.graphicsMemorySize));
		Debug.Log((object)("graphicsShaderLevel:" + SystemInfo.graphicsShaderLevel));
		Debug.Log((object)("MemorySize:" + SystemInfo.systemMemorySize));
		Debug.Log((object)("processorCount:" + SystemInfo.processorCount));
		Debug.Log((object)("processorFrequency:" + SystemInfo.processorFrequency));
		Debug.Log((object)("processorType:" + SystemInfo.processorType));
		Debug.Log((object)("SupportsTextureFormat(TextureFormat.ETC2_RGBA8):" + SystemInfo.SupportsTextureFormat((TextureFormat)47)));
		Debug.Log((object)("Screen.resolutions:" + Screen.width + "," + Screen.height));
		if (Instance != null)
		{
			Object.Destroy((Object)(object)base.gameObject);
			return;
		}
		Application.logMessageReceivedThreaded += new LogCallback(CaptureLogThread);
		mInstance = this;
		Object.DontDestroyOnLoad((Object)(object)((Component)base.transform).gameObject);
		_UnitRoot = NGUITools.AddChild(base.gameObject);
		((Object)_UnitRoot).name = "GameRoot";
		_CacheRoot = NGUITools.AddChild(base.gameObject);
		((Object)_CacheRoot).name = "CacheRoot";
		m_nLastBatteryPercent = 100;
		using (zstring.Block())
		{
		}
	}

	public void StartAudio()
	{
		if (!Object.op_Implicit((Object)(object)SingletonMonoBehaviour<AudioController>.DoesInstanceExist()))
		{
			AudioController.m_IsInGameMode = true;
			FormManager.Instance.GetPrefabByName("MuAudioController");
		}
	}

	private void Start()
	{
		Debug.developerConsoleVisible = false;
		Debug.Log((object)("Start AppGame: " + Thread.CurrentThread.Name + "[" + Thread.CurrentThread.ManagedThreadId + "]"));
		m_DownType = CLIENTRESTYPE.LV20;
		_ = Instance;
		m_UnityPlugin = UnityPlugin.CreatePlugin();
		if (!PlayerPrefs.HasKey("FirstLogin"))
		{
			m_UnityPlugin.LogEvent("FirstLogin");
			PlayerPrefs.SetInt("FirstLogin", 10);
		}
		GameSettingMgr.Instance.Load();
		XGameSession gameServerSession = new XGameSession(Hero.Instance);
		Hero.Instance.GameServerSession = gameServerSession;
		FormManager.Instance.Init();
		ResInit();
		string deviceModel = SystemInfo.deviceModel;
		if (deviceModel.Equals("iPhone10,3") || deviceModel.Equals("iPhone10,6") || deviceModel.Equals("iPhone11,2") || deviceModel.Equals("iPhone11,4") || deviceModel.Equals("iPhone11,6") || deviceModel.Equals("iPhone11,8"))
		{
			mIsIphoneX = true;
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.OnMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.OnMPEvent, new MPEventManager.OnEventHandler(GameSession.OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.OnMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.OnMPEvent, new MPEventManager.OnEventHandler(ReconnectManager.OnMPEventHandler));
		GameSessionHandler.Instance.InitPacketHandlerTable();
		Object obj = Resources.Load("BuiltIn/Game/creaturecollider");
		mCreaturecollider = (GameObject)(object)((obj is GameObject) ? obj : null);
	}

	public void ResInit()
	{
		Instance.EnterLoginScene();
	}

	public void OnLogout()
	{
		Debug.Log((object)"AppGame OnLogout");
		UnityHelper.LogInPackage("AppGame_OnLogout");
		GameSession.Instance.ShutdownSession();
		GameSetting.Instance.Save(now: true);
		ReconnectManager.Instance.EndUIReconnecting(isSucc: false);
	}

	public void OnDestroy()
	{
		OnLogout();
		mAutoPlayer.Clear();
		_localChatCacheErrLogMsg.Clear();
		Downloader.Instance.Cancel();
		StopAllCoroutines();
	}

	public void LoginOut()
	{
		AddressableManager.Instance.Clear();
		if (GameState.Instance != null)
		{
			GameState.Instance.ClearMapInstance();
		}
		OnLogout();
		Hero.Instance.Clear();
		m_isChangeRole = false;
		EnterLoginScene();
	}

	private void Update()
	{
		float deltaTime = AppTime.Instance.deltaTime;
		UpdateFps();
		UpdateTimeScale();
		MainThreadTaskInbox.Instance.Update();
		GameSession.Instance.Update();
		Hero.Instance.Update(deltaTime);
		GameSettingMgr.Instance.Update();
		MPEventManager.Instance.Update();
		UpdateKeyboardInput();
		UpdateGlobalTimers();
		UpdateEnterLoginScene();
		if (mIsIphoneX)
		{
			updateIphoneXInterval += Instance.RealDeltaTime();
			if (updateIphoneXInterval > 1f)
			{
				updateIphoneXInterval = 0f;
				UpdateAdaptIphoneX();
			}
		}
		if (DirtyNode.m_onReset != null)
		{
			DirtyNode.m_onReset();
			DirtyNode.m_onReset = null;
		}
		CheckModleVisiable();
	}

	public void EndOfFrame(Action act)
	{
		StartCoroutine(WaitForEndOfFrame(act));
	}

	private IEnumerator WaitForEndOfFrame(Action act)
	{
		yield return (object)new WaitForEndOfFrame();
		act?.Invoke();
		act = null;
	}

	private void UpdateTimeScale()
	{
		if (m_bTimerScale && m_TimeScaleTimer <= Time.realtimeSinceStartup)
		{
			Time.timeScale = 1f;
			m_bTimerScale = false;
		}
	}

	public void StartTimeSlow(float time, float scale)
	{
		m_TimeScaleTimer = time + Time.realtimeSinceStartup;
		Time.timeScale = scale;
		m_bTimerScale = true;
	}

	public float RealDeltaTime(bool ignoreTimeScale = false)
	{
		if (!ignoreTimeScale)
		{
			if (!m_bTimerScale)
			{
				return AppTime.Instance.deltaTime;
			}
			return Time.deltaTime;
		}
		return AppTime.Instance.deltaTime;
	}

	private void UpdateFps()
	{
		FPS_nFrameCount++;
		FPS_fDeltaTime += Time.timeScale * Instance.RealDeltaTime();
		if (FPS_fDeltaTime > FPS_REFRESH_TIME)
		{
			FPS_fLastFps = (float)FPS_nFrameCount / FPS_fDeltaTime;
			OnFpsChange(FPS_fDeltaTime);
			FPS_nFrameCount = 0;
			FPS_fDeltaTime = 0f;
		}
	}

	public int GetFPS()
	{
		return (int)FPS_fLastFps;
	}

	private void OnFpsChange(float deltaTime)
	{
	}

	private void UpdateDisplayQuality(float deltaTime)
	{
		if (GameState.Instance.MapInfo == null || bBlockUpdateDisplayQuality || Hero.Instance.m_TutorialPrototype != null)
		{
			return;
		}
		if (GameSetting.Instance.m_pictureQuality_save == 0 || GameSetting.Instance.m_pictureQuality_save == 2 || GameSetting.Instance.CheckNeedPrompt(1u))
		{
			fUpdateDisplayQualityTime = -1f;
			return;
		}
		int num = 20;
		if (fUpdateDisplayQualityTime < 0f && FPS_fLastFps < (float)num)
		{
			fUpdateDisplayQualityTime = 0f;
		}
		else if (fUpdateDisplayQualityTime < 0f)
		{
			return;
		}
		fUpdateDisplayQualityTime += ((FPS_fLastFps < (float)num) ? deltaTime : (0f - deltaTime));
		if (fUpdateDisplayQualityTime < 10f)
		{
			return;
		}
		if (GameSetting.Instance.m_pictureQuality_save > 2)
		{
			MessageManager.Instance.PopSngxMsgBox(TextMgr.GetText4UI(Text4UI.GameSettings_adjuestQuality), TextMgr.GetText4UI(Text4UI.Common_Confirm), LowerDisplay, TextMgr.GetText4UI(Text4UI.GameSettings_SetFreely), delegate
			{
				bBlockUpdateDisplayQuality = false;
			}, null, MessageBox.DontPromptType.DONT_PROMPT_UPDATE_DISPLAY_QUALITY, new CDButtonData(10f, LowerDisplay), leftCownDown: false);
			bBlockUpdateDisplayQuality = true;
		}
		fUpdateDisplayQualityTime = -1f;
	}

	private void LowerDisplay(MessageBox message)
	{
		int num = GameSetting.Instance.m_pictureQuality_save - 1;
		GameSetting.Instance.SetQuality((byte)num);
		GameSetting.Instance.Save();
		bBlockUpdateDisplayQuality = false;
	}

	private void UpdateGlobalTimers()
	{
		if (TeleportToWorldTimer > 0f)
		{
			TeleportToWorldTimer -= Instance.RealDeltaTime();
			if (TeleportToWorldTimer <= 0f)
			{
				TeleportToWorldTimer = 0f;
			}
		}
	}

	public void UpdateUSEitem()
	{
		Item item4ItemTypeID = Hero.Instance.GetItemStorage().GetItem4ItemTypeID(1000152u);
		if (item4ItemTypeID != null)
		{
			ItemStorage.UseItem(item4ItemTypeID.GetItemSlot());
		}
	}

	public void UpdateKeyboardInput()
	{
		if (Input.GetKeyDown((KeyCode)27))
		{
			if (CodeHotfix.Instance.IsEditorPlatform)
			{
				Instance.LoginOut();
			}
			if (CodeHotfix.Instance.IsWindowsPlatform)
			{
				Instance.LoginOut();
			}
			else if (CodeHotfix.Instance.IsAndroidPlatform)
			{
				Instance.LoginOut();
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)284))
			{
				return;
			}
			if (Input.GetKeyDown((KeyCode)285))
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.SHOW_ONEKEYUP_BTN);
			}
			else if (!Input.GetKeyDown((KeyCode)256) && !Input.GetKeyDown((KeyCode)257) && !Input.GetKeyDown((KeyCode)258) && !Input.GetKeyDown((KeyCode)259) && !Input.GetKeyDown((KeyCode)260) && !Input.GetKeyDown((KeyCode)261))
			{
				if (Input.GetKeyDown((KeyCode)262))
				{
					MPEventManager.Instance.AddNewEvent(MPETypes.SHOW_ONEKEYUP_BTN);
				}
				else if (Input.GetKeyDown((KeyCode)283))
				{
					UIMainLayer.Instance.PushForm("MailForm");
				}
				else if (Input.GetKeyDown((KeyCode)277))
				{
					CenterServer.SendGMCommand("UnlockFunction", "6");
				}
				else if (Input.GetKeyDown((KeyCode)127))
				{
					CenterServer.SendGMCommand("KillAll");
				}
				else if (Input.GetKeyDown((KeyCode)19))
				{
					CenterServer.SendGMCommand("CantDead");
				}
				else if (Input.GetKeyDown((KeyCode)302))
				{
					CenterServer.SendGMCommand("HurtEnemy", "-1");
				}
			}
		}
	}

	private void UpdateEnterLoginScene()
	{
		if (m_bShouldEnterLoginScene)
		{
			bool flag = false;
			LoadingForm loadingForm = FormManager.Instance.GetLoadingForm();
			if (!FormManager.Instance.IsLoadingFormActive())
			{
				flag = true;
			}
			else if (loadingForm.IsLoadingFinished())
			{
				flag = true;
			}
			if (flag)
			{
				EnterLoginSceneInternal();
				m_bShouldEnterLoginScene = false;
			}
		}
	}

	public void ChangeCharacter()
	{
		Hero.Instance.Clear();
		Instance.m_isChangeRole = true;
		Instance.EnterLoginScene();
	}

	public void EnterLoginScene()
	{
		m_bShouldEnterLoginScene = true;
		if (Hero.Instance.Controller != null)
		{
			Object.DestroyImmediate((Object)(object)Hero.Instance.Controller.gameObject);
			if (Camera2DController.Instance != null)
			{
				Object.DestroyImmediate((Object)(object)Camera2DController.Instance.behaviour);
			}
		}
	}

	private void EnterLoginSceneInternal()
	{
		Hero.Instance.onAttrDataChanged = null;
		Hero.Instance.Clear();
		if (!m_isChangeRole)
		{
			UnityHelper.LogInPackage("AppGame_EnterLoginSceneInternal");
			GameSession.Instance.ShutdownSession();
		}
		if (ServerDataCache.Instance != null)
		{
			ServerDataCache.Instance._chatCache._localChatCache.Clear();
			ServerDataCache.Instance._chatCache._localChatCacheGang.Clear();
			ServerDataCache.Instance._chatCache._localChatCacheServer.Clear();
			ServerDataCache.Instance._chatCache._localChatCacheServerMsg.Clear();
			ServerDataCache.Instance._chatCache._localChatCacheTeam.Clear();
			ServerDataCache.Instance._chatCache._localChatCacheWhipser.Clear();
			ServerDataCache.Instance._chatCache._localChatCacheWorld.Clear();
			ServerDataCache.Instance._chatCache._localChatCacheTeamMap.Clear();
			ServerDataCache.Instance._chatCache._localChatCacheSchoolMsg.Clear();
			ServerDataCache.Instance._chatContact.Clear();
			ServerDataCache.Instance._applyedTeamDic.Clear();
			ServerDataCache.Instance._charUIModelWaitDataList.Clear();
			ServerDataCache.Instance.ClearNewGangMember();
		}
		BeforeLoadScene();
		AppState.Instance.SetSceneModelFile(string.Empty);
		Debug.Log((object)"enter the LoginScene");
		LoadingForm loadingForm = FormManager.Instance.GetLoadingForm();
		FormManager.Instance.ShowLoadingForm();
		loadingForm.BeginLoad();
		BubblingBoxManager.Instance.Close();
		PromptBoxMgr.Instance.Close();
	}

	public GameObject Find(GameObject root, string name, string filt)
	{
		GameObject result = null;
		GameObject val = null;
		for (int i = 0; i < root.transform.childCount; i++)
		{
			val = ((Component)root.transform.GetChild(i)).gameObject;
			if (((Object)val).name == name || ((Object)val).name == name + "(Clone)")
			{
				result = val;
				break;
			}
			if (!((Object)val).name.Contains(filt))
			{
				val = Find(val, name, filt);
				if ((Object)(object)val != (Object)null)
				{
					result = val;
					break;
				}
			}
		}
		return result;
	}

	public GameObject FindActive(GameObject root, string name)
	{
		GameObject result = null;
		GameObject val = null;
		for (int i = 0; i < root.transform.childCount; i++)
		{
			val = ((Component)root.transform.GetChild(i)).gameObject;
			if (val.activeSelf)
			{
				if (((Object)val).name == name || ((Object)val).name == name + "(Clone)")
				{
					result = val;
					break;
				}
				val = FindActive(val, name);
				if ((Object)(object)val != (Object)null)
				{
					result = val;
					break;
				}
			}
		}
		return result;
	}

	public void FindAtlas(GameObject root, string name, ref List<GameObject> objs)
	{
		GameObject val = null;
		for (int i = 0; i < root.transform.childCount; i++)
		{
			val = ((Component)root.transform.GetChild(i)).gameObject;
			UITexture component = val.GetComponent<UITexture>();
			UISprite component2 = val.GetComponent<UISprite>();
			if (((Object)(object)component != (Object)null && ((Object)component).name == name) || ((Object)(object)component2 != (Object)null && (Object)(object)component2.atlas != (Object)null && ((Object)component2.atlas).name == name))
			{
				objs.Add(val);
			}
			FindAtlas(val, name, ref objs);
		}
	}

	private void CheckModleVisiable()
	{
		if ((double)(mCheckTime += Time.deltaTime) < 0.1)
		{
			return;
		}
		mCheckTime = 0f;
		if (GameSettingMgr.Instance.mSettingData == null)
		{
			return;
		}
		int num = 200;
		int num2 = 20;
		if (GameSettingMgr.Instance.mSettingData.tpTgt)
		{
			num2 = GameSettingMgr.Instance.mSettingData.tpInput;
		}
		m_DisplayNamePlayer.Clear();
		m_DisplayNamePlayer.Add(Hero.Instance.Controller);
		bool pbTgt = GameSettingMgr.Instance.mSettingData.pbTgt1;
		bool pbTgt2 = GameSettingMgr.Instance.mSettingData.pbTgt3;
		bool pbTgt3 = GameSettingMgr.Instance.mSettingData.pbTgt5;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			if (ObjectDef.IS_KIND_OF(item.Key.TID, 11u))
			{
				bool isShowSelf = !pbTgt;
				if (!pbTgt)
				{
					isShowSelf = num2-- > 0;
				}
				item.Value.ShowSelf(isShowSelf);
				if (num-- > 0)
				{
					m_DisplayNamePlayer.Add(item.Value as PlayerController);
				}
			}
			else if (ObjectDef.IS_TYPE(item.Key.TID, 10u))
			{
				if (!(item.Value.m_locatable as Creature).IsNeutral())
				{
					item.Value.ShowSelf(!pbTgt3);
				}
			}
			else if (ObjectDef.IS_TYPE(item.Key.TID, 9u) && (item.Value.m_locatable as Summon).masterGuid != Hero.Instance.Guid)
			{
				item.Value.ShowSelf(!pbTgt2);
			}
		}
		if (UnitIcon2DManager.Instance != null)
		{
			UnitIcon2DManager.Instance.ShowPlayerDir(m_DisplayNamePlayer);
		}
	}

	public void AddGameObject(ObjGUID objGuid, LocatableController locatableController)
	{
		if (Hero.Instance.Guid == objGuid)
		{
			return;
		}
		if (ObjectDef.IS_KIND_OF(objGuid.TID, 11u))
		{
			if (!m_PlayersDir.ContainsKey(objGuid))
			{
				m_PlayersDir.Add(objGuid, locatableController);
				CheckPlayerVisiable();
			}
		}
		else if (ObjectDef.IS_TYPE(objGuid.TID, 10u))
		{
			if (!m_CreatureDir.ContainsKey(objGuid))
			{
				m_CreatureDir.Add(objGuid, locatableController);
				Creature creature = locatableController.m_locatable as Creature;
				if (creature != null && creature.IsNeutral())
				{
					m_NpcDir.Add(objGuid, locatableController);
				}
				else if ((creature.IsNormalMonster() || creature.IsBOSS() || creature.IsElite() || creature.IsNormalElite()) && !creature.IsDead())
				{
					AudioController.Play("sound_i021");
				}
			}
		}
		else if (ObjectDef.IS_TYPE(objGuid.TID, 2u))
		{
			AudioController.Play("sound_i006");
		}
		else if (ObjectDef.IS_TYPE(objGuid.TID, 4u) && (locatableController.m_locatable as AuraObject).IsTrap() && !m_TrapsDir.ContainsKey(objGuid))
		{
			m_TrapsDir.Add(objGuid, locatableController as AuraObjectController);
		}
		if (!m_Dir.ContainsKey(objGuid))
		{
			m_Dir.Add(objGuid, locatableController);
			MPEventArgs e = new MPEventArgs();
			e.Type = MPETypes.ADD_OBJECT;
			e.Params.Add(objGuid);
			MPEventManager.Instance.AddNewEvent(e);
		}
	}

	public void RemoveGameObject(LocatableController locatableController)
	{
		ObjGUID guid = locatableController.Guid;
		if (ObjectDef.IS_KIND_OF(guid.TID, 11u))
		{
			m_PlayersDir.Remove(guid);
			CheckPlayerVisiable();
		}
		else if (ObjectDef.IS_TYPE(guid.TID, 10u))
		{
			m_CreatureDir.Remove(guid);
			m_NpcDir.Remove(guid);
			Hero.Instance.Controller.ChackChoosedTarget(guid);
		}
		else if (ObjectDef.IS_TYPE(guid.TID, 9u))
		{
			MainWindow.Instance.HideSummonHud(locatableController);
		}
		else if (ObjectDef.IS_TYPE(guid.TID, 4u))
		{
			m_TrapsDir.Remove(guid);
		}
		else if (ObjectDef.IS_TYPE(guid.TID, 2u))
		{
			m_StaticDir.Remove(guid);
		}
		if (m_Dir.Remove(guid))
		{
			MPEventArgs e = new MPEventArgs();
			e.Type = MPETypes.REMOVE_OBJECT;
			e.Params.Add(guid);
			MPEventManager.Instance.AddNewEvent(e);
			if (Hero.Instance != null && Hero.Instance.Controller != null)
			{
				Hero.Instance.Controller.ShowChoosedEffect(locatableController, display: false, force: false);
			}
		}
	}

	public void DeleteGameObject(ObjGUID objGuid)
	{
		LocatableController locatableController = GetLocatableController(objGuid);
		if (locatableController != null)
		{
			RemoveGameObject(locatableController);
			if (Object.op_Implicit((Object)(object)locatableController.gameObject))
			{
				locatableController.UnLoadAssetBundle();
				Object.DestroyImmediate((Object)(object)locatableController.gameObject);
			}
		}
	}

	public void CheckPlayerVisiable()
	{
	}

	public void DeleteAllGameObject()
	{
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			if ((Object)(object)item.Value.gameObject != (Object)null)
			{
				Object.Destroy((Object)(object)item.Value.gameObject);
			}
		}
		m_Dir.Clear();
		m_NpcDir.Clear();
		m_CreatureDir.Clear();
		m_PlayersDir.Clear();
		m_TrapsDir.Clear();
		m_StaticDir.Clear();
	}

	public void SpawnGameObject(ObjGUID objGUID, NetPacket recvPacket)
	{
		LocatableController locatableController = GetLocatableController(objGUID);
		if (locatableController != null)
		{
			if (objGUID == Hero.Instance.Guid)
			{
				HeroController obj = locatableController as HeroController;
				obj.LoadFormPacket(recvPacket);
				obj.ConfigComponent();
			}
			else
			{
				locatableController.m_locatable.ReadFromCreatePacket(recvPacket);
			}
			return;
		}
		switch ((ObjectDef.OBJECT_TYPE)objGUID.TID)
		{
		case ObjectDef.OBJECT_TYPE.TYPE_STATICOBJECT:
			locatableController = Real_CreateGameObject<StaticObjectController>(objGUID, recvPacket);
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_EFFECTOBJECT:
			locatableController = Real_CreateGameObject<EffectObjectController>(objGUID, recvPacket);
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_AURAOBJECT:
			locatableController = Real_CreateGameObject<AuraObjectController>(objGUID, recvPacket);
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_PET:
			locatableController = Real_CreateGameObject<PetController>(objGUID, recvPacket);
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_SUMMON:
			locatableController = Real_CreateGameObject<SummonController>(objGUID, recvPacket);
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_SWORD:
			locatableController = Real_CreateGameObject<SwordController>(objGUID, recvPacket);
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_MARTEN:
			locatableController = Real_CreateGameObject<MartenController>(objGUID, recvPacket);
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_CREATURE:
			locatableController = Real_CreateGameObject<CreatureController>(objGUID, recvPacket);
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_PLAYER:
			locatableController = ((!(objGUID == Hero.Instance.Guid)) ? Real_CreateGameObject<PlayerController>(objGUID, recvPacket) : Real_CreateGameObject<HeroController>(objGUID, recvPacket));
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_AUTOPLAYER:
			locatableController = Real_CreateGameObject<AutoPlayerController>(objGUID, recvPacket);
			break;
		}
		if (locatableController != null)
		{
			AddGameObject(objGUID, locatableController);
			locatableController.ConfigComponent();
			locatableController.PostInit();
		}
	}

	public LocatableController GetNearestAuraController()
	{
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			Locatable locatable = value.locatable();
			if (locatable.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_AURAOBJECT) && ((locatable as AuraObject).IsGear() || (locatable as AuraObject).IsFlag()))
			{
				return value;
			}
		}
		return null;
	}

	public UnitController GetNearestFriendUnitController(Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		UnitController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			Locatable locatable = value.locatable();
			if (locatable.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT) && Hero.Instance.IsFriend(locatable) && (filter == null || filter(value)))
			{
				Vector3 val = Hero.Instance.Controller.PositionReal - value.PositionReal;
				float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
				if (sqrMagnitude < num && sqrMagnitude <= dist)
				{
					num = sqrMagnitude;
					result = value as UnitController;
				}
			}
		}
		return result;
	}

	public UnitController GetNearestTeamMemberUnitController(Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		UnitController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			Locatable locatable = value.locatable();
			if (locatable.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT) && Hero.Instance.IsTeamMember(locatable) && (filter == null || filter(value)))
			{
				Vector3 val = Hero.Instance.Controller.PositionReal - value.PositionReal;
				float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
				if (sqrMagnitude < num && sqrMagnitude <= dist)
				{
					num = sqrMagnitude;
					result = value as UnitController;
				}
			}
		}
		return result;
	}

	public bool GetNearestHostileHaveUnitController(Func<LocatableController, bool> filter = null)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			Locatable locatable = value.locatable();
			if (locatable.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT) && Hero.Instance.IsHostile(locatable) && (filter == null || filter(value)))
			{
				Vector3 val = Hero.Instance.Controller.PositionReal - value.PositionReal;
				_ = ((Vector3)(ref val)).sqrMagnitude;
				value.GetLocatable<Creature>()?.GetProto();
			}
		}
		return result;
	}

	public UnitController GetNearestHostileUnitControllerByPlayer(Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		UnitController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			if (value.locatable().IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT) && Hero.Instance.IsHostile(value.m_locatable as Player) && (filter == null || filter(value)))
			{
				Vector3 val = Hero.Instance.Controller.PositionReal - value.PositionReal;
				_ = ((Vector3)(ref val)).sqrMagnitude;
				Player locatable = value.GetLocatable<Player>();
				if (locatable != null && (Hero.Instance.GetPKMode() == ObjectDef.PK_MODE.PK_MODE_PEACE || !AutoState.Instance.IsFollowState() || !IsAutoControl) && (!IsAutoControl || !(Vector3.Distance(value.PositionReal, AutoState.Instance.GetAutopos()) > AutoState.Instance.autoCurDistance)))
				{
					result = value as UnitController;
					locatable.GetS32Value(7u);
				}
			}
		}
		return result;
	}

	public UnitController GetNearestHostileUnitController(Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		UnitController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			Locatable locatable = value.locatable();
			if (locatable.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT) && Hero.Instance.IsHostile(locatable))
			{
				float num2 = Vector3.Distance(value.PositionReal, Hero.Instance.Controller.PositionReal);
				if (filter(value as UnitController) && !(num2 > dist) && num > num2)
				{
					num = num2;
					result = value as UnitController;
				}
			}
		}
		return result;
	}

	public UnitController GetNearesUnitController(Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		UnitController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			if (value.locatable().IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT))
			{
				float num2 = Vector3.Distance(value.PositionReal, Hero.Instance.Controller.PositionReal);
				if (filter(value as UnitController) && !(num2 > dist) && num > num2)
				{
					num = num2;
					result = value as UnitController;
				}
			}
		}
		return result;
	}

	public List<UnitController> GetNearestHostileUnitControllerList(Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		List<UnitController> list = new List<UnitController>();
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			Locatable locatable = value.locatable();
			if (locatable.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT) && Hero.Instance.IsHostile(locatable))
			{
				float num2 = Vector3.Distance(value.PositionReal, Hero.Instance.Controller.PositionReal);
				if (filter(value as UnitController) && !(num2 > dist) && num > num2)
				{
					num = num2;
					list.Add(value as UnitController);
				}
			}
		}
		return list;
	}

	public CreatureController GetNearestHostileForcesCreatureController(Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		CreatureController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			Locatable locatable = value.locatable();
			if (locatable.IsType(ObjectDef.OBJECT_TYPE.TYPE_CREATURE) && (filter == null || filter(value)) && (locatable as Creature).RaceType == CharRaceType.HostileForces)
			{
				Vector3 val = Hero.Instance.Controller.PositionReal - value.PositionReal;
				float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
				if (sqrMagnitude < num && sqrMagnitude <= dist)
				{
					num = sqrMagnitude;
					result = value as CreatureController;
				}
			}
		}
		return result;
	}

	public LocatableController GetNearestLocatableController(QuestObjInst objInst, Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		return GetNearestLocatableController(objInst.objType, objInst.objID, filter, dist);
	}

	public UnitController GetNearestCorpseUnitController(Func<LocatableController, bool> filter = null, bool canhostile = false, float dist = float.MaxValue)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		UnitController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			Locatable locatable = value.locatable();
			if (locatable.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT) && (Hero.Instance.IsHostile(locatable) | canhostile))
			{
				float num2 = Vector3.Distance(value.PositionReal, Hero.Instance.Controller.PositionReal);
				if (filter(value as UnitController) && !(num2 > dist) && num > num2)
				{
					num = num2;
					result = value as UnitController;
				}
			}
		}
		return result;
	}

	public LocatableController GetNearestLocatableController(uint objType, uint objID, Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		LocatableController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			if (value.locatable().GetQuestConditionId((QuestObjType)objType) == objID && (filter == null || filter(value)))
			{
				Vector3 val = Hero.Instance.Controller.PositionReal - value.PositionReal;
				float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
				if (sqrMagnitude < num && sqrMagnitude <= dist)
				{
					num = sqrMagnitude;
					result = value;
				}
			}
		}
		return result;
	}

	public LocatableController GetNearestLocatableController(uint objType, IEnumerable<uint> objIDs, Func<LocatableController, bool> filter = null, float dist = float.MaxValue)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (objIDs == null)
		{
			return null;
		}
		float num = float.MaxValue;
		LocatableController result = null;
		foreach (KeyValuePair<ObjGUID, LocatableController> item in m_Dir)
		{
			LocatableController value = item.Value;
			uint questConditionId = value.locatable().GetQuestConditionId((QuestObjType)objType);
			if (objIDs.Contains(questConditionId) && (filter == null || filter(value)))
			{
				Vector3 val = Hero.Instance.Controller.PositionReal - value.PositionReal;
				float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
				if (sqrMagnitude < num && sqrMagnitude <= dist)
				{
					num = sqrMagnitude;
					result = value;
				}
			}
		}
		return result;
	}

	public LocatableController GetNearestLocatableController(Func<LocatableController, bool> filter, float dist = float.MaxValue)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		LocatableController result = null;
		Dictionary<ObjGUID, LocatableController>.Enumerator enumerator = m_Dir.GetEnumerator();
		while (enumerator.MoveNext())
		{
			LocatableController value = enumerator.Current.Value;
			if (filter(value))
			{
				float num2 = Vector3.Distance(Hero.Instance.Controller.PositionReal, value.PositionReal);
				if (num2 < num && num2 <= dist)
				{
					num = num2;
					result = value;
				}
			}
		}
		return result;
	}

	public LocatableController GetLocatableController(ObjGUID objGuid)
	{
		if (objGuid == ObjGUID.ObjGUID_NULL)
		{
			return null;
		}
		if (m_Dir.TryGetValue(objGuid, out var value))
		{
			return value;
		}
		if (objGuid == Hero.Instance.Guid && Hero.Instance.Controller != null)
		{
			return Hero.Instance.Controller;
		}
		return null;
	}

	public GameObject GetGameObject(ObjGUID objGuid)
	{
		LocatableController locatableController = GetLocatableController(objGuid);
		if (!(locatableController != null))
		{
			return null;
		}
		return locatableController.gameObject;
	}

	public T GetController<T>(ObjGUID objGuid) where T : LocatableController
	{
		LocatableController locatableController = GetLocatableController(objGuid);
		if (!(locatableController != null))
		{
			return null;
		}
		return locatableController as T;
	}

	public T GetLocatable<T>(ObjGUID objGuid) where T : Locatable
	{
		LocatableController locatableController = GetLocatableController(objGuid);
		if (!(locatableController != null))
		{
			return null;
		}
		return locatableController.GetLocatable<T>();
	}

	public Locatable GetLocatable(ObjGUID objGuid)
	{
		LocatableController locatableController = GetLocatableController(objGuid);
		if (!(locatableController != null))
		{
			return null;
		}
		return locatableController.locatable();
	}

	public static bool NetWorkWifi()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)Application.internetReachability == 2)
		{
			return true;
		}
		return false;
	}

	public static bool NetWorkOk()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Application.internetReachability == 0)
		{
			return false;
		}
		return true;
	}

	public T Real_CreateGameObject<T>(ObjGUID objGuid, NetPacket packet) where T : LocatableController, new()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		T obj = new GameObject(typeof(T).Name + objGuid.UID).AddComponent<ObjectBehaviour>().Associate(new T()) as T;
		obj.Guid = objGuid;
		obj.LoadFormPacket(packet);
		obj.m_locatable.Guid = objGuid;
		obj.transform.parent = _UnitRoot.transform;
		return obj;
	}

	public void BeforeLoadScene(bool cleanResBundles = true)
	{
		if (GameSetting.Instance != null && (Object)(object)CameraController.Instance != (Object)null)
		{
			CameraController.Instance.SaveCurCameraSettingToGameSetting();
		}
		UICamera.bResetPress = true;
		m_MapFreezeTime = 0f;
		if (TransportManager.Instance.m_nForcePlayNextCutSceneId == 0)
		{
			TransportManager.Instance.Stop();
		}
		else
		{
			Camera uiCamera = FormManager.Instance.GetUiCamera();
			if (Object.op_Implicit((Object)(object)uiCamera))
			{
				uiCamera.cullingMask = 1 << LayerMask.NameToLayer("GUILayer");
			}
		}
		Hero.Instance.IsLoading = true;
		DeleteAllGameObject();
		CombatLogMgr.Instance.DeInit();
		SpellEffectMgr.Instance.DeInit();
		EffectEventDelegate.s_bRainy = false;
		if (((Object)(object)SingletonMonoBehaviour<AudioController>.DoesInstanceExist() != (Object)null) & cleanResBundles)
		{
			SingletonMonoBehaviour<AudioController>.Instance.CleanAudioCache();
		}
	}

	public void LoadScene()
	{
		if (GameState.Instance.MapInfo != null)
		{
			bool flag = AppState.Instance.SceneId == (int)GameState.Instance.MapInfo.sceneId;
			BeforeLoadScene(!flag);
			LoadingForm loadingForm = FormManager.Instance.GetLoadingForm();
			FormManager.Instance.ShowLoadingForm();
			loadingForm.BeginLoad();
		}
	}

	public void ResetLoginCameras()
	{
		if ((Object)(object)m_loginCamController == (Object)null)
		{
			GameObject val = GameObject.Find("CameraRoot");
			if (Object.op_Implicit((Object)(object)val))
			{
				m_loginCamController = val.GetComponent<LoginCameraContoller>();
			}
			else
			{
				m_loginCamController = null;
			}
		}
	}

	public static int GetAdaptationHeight()
	{
		float num = (float)standard_width / (float)standard_height;
		float num2 = Screen.width;
		float num3 = Screen.height;
		if (num > num2 / num3)
		{
			return Mathf.RoundToInt((float)standard_width / (float)Screen.width * (float)Screen.height);
		}
		return Mathf.RoundToInt((float)standard_height);
	}

	public static int GetAdaptationWidth()
	{
		return Mathf.RoundToInt((float)GetAdaptationHeight() / (float)Screen.height * (float)Screen.width);
	}

	public void SetSceneCull(bool set)
	{
		Camera main = Camera.main;
		if (Object.op_Implicit((Object)(object)main))
		{
			CameraCullDistance component = ((Component)main).GetComponent<CameraCullDistance>();
			if (Object.op_Implicit((Object)(object)component))
			{
				component.SetCullDistance(set);
			}
		}
	}

	private bool IsCanPlayAudio(string audioName, bool bCutScene)
	{
		if (!Object.op_Implicit((Object)(object)SingletonMonoBehaviour<AudioController>.DoesInstanceExist()))
		{
			return false;
		}
		if (CutSceneManager.Instance != null && CutSceneManager.Instance.IsPlayCutScene())
		{
			if (bCutScene)
			{
				CutSceneManager.Instance.AddPlayAudio(audioName);
			}
			if (!bCutScene)
			{
				return false;
			}
		}
		return true;
	}

	public void PlayAudio(string audioName, bool bCutScene = false)
	{
		if (IsCanPlayAudio(audioName, bCutScene))
		{
			AudioController.Play(audioName);
		}
	}

	public void PlayAudio(string audioName, bool bCutScene, float volume)
	{
		if (IsCanPlayAudio(audioName, bCutScene))
		{
			AudioController.Play(audioName, volume);
		}
	}

	public void PlayAudio(string audioName, bool bCutScene, Transform parentObj)
	{
		if (IsCanPlayAudio(audioName, bCutScene))
		{
			AudioController.Play(audioName, parentObj);
		}
	}

	public void PlayAudio(string audioName, bool bCutScene, Vector3 pos)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (IsCanPlayAudio(audioName, bCutScene))
		{
			AudioController.Play(audioName, pos);
		}
	}

	public void PlayAudio(string audioName, bool bCutScene, Vector3 pos, float delay, float volume = 1f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (IsCanPlayAudio(audioName, bCutScene))
		{
			AudioController.Play(audioName, pos, volume, delay);
		}
	}

	public void PlayAudio(string audioName, bool bCutScene, Vector3 pos, Transform parentObj)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (IsCanPlayAudio(audioName, bCutScene))
		{
			AudioController.Play(audioName, pos, parentObj);
		}
	}

	public void SceneLoadFinished()
	{
		Dictionary<ObjGUID, LocatableController>.Enumerator enumerator = m_Dir.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Value.OnSceneLoadFinished();
		}
		if (Hero.Instance.Controller != null && TransportManager.Instance.m_nForcePlayNextCutSceneId == 0)
		{
			Hero.Instance.Controller.OnSceneLoadFinished();
		}
		GameState.Instance.SetDuelTargetGuidAnDInsoloPk(ObjGUID.ObjGUID_NULL, isinsolopk: false);
	}

	public void BackToLoginView()
	{
		Debug.Log((object)"Back to login view");
		UnityHelper.LogInPackage("AppGame_BackToLoginView");
		GameSession.Instance.ShutdownSession();
		GameSetting.Instance.Save(now: true);
		if (!UIMainLayer.Instance.IsTopmostFormByType(FormType.FORM_TYPE_LOGIN))
		{
			UIMainLayer.Instance.SwitchForm(null, "LoginForm", new FormParamter(false));
		}
		Instance.EnterLoginScene();
	}

	public void UpdateAdaptIphoneX()
	{
		if (mAdaptIphoneXFunc != null)
		{
			mAdaptIphoneXFunc();
		}
	}

	public void InitAdaptInfo(ref List<IphoneXAdaptInfo> list)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (Instance.mIsIphoneX)
		{
			for (int i = 0; i < list.Count; i++)
			{
				IphoneXAdaptInfo value = list[i];
				value.oriPos = value.go.transform.localPosition;
				value.adaptPos = value.oriPos + value.offset;
				list[i] = value;
			}
		}
	}

	public void AdaptIphoneX(ref List<IphoneXAdaptInfo> iphonexAdaptList, ScreenOrientation currentOri)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)currentOri == 3)
		{
			foreach (IphoneXAdaptInfo iphonexAdapt in iphonexAdaptList)
			{
				if (iphonexAdapt.type == IphoneXAdaptInfo.AdaptType.Left)
				{
					iphonexAdapt.go.transform.localPosition = iphonexAdapt.adaptPos;
				}
				else
				{
					iphonexAdapt.go.transform.localPosition = iphonexAdapt.oriPos;
				}
			}
			return;
		}
		if ((int)currentOri != 4)
		{
			return;
		}
		foreach (IphoneXAdaptInfo iphonexAdapt2 in iphonexAdaptList)
		{
			if (iphonexAdapt2.type == IphoneXAdaptInfo.AdaptType.Left)
			{
				iphonexAdapt2.go.transform.localPosition = iphonexAdapt2.oriPos;
			}
			else
			{
				iphonexAdapt2.go.transform.localPosition = iphonexAdapt2.adaptPos;
			}
		}
	}

	public static uint GetMapIDFromNpcID(uint npcID)
	{
		if (npcID > 4194304)
		{
			return npcID >> 22;
		}
		return npcID >> 10;
	}

	public static void SetActiveSafe(GameObject obj, bool value)
	{
		if (obj.activeSelf != value)
		{
			obj.SetActive(value);
		}
	}

	private void CreateCrashTrackWrite()
	{
		string persistentFilePath = ResPathBase.GetPersistentFilePath("crashtrack.txt");
		writer_ = new FileStream(persistentFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite);
		if (writer_.Length < 20971520)
		{
			writer_.Seek(writer_.Length, SeekOrigin.Begin);
		}
		else
		{
			writer_.Seek(0L, SeekOrigin.Begin);
		}
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		lock (lock_)
		{
			if (writer_ == null)
			{
				CreateCrashTrackWrite();
			}
			if ((int)type != 4 && (int)type != 0)
			{
				return;
			}
			string text = StringBuilderManager.Format("{0} {1}: {2}\n{3}\n", DateTime.Now, type, logString, stackTrace);
			if (AppStart.Instance.isDebug)
			{
				if (_localChatCacheErrLogMsg.Count > 2)
				{
					_localChatCacheErrLogMsg.RemoveAt(0);
				}
				_localChatCacheErrLogMsg.Add(new ChatCache.ChatInfoStruct
				{
					chat = text
				});
			}
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			writer_.Write(bytes, 0, bytes.Length);
			writer_.Flush();
		}
	}

	private void LowerDisplay()
	{
		Debug.Log((object)"LowerDisplay");
	}

	public void RefreshTaskState()
	{
		foreach (LocatableController value in m_NpcDir.Values)
		{
			(value as CreatureController).RefreshTaskState();
		}
	}

	public void CaptureLogThread(string condition, string stacktrace, LogType type)
	{
		UnityHelper.LogInPackage("AppGame_CaptureLogThread_condition   " + condition);
		UnityHelper.LogInPackage("AppGame_CaptureLogThread_stacktrace   " + stacktrace);
	}
}
