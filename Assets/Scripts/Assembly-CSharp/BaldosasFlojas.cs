using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Baldosas flojas en los pasillos (solo en los años dificiles). Se ven un poco mas oscuras y torcidas:
// si las pisas hacen ruido y el profesor va a mirar. Siempre queda lugar para pasar por al lado.
public class BaldosasFlojas : MonoBehaviour
{
	[Tooltip("Lo decide la dificultad")]
	public int cuantas;

	public GameObject modelo;

	public PlayerController jugador;

	public IAVidaSeguir profesor;

	[Tooltip("Hasta donde escucha el ruido el profesor (12.8 = un metro)")]
	public float alcance = 420f;

	[Tooltip("Mitad del lado de la baldosa")]
	public float medio = 5.4f;

	public readonly List<Transform> Puestas = new List<Transform>();

	private Transform pisada;

	private void Start()
	{
		LugarEscondido[] lugares = FindObjectsByType<LugarEscondido>(FindObjectsSortMode.None);
		Puerta[] puertas = FindObjectsByType<Puerta>(FindObjectsSortMode.None);
		NavMeshPath camino = new NavMeshPath();
		// Busca puntos en los caminos entre un cuarto y otro: ahi es donde se pasa.
		for (int i = 0; i < 900 && Puestas.Count < cuantas && lugares.Length > 1; i++)
		{
			NavMeshHit a, b;
			if (!NavMesh.SamplePosition(lugares[Random.Range(0, lugares.Length)].transform.position, out a, 25f, NavMesh.AllAreas)
				|| !NavMesh.SamplePosition(lugares[Random.Range(0, lugares.Length)].transform.position, out b, 25f, NavMesh.AllAreas)
				|| !NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino) || camino.corners.Length < 2)
			{
				continue;
			}
			int tramo = Random.Range(0, camino.corners.Length - 1);
			Vector3 lugar = Vector3.Lerp(camino.corners[tramo], camino.corners[tramo + 1], Random.value);
			if (Sirve(ref lugar, puertas))
			{
				GameObject g = Instantiate(modelo, lugar + Vector3.up * 0.12f, Quaternion.Euler(Random.Range(-1.3f, 1.3f), Random.Range(-4f, 4f), Random.Range(-1.3f, 1.3f)), transform);
				g.name = "Baldosa floja";
				Puestas.Add(g.transform);
			}
		}
	}

	private bool Sirve(ref Vector3 lugar, Puerta[] puertas)
	{
		NavMeshHit borde;
		if (!NavMesh.FindClosestEdge(lugar, out borde, NavMesh.AllAreas))
		{
			return false;
		}
		// Si quedo contra la pared la corre hacia el medio, para que se pueda esquivar por los dos lados.
		if (borde.distance < 13f)
		{
			Vector3 afuera = lugar - borde.position;
			afuera.y = 0f;
			lugar += (afuera.sqrMagnitude > 0.01f ? afuera.normalized : new Vector3(borde.normal.x, 0f, borde.normal.z)) * (13.5f - borde.distance);
			if (!NavMesh.FindClosestEdge(lugar, out borde, NavMesh.AllAreas) || borde.distance < 13f)
			{
				return false;
			}
		}
		RaycastHit piso;
		if (!Physics.Raycast(lugar + Vector3.up * 8f, Vector3.down, out piso, 14f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || piso.normal.y < 0.99f)
		{
			return false;
		}
		// Solo donde el piso es de mosaico: ni en el patio ni en las escaleras.
		Renderer r = piso.collider.GetComponent<Renderer>();
		if (r == null || r.sharedMaterial == null || !r.sharedMaterial.name.StartsWith("Piso mosaico"))
		{
			return false;
		}
		lugar = piso.point;
		if (Vector3.Distance(lugar, jugador.transform.position) < 110f)
		{
			return false;
		}
		foreach (Transform t in Puestas)
		{
			if (Vector3.Distance(t.position, lugar) < 90f)
			{
				return false;
			}
		}
		foreach (Puerta p in puertas)
		{
			if (Vector3.Distance(p.transform.position, lugar) < 30f)
			{
				return false;
			}
		}
		return true;
	}

	private void Update()
	{
		if (Puestas.Count == 0 || Pausa.GameIsPaused || jugador.Escondido)
		{
			return;
		}
		Vector3 yo = jugador.transform.position;
		if (pisada != null)
		{
			if (!Encima(pisada, yo, 1.5f))
			{
				pisada = null;
			}
			return;
		}
		if (!jugador.Player.isGrounded)
		{
			// Saltando por arriba no suena.
			return;
		}
		foreach (Transform t in Puestas)
		{
			if (Encima(t, yo, 0f))
			{
				Pisar(t);
				return;
			}
		}
	}

	private bool Encima(Transform t, Vector3 yo, float margen)
	{
		Vector3 d = yo - t.position;
		return Mathf.Abs(d.x) < medio + margen && Mathf.Abs(d.z) < medio + margen && d.y > 0f && d.y < 25f;
	}

	private void Pisar(Transform t)
	{
		pisada = t;
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.baldosa : null, 0.9f);
		profesor.Escuchar(t.position, alcance);
	}
}
