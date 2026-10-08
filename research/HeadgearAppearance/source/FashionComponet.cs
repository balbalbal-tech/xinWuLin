using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

public class FashionComponet : MonoSimpleAdapter
{
	public delegate void LoadFinishedCallback();

	private class PartInfo
	{
		public uint resId;

		public uint waitId;

		public string resName;

		public GameObject go;

		private bool loading;

		private Action<bool> m_cb;

		public void Destory(bool destoryObj = false)
		{
			if (destoryObj && (Object)(object)go != (Object)null)
			{
				AddressableManager.Destroy(go);
			}
			resId = (waitId = 0u);
			resName = string.Empty;
			go = null;
			loading = false;
			m_cb = null;
		}

		public void LoadAsset(Action<bool> cb, GameObject parent = null)
		{
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			if (loading)
			{
				m_cb = (Action<bool>)Delegate.Combine(m_cb, (Action<bool>)delegate
				{
					LoadAsset(cb, parent);
				});
				return;
			}
			m_cb = cb;
			if (waitId != 0)
			{
				if (resId != waitId || (Object)(object)go == (Object)null)
				{
					resId = waitId;
					resName = DataManager.GetResourceDBPath(resId);
					if ((Object)(object)parent != (Object)null)
					{
						if ((Object)(object)go != (Object)null)
						{
							AddressableManager.Destroy(go);
							go = null;
						}
						loading = true;
						AddressableManager.Instance.Instantiate(resName, parent, delegate(GameObject obj)
						{
							//IL_0028: Unknown result type (might be due to invalid IL or missing references)
							//IL_0042: Unknown result type (might be due to invalid IL or missing references)
							//IL_005c: Unknown result type (might be due to invalid IL or missing references)
							loading = false;
							go = obj;
							go.transform.localPosition = Vector3.zero;
							go.transform.localRotation = Quaternion.identity;
							go.transform.localScale = Vector3.one;
							NGUITools.SetLayer(go, parent.layer);
							RunAndClearCB(result: true);
						});
					}
					else
					{
						loading = true;
						AddressableManager.Instance.LoadAssetAsync(resName, delegate(AsyncOperationHandle<GameObject> handle)
						{
							loading = false;
							go = handle.Result;
							RunAndClearCB(result: true);
						}, delegate
						{
							loading = false;
							RunAndClearCB(result: false);
						});
					}
				}
				else if ((Object)(object)parent != (Object)null)
				{
					go.transform.SetParent(parent.transform);
					go.transform.localPosition = Vector3.zero;
					go.transform.localRotation = Quaternion.identity;
					go.transform.localScale = Vector3.one;
					NGUITools.SetLayer(go, parent.layer);
					RunAndClearCB(result: true);
				}
				else
				{
					RunAndClearCB(result: true);
				}
				waitId = 0u;
			}
			else
			{
				if ((Object)(object)go != (Object)null && (Object)(object)parent != (Object)null)
				{
					AddressableManager.Destroy(go);
					go = null;
				}
				RunAndClearCB(result: true);
				Destory();
			}
		}

		private void RunAndClearCB(bool result)
		{
			m_cb?.Invoke(result);
			m_cb = null;
		}
	}

	public LoadFinishedCallback m_CallbackAll;

	private GameObject mMeshParent;

	private PlayerController mPlayerController;

	private List<PartInfo> mPartInfos = new List<PartInfo>(12);

	private Dictionary<string, GameObject> m_allGOs = new Dictionary<string, GameObject>();

	private BodyType m_curBodyType;

	private bool m_needLoadModleParts;

	private bool m_loadingModleParts;

	private ulong m_waittingLoadPart;

	private Dictionary<uint, List<PartInfo>> mOtherParts = new Dictionary<uint, List<PartInfo>>();

	public bool mMergeTexture = true;

	private SkinnedMeshRenderer meshRoot;

	private List<Transform> bones = new List<Transform>();

	private List<Material> materials = new List<Material>();

	private List<CombineInstance> combineInstances = new List<CombineInstance>();

	private Dictionary<string, Transform> tempBones = new Dictionary<string, Transform>();

	private Dictionary<string, int> skeletonBonesDict = new Dictionary<string, int>();

	private List<MeshRenderer> weaponSkinnedMesh = new List<MeshRenderer>();

	private Shader initShader;

	public GameObject MeshParent => mMeshParent;

	public GameObject SkeletonObj { get; private set; }

	private void Awake()
	{
		for (int i = 0; i < 12; i++)
		{
			mPartInfos.Add(new PartInfo());
		}
	}

	private void OnDestroy()
	{
		StopAllCoroutines();
		if ((Object)(object)meshRoot != (Object)null)
		{
			if (mMergeTexture && Object.op_Implicit((Object)(object)((Renderer)meshRoot).sharedMaterial))
			{
				Object.Destroy((Object)(object)((Renderer)meshRoot).sharedMaterial.mainTexture);
				Object.Destroy((Object)(object)((Renderer)meshRoot).sharedMaterial);
			}
			Object.Destroy((Object)(object)meshRoot.sharedMesh);
		}
		for (int i = 0; i < 12; i++)
		{
			mPartInfos[i].Destory();
		}
		foreach (KeyValuePair<uint, List<PartInfo>> mOtherPart in mOtherParts)
		{
			foreach (PartInfo item in mOtherPart.Value)
			{
				item.Destory(destoryObj: true);
			}
		}
		mOtherParts.Clear();
	}

	public void ConfigureComponent(PlayerController playerController)
	{
		if (playerController != null)
		{
			mPlayerController = playerController;
			mMeshParent = mPlayerController.m_MeshObject;
			SetBodyType((BodyType)mPlayerController.player.RoleCreateData.sizeId);
		}
		else
		{
			mMeshParent = NGUITools.AddChild(base.gameObject);
			((Object)mMeshParent).name = "MeshUI";
		}
	}

	public void ConfigureComponent(GameObject go, BodyType bodyType)
	{
		mPlayerController = null;
		mMeshParent = go;
		SetBodyType(bodyType);
	}

	public void SetBodyType(BodyType bodyType)
	{
		if (m_curBodyType == bodyType)
		{
			return;
		}
		if ((Object)(object)meshRoot != (Object)null)
		{
			Object.Destroy((Object)(object)meshRoot.sharedMesh);
			if (mMergeTexture && Object.op_Implicit((Object)(object)((Renderer)meshRoot).sharedMaterial))
			{
				Object.Destroy((Object)(object)((Renderer)meshRoot).sharedMaterial.mainTexture);
				Object.Destroy((Object)(object)((Renderer)meshRoot).sharedMaterial);
			}
			Object.DestroyImmediate((Object)(object)SkeletonObj);
			SkeletonObj = null;
		}
		AddressableManager.Instance.Instantiate(GetSkeletonName(bodyType), MeshParent.gameObject, OnLoadSkeletonSuccess);
		m_curBodyType = bodyType;
	}

	private void OnLoadSkeletonSuccess(GameObject obj)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		SkeletonObj = obj;
		SkeletonObj.tag = "skeleton";
		if ((Object)(object)SkeletonObj.GetComponent<Animation>() == (Object)null)
		{
			SkeletonObj.AddComponent<Animation>();
		}
		meshRoot = SkeletonObj.GetComponent<SkinnedMeshRenderer>();
		if ((Object)(object)meshRoot == (Object)null)
		{
			meshRoot = SkeletonObj.AddComponent<SkinnedMeshRenderer>();
		}
		((Component)meshRoot).transform.localScale = LocatableController.Scale;
		Transform[] componentsInChildren = ((Component)meshRoot).GetComponentsInChildren<Transform>(true);
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Transform val = componentsInChildren[i];
			skeletonBonesDict[((Object)val).name] = i;
		}
		m_allGOs.Clear();
		FormUtils.CollectGameObjects(((Component)meshRoot).gameObject, m_allGOs);
		if (mPlayerController != null)
		{
			mPlayerController.allGOs = m_allGOs;
		}
		mPartInfos[0].go = ((Component)meshRoot).gameObject;
		if (m_needLoadModleParts)
		{
			LoadModleParts();
		}
	}

	public bool WeaponChange()
	{
		if (mPartInfos[5].waitId == mPartInfos[5].resId)
		{
			return mPartInfos[6].waitId != mPartInfos[6].resId;
		}
		return true;
	}

	public void SetModlePart(ModleParts part, uint loadID)
	{
		mPartInfos[(int)part].waitId = loadID;
	}

	private void SetNeedLoad(ModleParts part, Action cb, GameObject parent = null)
	{
		Utils.BIT_SET(ref m_waittingLoadPart, (int)part);
		mPartInfos[(int)part].LoadAsset(delegate(bool loadFinish)
		{
			cb?.Invoke();
			if (loadFinish)
			{
				Utils.BIT_CLR(ref m_waittingLoadPart, (int)part);
			}
		}, parent);
	}

	public void LoadModleParts()
	{
		m_needLoadModleParts = true;
		if ((Object)(object)SkeletonObj == (Object)null || m_loadingModleParts)
		{
			return;
		}
		m_loadingModleParts = true;
		for (int i = 1; i < 5; i++)
		{
			uint waitId = mPartInfos[i].waitId;
			if (DBMgr.Instance.tblResourceModel.GetEntry(waitId, out var value) && value.combination != null && value.combination.Count == 2)
			{
				mPartInfos[(int)value.combination[0]].waitId = value.combination[1];
			}
		}
		StartCoroutine(RunLoadModleParts());
	}

	public GameObject GetMountGo()
	{
		return mPartInfos[7].go;
	}

	public void LoadMountModel()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)mPartInfos[7].go != (Object)null)
		{
			((Component)meshRoot).transform.SetParent(MeshParent.transform);
			((Component)meshRoot).transform.localPosition = Vector3.zero;
			((Component)meshRoot).transform.localRotation = Quaternion.identity;
		}
		SetNeedLoad(ModleParts.Mount, delegate
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			GameObject go = mPartInfos[7].go;
			if ((Object)(object)go != (Object)null)
			{
				go.transform.localScale = LocatableController.Scale;
				GameObject val = UnityHelper.Find(go, "$mount");
				((Component)meshRoot).transform.SetParent(val.transform);
				((Component)meshRoot).transform.localPosition = Vector3.zero;
				((Component)meshRoot).transform.localRotation = Quaternion.identity;
				go.tag = "mount";
			}
		}, MeshParent);
	}

	private IEnumerator RunLoadModleParts()
	{
		m_waittingLoadPart = 0uL;
		LoadMountModel();
		weaponSkinnedMesh.Clear();
		SetNeedLoad(ModleParts.NeedMerge, delegate
		{
			GetWeaponMeshRenderer(mPartInfos[5].go);
		}, m_allGOs["$youshou"]);
		SetNeedLoad(ModleParts.Lweapon, delegate
		{
			GetWeaponMeshRenderer(mPartInfos[6].go);
		}, m_allGOs["$zuoshou"]);
		if (mPlayerController != null)
		{
			SetNeedLoad(ModleParts.HelmPendant, null, m_allGOs["$touyou"]);
			SetNeedLoad(ModleParts.HelmPendant, null, m_allGOs["$touzuo"]);
			SetNeedLoad(ModleParts.ArmorPendant, null, m_allGOs["$bei"]);
			SetNeedLoad(ModleParts.RTrousersPendant, null, m_allGOs["$footyou"]);
			SetNeedLoad(ModleParts.LTrousersPendant, null, m_allGOs["$footzuo"]);
		}
		CTableCache<CombinedModel> tblCombinedModel = DBMgr.Instance.tblCombinedModel;
		for (int num = 1; num < 5; num++)
		{
			if (mOtherParts.TryGetValue(mPartInfos[num].resId, out var value))
			{
				foreach (PartInfo item in value)
				{
					item.Destory(destoryObj: true);
				}
				mOtherParts.Remove(mPartInfos[num].resId);
			}
			CombinedModel entry = tblCombinedModel.GetEntry(mPartInfos[num].waitId);
			if (entry != null)
			{
				List<PartInfo> list = new List<PartInfo>();
				for (int num2 = 0; num2 < entry.streamer.Count; num2++)
				{
					PartInfo partInfo = new PartInfo();
					partInfo.waitId = entry.streamer[num2];
					partInfo.LoadAsset(null, m_allGOs[entry.point[num2]]);
					list.Add(partInfo);
				}
				mOtherParts.Add(mPartInfos[num].waitId, list);
			}
			SetNeedLoad((ModleParts)num, null);
		}
		float startTime = Time.realtimeSinceStartup;
		while (m_waittingLoadPart != 0L)
		{
			if (Time.realtimeSinceStartup - startTime > 100f)
			{
				StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
				builder.Append("load modle parts time out! ");
				for (int num3 = 1; num3 < 12; num3++)
				{
					if (Utils.BIT_ISSET(m_waittingLoadPart, num3))
					{
						ModleParts modleParts = (ModleParts)num3;
						builder.Append(modleParts.ToString()).Append(" ");
					}
				}
				Debug.LogError((object)StringBuilderManager.Instance.FreeBuilder(builder));
				break;
			}
			yield return 1;
		}
		if (mMergeTexture)
		{
			MergeMeshAndTexture();
		}
		else
		{
			MergeMeshs();
		}
		m_CallbackAll?.Invoke();
		if (mPlayerController != null)
		{
			mPlayerController.LoadComplete((Object)(object)((Component)meshRoot).gameObject, null);
		}
		m_needLoadModleParts = false;
		m_loadingModleParts = false;
	}

	public void SetMeshRoot(float a)
	{
		if ((Object)(object)meshRoot != (Object)null)
		{
			if (a < 1f)
			{
				initShader = ((Renderer)meshRoot).sharedMaterial.shader;
				((Renderer)meshRoot).sharedMaterial.shader = Shader.Find("Unlit/AlphaChange");
				((Renderer)meshRoot).sharedMaterial.renderQueue = 3000;
				((Renderer)meshRoot).sharedMaterial.SetFloat("_AlphaScale", a);
			}
			else
			{
				((Renderer)meshRoot).sharedMaterial.shader = initShader;
			}
		}
	}

	private void MergeMeshs()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		bones.Clear();
		tempBones.Clear();
		materials.Clear();
		combineInstances.Clear();
		Transform[] componentsInChildren = ((Component)meshRoot).GetComponentsInChildren<Transform>(true);
		for (int i = 1; i < 5; i++)
		{
			if ((Object)(object)mPartInfos[i].go == (Object)null)
			{
				continue;
			}
			SkinnedMeshRenderer componentInChildren = mPartInfos[i].go.GetComponentInChildren<SkinnedMeshRenderer>();
			materials.AddRange(((Renderer)componentInChildren).sharedMaterials);
			List<CombineInstance> list = combineInstances;
			CombineInstance item = default(CombineInstance);
			((CombineInstance)(ref item)).mesh = componentInChildren.sharedMesh;
			((CombineInstance)(ref item)).subMeshIndex = 0;
			list.Add(item);
			int num = componentInChildren.bones.Length;
			for (int j = 0; j < num; j++)
			{
				string text = ((Object)componentInChildren.bones[j]).name;
				if (!skeletonBonesDict.TryGetValue(text, out var value))
				{
					continue;
				}
				Transform value2 = componentsInChildren[value];
				if (((Object)value2).name != text && !tempBones.TryGetValue(text, out value2))
				{
					Transform[] array = componentsInChildren;
					foreach (Transform val in array)
					{
						if (((Object)val).name == text)
						{
							tempBones.Add(text, val);
							value2 = val;
							break;
						}
					}
				}
				bones.Add(value2);
			}
		}
		if ((Object)(object)meshRoot.sharedMesh == (Object)null)
		{
			meshRoot.sharedMesh = new Mesh();
		}
		meshRoot.sharedMesh.CombineMeshes(combineInstances.ToArray(), true, false);
		((Renderer)meshRoot).sharedMaterial = materials[0];
		meshRoot.bones = bones.ToArray();
		meshRoot.rootBone = ((Component)meshRoot).transform;
	}

	private void MergeMeshAndTexture()
	{
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected O, but got Unknown
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		bones.Clear();
		tempBones.Clear();
		combineInstances.Clear();
		Material val = null;
		List<Texture2D> list = new List<Texture2D>();
		List<Vector2[]> list2 = new List<Vector2[]>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Transform[] componentsInChildren = ((Component)meshRoot).GetComponentsInChildren<Transform>(true);
		for (int i = 1; i < 5; i++)
		{
			if ((Object)(object)mPartInfos[i].go == (Object)null)
			{
				continue;
			}
			SkinnedMeshRenderer componentInChildren = mPartInfos[i].go.GetComponentInChildren<SkinnedMeshRenderer>();
			if ((Object)(object)val == (Object)null)
			{
				val = Object.Instantiate<Material>(((Renderer)componentInChildren).sharedMaterial);
			}
			List<CombineInstance> list3 = combineInstances;
			CombineInstance item = default(CombineInstance);
			((CombineInstance)(ref item)).mesh = componentInChildren.sharedMesh;
			((CombineInstance)(ref item)).subMeshIndex = 0;
			list3.Add(item);
			list2.Add(componentInChildren.sharedMesh.uv);
			num3 += componentInChildren.sharedMesh.uv.Length;
			if ((Object)(object)((Renderer)componentInChildren).sharedMaterial.mainTexture != (Object)null)
			{
				Texture mainTexture = ((Renderer)componentInChildren).sharedMaterial.mainTexture;
				list.Add((Texture2D)(object)((mainTexture is Texture2D) ? mainTexture : null));
				num += ((Renderer)componentInChildren).sharedMaterial.mainTexture.width;
				num2 += ((Renderer)componentInChildren).sharedMaterial.mainTexture.height;
			}
			int num4 = componentInChildren.bones.Length;
			for (int j = 0; j < num4; j++)
			{
				string text = ((Object)componentInChildren.bones[j]).name;
				if (!skeletonBonesDict.TryGetValue(text, out var value))
				{
					continue;
				}
				Transform value2 = componentsInChildren[value];
				if (((Object)value2).name != text && !tempBones.TryGetValue(text, out value2))
				{
					Transform[] array = componentsInChildren;
					foreach (Transform val2 in array)
					{
						if (((Object)val2).name == text)
						{
							tempBones.Add(text, val2);
							value2 = val2;
							break;
						}
					}
				}
				bones.Add(value2);
			}
		}
		if ((Object)(object)meshRoot.sharedMesh != (Object)null)
		{
			if (Object.op_Implicit((Object)(object)((Renderer)meshRoot).sharedMaterial))
			{
				Object.Destroy((Object)(object)((Renderer)meshRoot).sharedMaterial.mainTexture);
				Object.Destroy((Object)(object)((Renderer)meshRoot).sharedMaterial);
			}
			Object.Destroy((Object)(object)meshRoot.sharedMesh);
		}
		meshRoot.sharedMesh = new Mesh();
		meshRoot.sharedMesh.CombineMeshes(combineInstances.ToArray(), true, false);
		((Renderer)meshRoot).sharedMaterial = val;
		meshRoot.bones = bones.ToArray();
		meshRoot.rootBone = ((Component)meshRoot).transform;
		Texture2D val3 = new Texture2D(get2Pow(num), get2Pow(num2));
		Rect[] array2 = val3.PackTextures(list.ToArray(), 0);
		Vector2[] array3 = (Vector2[])(object)new Vector2[num3];
		int num5 = 0;
		for (int l = 0; l < list2.Count; l++)
		{
			Vector2[] array4 = list2[l];
			foreach (Vector2 val4 in array4)
			{
				array3[num5].x = Mathf.Lerp(((Rect)(ref array2[l])).xMin, ((Rect)(ref array2[l])).xMax, val4.x);
				array3[num5].y = Mathf.Lerp(((Rect)(ref array2[l])).yMin, ((Rect)(ref array2[l])).yMax, val4.y);
				num5++;
			}
		}
		if ((Object)(object)val != (Object)null)
		{
			val.mainTexture = (Texture)(object)val3;
		}
		meshRoot.sharedMesh.uv = array3;
	}

	public int get2Pow(int into)
	{
		int num = 1;
		for (int i = 0; i < 10; i++)
		{
			num *= 2;
			if (num > into)
			{
				break;
			}
		}
		return num;
	}

	private void GetWeaponMeshRenderer(GameObject obj)
	{
		if (!((Object)(object)obj == (Object)null))
		{
			MeshRenderer componentInChildren = obj.GetComponentInChildren<MeshRenderer>();
			weaponSkinnedMesh.Add(componentInChildren);
		}
	}

	public void SetWeaponSkinnedMesh(bool condition)
	{
		if (weaponSkinnedMesh.Count != 0)
		{
			for (int i = 0; i < weaponSkinnedMesh.Count; i++)
			{
				((Renderer)weaponSkinnedMesh[0]).enabled = !condition;
			}
		}
	}

	public static string GetSkeletonName(BodyType bodyType)
	{
		switch (bodyType)
		{
		case BodyType.Man_1:
			return "skeleton_m1";
		case BodyType.Woman_1:
			return "skeleton_w1";
		case BodyType.Man_2:
			return "skeleton_m2";
		case BodyType.Woman_2:
			return "skeleton_w2";
		default:
			Debug.LogError((object)("error body type : " + (int)bodyType));
			return string.Empty;
		}
	}
}
