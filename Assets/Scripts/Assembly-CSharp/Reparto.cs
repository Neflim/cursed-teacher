using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Al empezar la partida reparte los libros y las pilas en lugares al azar,
// y pone al profesor en cualquier parte lejos del jugador.
public class Reparto : MonoBehaviour
{
	public static Reparto Actual { get; private set; }

	[Header("Que se reparte")]
	[Tooltip("Hay justo los libros que hacen falta: se calcula con las horas para ganar (Juego) y las horas por libro (Player)")]
	public GameObject libro;

	public GameObject pila;

	public int pilas = 7;

	[Tooltip("Cuando quedan estos libros, avisa en que cuarto estan (0 = nunca)")]
	public int pistaCuandoQuedan = 1;

	[Tooltip("Las piezas del otro final")]
	public Cortadora cortadora;

	[Header("El profesor")]
	public NavMeshAgent profesor;

	public PlayerController jugador;

	[Tooltip("Distancia minima al jugador cuando arranca la partida (12.8 = un metro)")]
	public float lejos = 700f;

	// Los libros que todavia no se agarraron y donde estan.
	private readonly Dictionary<GameObject, LugarEscondido> puestos = new Dictionary<GameObject, LugarEscondido>();

	private LugarEscondido[] todos;

	// Cuantos libros habia al empezar y cuantos quedan sin agarrar.
	public int Total { get; private set; }

	public int Quedan
	{
		get { return puestos.Count; }
	}

	private void Awake()
	{
		Actual = this;
		todos = FindObjectsByType<LugarEscondido>(FindObjectsSortMode.None);
		List<LugarEscondido> libres = new List<LugarEscondido>(todos);
		Mezclar(libres);
		Total = Mathf.CeilToInt(jugador.juego.horasParaGanar / jugador.horasPorLibro);
		Poner(libro, ZonasDeLibros(Total), libres, true);
		Poner(pila, ZonasDePilas(pilas), libres, false);
		if (cortadora != null)
		{
			cortadora.Repartir(libres);
		}
	}

	private void OnDestroy()
	{
		if (Actual == this)
		{
			Actual = null;
		}
	}

	private void Start()
	{
		NavMeshPath camino = new NavMeshPath();
		for (int i = 0; i < 60 && todos.Length > 0; i++)
		{
			LugarEscondido cual = todos[Random.Range(0, todos.Length)];
			Vector3 lugar = cual.transform.position;
			NavMeshHit piso;
			if (cual.zona == TipoDeLlave.Ninguna && Vector3.Distance(lugar, jugador.transform.position) >= lejos
				&& NavMesh.SamplePosition(lugar, out piso, 25f, NavMesh.AllAreas)
				&& NavMesh.CalculatePath(piso.position, jugador.transform.position + Vector3.down * 10f, NavMesh.AllAreas, camino)
				&& camino.status == NavMeshPathStatus.PathComplete)
			{
				profesor.Warp(piso.position);
				return;
			}
		}
	}

	private static readonly TipoDeLlave[] cerradas = { TipoDeLlave.Biblioteca, TipoDeLlave.Porteria, TipoDeLlave.Administracion };

	// Cada zona cerrada tiene algo, asi todas las llaves sirven. El resto va mitad en la escuela y mitad en los talleres.
	private static List<TipoDeLlave> ZonasDeLibros(int cantidad)
	{
		List<TipoDeLlave> l = new List<TipoDeLlave>();
		foreach (TipoDeLlave z in cerradas)
		{
			if (l.Count < cantidad)
			{
				l.Add(z);
			}
		}
		for (int i = 0; l.Count < cantidad; i++)
		{
			l.Add(i % 2 == 0 ? TipoDeLlave.Patio : TipoDeLlave.Ninguna);
		}
		return l;
	}

	// Las pilas: tres en la parte abierta, que es la mas oscura, y el resto repartidas.
	private static List<TipoDeLlave> ZonasDePilas(int cantidad)
	{
		List<TipoDeLlave> l = new List<TipoDeLlave>();
		int primera = Random.Range(0, cerradas.Length);
		for (int i = 0; i < cantidad; i++)
		{
			int k = i % 7;
			l.Add(k < 3 ? TipoDeLlave.Ninguna : k < 5 ? TipoDeLlave.Patio : cerradas[(primera + k) % cerradas.Length]);
		}
		return l;
	}

	// Pone cada cosa en su zona, sin repetir cuarto mientras se pueda.
	private void Poner(GameObject modelo, List<TipoDeLlave> zonas, List<LugarEscondido> libres, bool esLibro)
	{
		HashSet<string> usados = new HashSet<string>();
		for (int i = 0; i < zonas.Count && libres.Count > 0; i++)
		{
			LugarEscondido lugar = Elegir(libres, zonas[i], usados, i % 4 < 2);
			libres.Remove(lugar);
			usados.Add(lugar.cuarto);
			GameObject g = Instantiate(modelo, lugar.transform.position, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
			g.name = modelo.name + " " + (i + 1);
			g.SetActive(true);
			if (esLibro)
			{
				puestos[g] = lugar;
			}
		}
	}

	// En la parte abierta reparte la mitad en cada piso.
	private LugarEscondido Elegir(List<LugarEscondido> libres, TipoDeLlave zona, HashSet<string> usados, bool arriba)
	{
		LugarEscondido mejor = null;
		int puntos = -1;
		foreach (LugarEscondido l in libres)
		{
			int p = (l.zona == zona ? 4 : 0) + (usados.Contains(l.cuarto) ? 0 : 2) + (l.sector == LugarEscondido.Sector.PrimerPiso == arriba ? 1 : 0);
			if (p > puntos)
			{
				puntos = p;
				mejor = l;
			}
		}
		return mejor;
	}

	// Lo avisa el jugador al agarrar un libro. Como hay justo los necesarios, al final ayuda a encontrar los que faltan.
	public void SeAgarro(GameObject cual)
	{
		puestos.Remove(cual);
		if (puestos.Count == 0 || puestos.Count > pistaCuandoQuedan)
		{
			HudJuego.Pista("", "");
			return;
		}
		List<string> es = new List<string>(), en = new List<string>();
		foreach (LugarEscondido l in puestos.Values)
		{
			es.Add(l.cuarto);
			en.Add(l.cuartoIngles);
		}
		bool uno = puestos.Count == 1;
		HudJuego.Pista((uno ? "Queda 1 libro: " : "Quedan " + puestos.Count + " libros: ") + string.Join(" y ", es),
			(uno ? "1 book left: " : puestos.Count + " books left: ") + string.Join(" and ", en));
	}

	private static void Mezclar(List<LugarEscondido> l)
	{
		for (int i = l.Count - 1; i > 0; i--)
		{
			int j = Random.Range(0, i + 1);
			LugarEscondido a = l[i];
			l[i] = l[j];
			l[j] = a;
		}
	}
}
