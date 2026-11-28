using System.Collections.Generic;
using UnityEngine;

public class NcEffectBehaviour : MonoBehaviour
{
	public class _RuntimeIntance
	{
		public GameObject m_ParentGameObject;

		public GameObject m_ChildGameObject;

		public _RuntimeIntance(GameObject parentGameObject, GameObject childGameObject)
		{
			m_ParentGameObject = parentGameObject;
			m_ChildGameObject = childGameObject;
		}
	}

	private static bool m_bShuttingDown;

	private static GameObject m_RootInstance;

	public float m_fUserTag;

	protected MeshFilter m_MeshFilter;

	protected List<Material> m_RuntimeMaterials;

	public NcEffectBehaviour()
	{
		m_MeshFilter = null;
	}

	public static float GetEngineTime()
	{
		if (Time.time == 0f)
		{
			return 1E-06f;
		}
		return Time.time;
	}

	public static float GetEngineDeltaTime()
	{
		return Time.deltaTime;
	}

	public virtual int GetAnimationState()
	{
		return -1;
	}

	public static GameObject GetRootInstanceEffect()
	{
		if (!IsSafe())
		{
			return null;
		}
		if (m_RootInstance == null)
		{
			m_RootInstance = GameObject.Find("_InstanceObject");
			if (m_RootInstance == null)
			{
				m_RootInstance = new GameObject("_InstanceObject");
			}
		}
		return m_RootInstance;
	}

	protected static void SetActive(GameObject target, bool bActive)
	{
		target.SetActive(bActive);
	}

	protected static void SetActiveRecursively(GameObject target, bool bActive)
	{
		int num = target.transform.GetChildCount() - 1;
		while (0 <= num)
		{
			if (num < target.transform.GetChildCount())
			{
				SetActiveRecursively(target.transform.GetChild(num).gameObject, bActive);
			}
			num--;
		}
		target.SetActive(bActive);
	}

	protected static bool IsActive(GameObject target)
	{
		return target.activeInHierarchy && target.activeSelf;
	}

	protected static void RemoveAllChildObject(GameObject parent, bool bImmediate)
	{
		int num = parent.transform.GetChildCount() - 1;
		while (0 <= num)
		{
			if (num < parent.transform.GetChildCount())
			{
				Transform child = parent.transform.GetChild(num);
				if (bImmediate)
				{
					Object.DestroyImmediate(child.gameObject);
				}
				else
				{
					Object.Destroy(child.gameObject);
				}
			}
			num--;
		}
	}

	public static void HideNcDelayActive(GameObject tarObj)
	{
		SetActiveRecursively(tarObj, false);
	}

	public static Texture[] PreloadTexture(GameObject tarObj)
	{
		if (tarObj == null)
		{
			return new Texture[0];
		}
		List<GameObject> list = new List<GameObject>();
		list.Add(tarObj);
		return PreloadTexture(tarObj, list);
	}

	private static Texture[] PreloadTexture(GameObject tarObj, List<GameObject> parentPrefabList)
	{
		if (!IsSafe())
		{
			return null;
		}
		Renderer[] componentsInChildren = tarObj.GetComponentsInChildren<Renderer>(true);
		List<Texture> list = new List<Texture>();
		Renderer[] array = componentsInChildren;
		Renderer[] array2 = array;
		foreach (Renderer renderer in array2)
		{
			if (renderer.sharedMaterials == null || renderer.sharedMaterials.Length <= 0)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			Material[] array3 = sharedMaterials;
			foreach (Material material in array3)
			{
				if (material != null && material.mainTexture != null)
				{
					list.Add(material.mainTexture);
				}
			}
		}
		NcAttachPrefab[] componentsInChildren2 = tarObj.GetComponentsInChildren<NcAttachPrefab>(true);
		NcAttachPrefab[] array4 = componentsInChildren2;
		NcAttachPrefab[] array5 = array4;
		foreach (NcAttachPrefab ncAttachPrefab in array5)
		{
			if (ncAttachPrefab.m_AttachPrefab != null)
			{
				Texture[] array6 = PreloadPrefab(ncAttachPrefab.m_AttachPrefab, parentPrefabList, true);
				if (array6 == null)
				{
					ncAttachPrefab.m_AttachPrefab = null;
				}
				else
				{
					list.AddRange(array6);
				}
			}
		}
		NcParticleSystem[] componentsInChildren3 = tarObj.GetComponentsInChildren<NcParticleSystem>(true);
		NcParticleSystem[] array7 = componentsInChildren3;
		NcParticleSystem[] array8 = array7;
		foreach (NcParticleSystem ncParticleSystem in array8)
		{
			if (ncParticleSystem.m_AttachPrefab != null)
			{
				Texture[] array9 = PreloadPrefab(ncParticleSystem.m_AttachPrefab, parentPrefabList, true);
				if (array9 == null)
				{
					ncParticleSystem.m_AttachPrefab = null;
				}
				else
				{
					list.AddRange(array9);
				}
			}
		}
		NcSpriteTexture[] componentsInChildren4 = tarObj.GetComponentsInChildren<NcSpriteTexture>(true);
		NcSpriteTexture[] array10 = componentsInChildren4;
		NcSpriteTexture[] array11 = array10;
		foreach (NcSpriteTexture ncSpriteTexture in array11)
		{
			if (ncSpriteTexture.m_NcSpriteFactoryPrefab != null)
			{
				Texture[] array12 = PreloadPrefab(ncSpriteTexture.m_NcSpriteFactoryPrefab, parentPrefabList, false);
				if (array12 != null)
				{
					list.AddRange(array12);
				}
			}
		}
		NcParticleSpiral[] componentsInChildren5 = tarObj.GetComponentsInChildren<NcParticleSpiral>(true);
		NcParticleSpiral[] array13 = componentsInChildren5;
		NcParticleSpiral[] array14 = array13;
		foreach (NcParticleSpiral ncParticleSpiral in array14)
		{
			if (ncParticleSpiral.m_ParticlePrefab != null)
			{
				Texture[] array15 = PreloadPrefab(ncParticleSpiral.m_ParticlePrefab, parentPrefabList, false);
				if (array15 != null)
				{
					list.AddRange(array15);
				}
			}
		}
		NcParticleEmit[] componentsInChildren6 = tarObj.GetComponentsInChildren<NcParticleEmit>(true);
		NcParticleEmit[] array16 = componentsInChildren6;
		NcParticleEmit[] array17 = array16;
		foreach (NcParticleEmit ncParticleEmit in array17)
		{
			if (ncParticleEmit.m_ParticlePrefab != null)
			{
				Texture[] array18 = PreloadPrefab(ncParticleEmit.m_ParticlePrefab, parentPrefabList, false);
				if (array18 != null)
				{
					list.AddRange(array18);
				}
			}
		}
		NcAttachSound[] componentsInChildren7 = tarObj.GetComponentsInChildren<NcAttachSound>(true);
		NcAttachSound[] array19 = componentsInChildren7;
		NcAttachSound[] array20 = array19;
		foreach (NcAttachSound ncAttachSound in array20)
		{
			if (ncAttachSound.m_AudioClip != null)
			{
			}
		}
		NcSpriteFactory[] componentsInChildren8 = tarObj.GetComponentsInChildren<NcSpriteFactory>(true);
		NcSpriteFactory[] array21 = componentsInChildren8;
		NcSpriteFactory[] array22 = array21;
		foreach (NcSpriteFactory ncSpriteFactory in array22)
		{
			if (ncSpriteFactory.m_SpriteList == null)
			{
				continue;
			}
			for (int num4 = 0; num4 < ncSpriteFactory.m_SpriteList.Count; num4++)
			{
				if (ncSpriteFactory.m_SpriteList[num4].m_EffectPrefab != null)
				{
					Texture[] array23 = PreloadPrefab(ncSpriteFactory.m_SpriteList[num4].m_EffectPrefab, parentPrefabList, true);
					if (array23 == null)
					{
						ncSpriteFactory.m_SpriteList[num4].m_EffectPrefab = null;
					}
					else
					{
						list.AddRange(array23);
					}
					if (ncSpriteFactory.m_SpriteList[num4].m_AudioClip != null)
					{
					}
				}
			}
		}
		return list.ToArray();
	}

	private static Texture[] PreloadPrefab(GameObject tarObj, List<GameObject> parentPrefabList, bool bCheckDup)
	{
		if (parentPrefabList.Contains(tarObj))
		{
			if (bCheckDup)
			{
				string text = string.Empty;
				for (int i = 0; i < parentPrefabList.Count; i++)
				{
					text = text + parentPrefabList[i].name + "/";
				}
				return null;
			}
			return null;
		}
		parentPrefabList.Add(tarObj);
		Texture[] result = PreloadTexture(tarObj, parentPrefabList);
		parentPrefabList.Remove(tarObj);
		return result;
	}

	protected void AddRuntimeMaterial(Material addMaterial)
	{
		if (m_RuntimeMaterials == null)
		{
			m_RuntimeMaterials = new List<Material>();
		}
		if (!m_RuntimeMaterials.Contains(addMaterial))
		{
			m_RuntimeMaterials.Add(addMaterial);
		}
	}

	public static void AdjustSpeedRuntime(GameObject target, float fSpeedRate)
	{
		NcEffectBehaviour[] componentsInChildren = target.GetComponentsInChildren<NcEffectBehaviour>(true);
		NcEffectBehaviour[] array = componentsInChildren;
		NcEffectBehaviour[] array2 = array;
		foreach (NcEffectBehaviour ncEffectBehaviour in array2)
		{
			ncEffectBehaviour.OnUpdateEffectSpeed(fSpeedRate, true);
		}
	}

	public static string GetMaterialColorName(Material mat)
	{
		string[] array = new string[3] { "_Color", "_TintColor", "_EmisColor" };
		if (mat != null)
		{
			string[] array2 = array;
			string[] array3 = array2;
			foreach (string text in array3)
			{
				if (mat.HasProperty(text))
				{
					return text;
				}
			}
		}
		return null;
	}

	protected void DisableEmit()
	{
		NcParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<NcParticleSystem>(true);
		NcParticleSystem[] array = componentsInChildren;
		NcParticleSystem[] array2 = array;
		foreach (NcParticleSystem ncParticleSystem in array2)
		{
			if (ncParticleSystem != null)
			{
				ncParticleSystem.SetDisableEmit();
			}
		}
		NcAttachPrefab[] componentsInChildren2 = gameObject.GetComponentsInChildren<NcAttachPrefab>(true);
		NcAttachPrefab[] array3 = componentsInChildren2;
		NcAttachPrefab[] array4 = array3;
		foreach (NcAttachPrefab ncAttachPrefab in array4)
		{
			if (ncAttachPrefab != null)
			{
				ncAttachPrefab.enabled = false;
			}
		}
		ParticleSystem[] componentsInChildren3 = gameObject.GetComponentsInChildren<ParticleSystem>(true);
		ParticleSystem[] array5 = componentsInChildren3;
		ParticleSystem[] array6 = array5;
		foreach (ParticleSystem particleSystem in array6)
		{
			if (particleSystem != null)
			{
				particleSystem.enableEmission = false;
			}
		}
		ParticleEmitter[] componentsInChildren4 = gameObject.GetComponentsInChildren<ParticleEmitter>(true);
		ParticleEmitter[] array7 = componentsInChildren4;
		ParticleEmitter[] array8 = array7;
		foreach (ParticleEmitter particleEmitter in array8)
		{
			if (particleEmitter != null)
			{
				particleEmitter.emit = false;
			}
		}
	}

	public static bool IsSafe()
	{
		return !m_bShuttingDown;
	}

	protected GameObject CreateEditorGameObject(GameObject srcGameObj)
	{
		return srcGameObj;
	}

	public GameObject CreateGameObject(string name)
	{
		if (!IsSafe())
		{
			return null;
		}
		return CreateEditorGameObject(new GameObject(name));
	}

	public GameObject CreateGameObject(GameObject original)
	{
		if (!IsSafe())
		{
			return null;
		}
		return CreateEditorGameObject(Object.Instantiate(original));
	}

	public GameObject CreateGameObject(GameObject prefabObj, Vector3 position, Quaternion rotation)
	{
		if (!IsSafe())
		{
			return null;
		}
		return CreateEditorGameObject(Object.Instantiate(prefabObj, position, rotation));
	}

	public GameObject CreateGameObject(GameObject parentObj, GameObject prefabObj)
	{
		if (!IsSafe())
		{
			return null;
		}
		GameObject gameObject = CreateGameObject(prefabObj);
		if (parentObj != null)
		{
			ChangeParent(parentObj.transform, gameObject.transform, true, null);
		}
		return gameObject;
	}

	public GameObject CreateGameObject(GameObject parentObj, Transform parentTrans, GameObject prefabObj)
	{
		if (!IsSafe())
		{
			return null;
		}
		GameObject gameObject = CreateGameObject(prefabObj);
		if (parentObj != null)
		{
			ChangeParent(parentObj.transform, gameObject.transform, true, parentTrans);
		}
		return gameObject;
	}

	protected void ChangeParent(Transform newParent, Transform child, bool bKeepingLocalTransform, Transform addTransform)
	{
		NcTransformTool ncTransformTool = null;
		if (bKeepingLocalTransform)
		{
			ncTransformTool = new NcTransformTool(child.transform);
			if (addTransform != null)
			{
				ncTransformTool.AddTransform(addTransform);
			}
		}
		child.parent = newParent;
		if (bKeepingLocalTransform)
		{
			ncTransformTool.CopyToLocalTransform(child.transform);
		}
		if (bKeepingLocalTransform)
		{
			NcBillboard[] componentsInChildren = child.GetComponentsInChildren<NcBillboard>();
			NcBillboard[] array = componentsInChildren;
			NcBillboard[] array2 = array;
			foreach (NcBillboard ncBillboard in array2)
			{
				ncBillboard.UpdateBillboard();
			}
		}
	}

	protected void UpdateMeshColors(Color color)
	{
		if (m_MeshFilter == null)
		{
			m_MeshFilter = (MeshFilter)gameObject.GetComponent(typeof(MeshFilter));
		}
		if (!(m_MeshFilter == null) && !(m_MeshFilter.sharedMesh == null) && !(m_MeshFilter.mesh == null))
		{
			Color[] array = new Color[m_MeshFilter.mesh.vertexCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = color;
			}
			m_MeshFilter.mesh.colors = array;
		}
	}

	protected virtual void OnDestroy()
	{
		if (m_RuntimeMaterials == null)
		{
			return;
		}
		foreach (Material runtimeMaterial in m_RuntimeMaterials)
		{
			Object.Destroy(runtimeMaterial);
		}
		m_RuntimeMaterials = null;
	}

	public void OnApplicationQuit()
	{
		m_bShuttingDown = true;
	}

	public virtual void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
	}

	public virtual void OnUpdateToolData()
	{
	}
}
