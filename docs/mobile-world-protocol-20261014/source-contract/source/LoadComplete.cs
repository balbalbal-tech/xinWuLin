using CodeShare;
using UnityEngine;

public class LoadComplete
{
	private static string[] denglu = new string[3] { "denglu_jx", "denglu_ss", "denglu_lz" };

	public static void onSceneLoadAwake()
	{
		LoadSceneComplete();
	}

	public static void SceneLoadFinished()
	{
		Hero.Instance.IsLoading = false;
		if (!string.IsNullOrEmpty(AppState.Instance.SceneModelFile))
		{
			if (Hero.Instance.Controller != null)
			{
				Hero.Instance.Controller.m_TutorialComponent.CheckForm();
				bool flag = Hero.Instance.Controller.m_TutorialComponent.IsInTutorial;
				if (!flag && Hero.Instance.m_TutorialPrototype != null)
				{
					flag = UIMainLayer.Instance.IsFormActive(Hero.Instance.m_TutorialPrototype.m_targetFormType);
				}
				if (!flag)
				{
					Hero.Instance.Controller.m_TutorialComponent.EndHint();
					Hero.Instance.Controller.m_TutorialComponent.TriggerTutorial(TutorialTrigger.TUTORIAL_TRIGGER_TYPE.TTT_ENTER_MAP, GameState.Instance.MapInfo.Id);
				}
			}
			if ((Object)(object)Camera.main != (Object)null)
			{
				MonoPostponeAdapter.GetOrNew<Camera2DController>(((Component)Camera.main).gameObject);
			}
			GameSession.Instance.SendLoadMapFinish();
		}
		else
		{
			FormManager.Instance.HideLoadingForm();
		}
		AppGame.Instance.SceneLoadFinished();
	}

	private static void LoadSceneComplete()
	{
		if (QualityController.Instance != null)
		{
			QualityController.Instance.OnValidate();
		}
		if (string.IsNullOrEmpty(AppState.Instance.SceneModelFile))
		{
			LoadLoginScene();
		}
		else
		{
			LoadGameScene();
		}
	}

	private static void LoadLoginScene()
	{
		AppGame.Instance.ResetLoginCameras();
		FormManager.Instance.ClearAllForms();
		if (AppGame.Instance.m_isChangeRole)
		{
			GameSession.Instance.SendGetCharacterList();
			AppGame.Instance.m_isChangeRole = false;
		}
		else
		{
			FormManager.Instance.EnableCameraAdaptation(enableCamera: true);
			UIMainLayer.Instance.SwitchForm(null, (AppGame.Instance.m_UpdatePlace != AppGame.UPDATEPLACE.UP_START) ? "ResUpdateForm" : "LoginForm", new FormParamter(false));
		}
	}

	private static void LoadGameScene()
	{
		UnitIcon2DManager.Instance?.Clean();
		FormManager.Instance.ClearAllForms();
		FormManager.Instance.EnableCameraAdaptation(enableCamera: true);
		if (UIMainLayer.Instance.GetFormStackNum() == 0)
		{
			GameState.Instance.CleanAllmapPoint();
			UIMainLayer.Instance.PushForm("Castbar");
			UIMainLayer.Instance.PushForm("UnitIcon2DManager");
			UIMainLayer.Instance.PushForm("NpcBubblingManager");
			UIMainLayer.Instance.PushForm("PlayerBubblingManager");
			UIMainLayer.Instance.PushForm("ScrollingNewsForm");
			DataManager.PushMiniMap();
			UIMainLayer.Instance.PushForm("BattleTipForm");
			UIMainLayer.Instance.PushForm("MainWindow");
		}
		CutSceneManager.Instance.Stop();
		if (Camera2DController.Instance == null || (Object)(object)Camera2DController.Instance.Camera != (Object)(object)Camera.main)
		{
			if (Camera2DController.Instance != null)
			{
				Object.DestroyImmediate((Object)(object)Camera2DController.Instance.behaviour);
			}
			MonoPostponeAdapter.New<Camera2DController>(((Component)Camera.main).gameObject);
		}
		GameSetting.Instance.Save();
		if (Hero.Instance != null && !(DataManager.GetAudioClipById(GameState.Instance.MAPID) == "tongtianta_20LV.assetbundle") && !(DataManager.GetAudioClipById(GameState.Instance.MAPID) == "tongtianta_20LV"))
		{
			AudioObject currentMusic = AudioController.GetCurrentMusic();
			string audioClipById = DataManager.GetAudioClipById(GameState.Instance.MAPID);
			if (((Object)(object)currentMusic == (Object)null || currentMusic.audioID != audioClipById) && Hero.Instance.Controller != null)
			{
				Hero.Instance.Controller.UpdateMusicChange(forceUpdate: true);
			}
		}
	}
}
