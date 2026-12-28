using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

// Menu "Cursed Teacher > Recalcular caminos del profesor".
// Hay que usarlo si moves paredes, escaleras o muebles, para que el profesor sepa por donde caminar.
public static class Navegacion
{
	private const string Archivo = "Assets/Escuela/CaminosProfesor.asset";

	[MenuItem("Cursed Teacher/Recalcular caminos del profesor")]
	public static void Recalcular()
	{
		List<NavMeshBuildSource> fuentes = new List<NavMeshBuildSource>();
		foreach (MeshRenderer r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
		{
			MeshFilter filtro = r.GetComponent<MeshFilter>();
			if (!r.enabled || filtro == null || filtro.sharedMesh == null || SeMueve(r.transform))
			{
				continue;
			}
			bool combinada = filtro.sharedMesh.name.StartsWith("Combined Mesh");
			fuentes.Add(new NavMeshBuildSource
			{
				shape = NavMeshBuildSourceShape.Mesh,
				sourceObject = combinada ? MallaSuelta(filtro.sharedMesh, r, Matrix4x4.identity) : filtro.sharedMesh,
				transform = combinada ? Matrix4x4.identity : r.transform.localToWorldMatrix,
				area = 0
			});
		}
		NavMeshBuildSettings ajustes = NavMesh.GetSettingsByIndex(0);
		ajustes.agentRadius = 3.2f;
		ajustes.agentHeight = 22f;
		ajustes.agentClimb = 3f;
		ajustes.agentSlope = 45f;
		// Saca los pedacitos sueltos: la tapa de una mesa no es un lugar por donde caminar.
		ajustes.minRegionArea = 450f;
		ajustes.overrideVoxelSize = true;
		ajustes.voxelSize = 0.8f;
		// Toda la escuela, tenga el tamano que tenga.
		Bounds zona = new Bounds();
		foreach (NavMeshBuildSource f in fuentes)
		{
			Bounds b = ((Mesh)f.sourceObject).bounds;
			Vector3 centro = f.transform.MultiplyPoint3x4(b.center);
			if (zona.size == Vector3.zero)
			{
				zona = new Bounds(centro, Vector3.one);
			}
			zona.Encapsulate(new Bounds(centro, Vector3.Scale(b.size, f.transform.lossyScale)));
		}
		zona.SetMinMax(new Vector3(zona.min.x, -20f, zona.min.z), new Vector3(zona.max.x, 180f, zona.max.z));
		NavMeshData datos = NavMeshBuilder.BuildNavMeshData(ajustes, fuentes, zona, Vector3.zero, Quaternion.identity);
		AssetDatabase.DeleteAsset(Archivo);
		AssetDatabase.CreateAsset(datos, Archivo);

		SerializedObject escena = new SerializedObject(UnityEditor.AI.NavMeshBuilder.navMeshSettingsObject);
		escena.FindProperty("m_NavMeshData").objectReferenceValue = datos;
		escena.ApplyModifiedPropertiesWithoutUndo();
		EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
		Debug.Log("Caminos del profesor recalculados con " + fuentes.Count + " objetos. Acordate de guardar la escena.");
	}

	private static bool SeMueve(Transform t)
	{
		return t.GetComponentInParent<Puerta>() != null || t.GetComponentInParent<PlayerController>() != null
			|| t.GetComponentInParent<NavMeshAgent>() != null || t.GetComponentInParent<AnimacionProfesor>() != null
			|| t.GetComponentInParent<Pila>() != null || t.GetComponentInParent<SinCaminos>() != null || t.CompareTag("horas");
	}

	// Saca un objeto de adentro de una malla combinada (asi venian guardados en el juego de 2020).
	public static Mesh MallaSuelta(Mesh origen, MeshRenderer r, Matrix4x4 aLocal)
	{
		Vector3[] v = origen.vertices, n = origen.normals;
		Vector2[] uv = origen.uv;
		Matrix4x4 normales = aLocal.inverse.transpose;
		Dictionary<int, int> nuevo = new Dictionary<int, int>();
		List<Vector3> vs = new List<Vector3>(), ns = new List<Vector3>();
		List<Vector2> us = new List<Vector2>();
		int partes = r.sharedMaterials.Length;
		List<int[]> triangulos = new List<int[]>();
		bool espejo = aLocal.determinant < 0f;
		for (int p = 0; p < partes; p++)
		{
			int[] t = origen.GetTriangles(Mathf.Min(r.subMeshStartIndex + p, origen.subMeshCount - 1));
			for (int i = 0; i < t.Length; i++)
			{
				int k;
				if (!nuevo.TryGetValue(t[i], out k))
				{
					k = vs.Count;
					nuevo[t[i]] = k;
					vs.Add(aLocal.MultiplyPoint3x4(v[t[i]]));
					ns.Add(n.Length > 0 ? normales.MultiplyVector(n[t[i]]).normalized : Vector3.up);
					us.Add(uv.Length > 0 ? uv[t[i]] : Vector2.zero);
				}
				t[i] = k;
			}
			if (espejo)
			{
				for (int i = 0; i < t.Length; i += 3)
				{
					int a = t[i];
					t[i] = t[i + 1];
					t[i + 1] = a;
				}
			}
			triangulos.Add(t);
		}
		Mesh m = new Mesh { name = r.name, vertices = vs.ToArray(), normals = ns.ToArray(), uv = us.ToArray(), subMeshCount = partes };
		for (int p = 0; p < partes; p++)
		{
			m.SetTriangles(triangulos[p], p);
		}
		m.RecalculateBounds();
		m.RecalculateTangents();
		return m;
	}
}
