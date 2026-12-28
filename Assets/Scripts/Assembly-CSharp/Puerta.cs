using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Puerta de una o dos hojas. El objeto tiene una zona invisible (trigger) y las hojas giran adentro.
public class Puerta : MonoBehaviour
{
	[Tooltip("Las hojas que giran. Cada una gira alrededor de su propio centro (la bisagra)")]
	public Transform[] hojas;

	[Tooltip("Cuantos grados se abre cada hoja")]
	public float[] angulos;

	[Tooltip("Grados por segundo")]
	public float velocidad = 220f;

	[Tooltip("Cerrada con llave: no la abre ni el jugador ni el profesor")]
	public bool trabada;

	[Tooltip("Si se abre con una de las cuatro llaves, cual. Ninguna = no hace falta llave")]
	public TipoDeLlave llave;

	[Tooltip("El candado que se ve mientras esta cerrada")]
	public GameObject candado;

	public bool abrir;

	// Puerta que el jugador tiene al lado, o null si no hay ninguna.
	public static Puerta Cercana { get; private set; }

	private static readonly List<Puerta> alLado = new List<Puerta>();

	private Quaternion[] cerradas;
	private Collider[] chapas;
	private CharacterController jugador;
	private Collider zona;

	private void Start()
	{
		cerradas = new Quaternion[hojas.Length];
		chapas = new Collider[hojas.Length];
		for (int i = 0; i < hojas.Length; i++)
		{
			cerradas[i] = hojas[i].localRotation;
			chapas[i] = hojas[i].GetComponent<Collider>();
		}
		jugador = FindFirstObjectByType<CharacterController>();
		zona = GetComponent<Collider>();
		if (llave != TipoDeLlave.Ninguna)
		{
			trabada = !Llavero.Abierta(llave);
		}
		MostrarCandado();
	}

	// La abre la llave de su zona (ver Llavero).
	public void Destrabar()
	{
		trabada = false;
		MostrarCandado();
	}

	private void MostrarCandado()
	{
		if (candado != null)
		{
			candado.SetActive(trabada);
		}
		// Mientras esta cerrada con llave el profesor tampoco pasa por aca.
		NavMeshObstacle tapa = GetComponent<NavMeshObstacle>();
		if (tapa != null)
		{
			tapa.enabled = trabada;
		}
	}

	private void OnDisable()
	{
		Alejar();
	}

	private void Update()
	{
		// Al meterse en un armario el jugador desaparece de la zona sin avisar.
		if (alLado.Contains(this) && (!jugador.enabled || !zona.bounds.Intersects(jugador.bounds)))
		{
			Alejar();
		}
		for (int i = 0; i < hojas.Length; i++)
		{
			Quaternion quiere = abrir ? cerradas[i] * Quaternion.Euler(0f, angulos[i], 0f) : cerradas[i];
			bool moviendo = Quaternion.Angle(hojas[i].localRotation, quiere) > 0.1f;
			if (moviendo)
			{
				hojas[i].localRotation = Quaternion.RotateTowards(hojas[i].localRotation, quiere, velocidad * Time.deltaTime);
			}
			// Mientras gira no empuja, y no se pone dura hasta que el jugador se corre:
			// asi nunca te deja atrapado contra una pared.
			if (chapas[i] != null)
			{
				chapas[i].isTrigger = moviendo || (chapas[i].isTrigger && TocaAlJugador(chapas[i]));
			}
		}
	}

	private bool TocaAlJugador(Collider chapa)
	{
		if (jugador == null || !jugador.enabled)
		{
			return false;
		}
		Bounds cuerpo = jugador.bounds;
		Vector3 centro = cuerpo.center;
		Vector3 cerca = chapa.ClosestPoint(centro);
		cerca.y = centro.y;
		return Vector3.Distance(cerca, centro) < cuerpo.extents.x + 0.6f;
	}

	public void Alternar()
	{
		Cambiar(!abrir);
	}

	public void Abrir()
	{
		Cambiar(true);
	}

	private void Cambiar(bool abierto)
	{
		if (trabada || abrir == abierto)
		{
			return;
		}
		abrir = abierto;
		SonidosJuego s = SonidosJuego.Actual;
		if (s != null)
		{
			SonidosJuego.TocarEn(abrir ? s.abrirPuerta : s.cerrarPuerta, transform.position + Vector3.up * 14f, 0.9f, 420f);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !alLado.Contains(this))
		{
			alLado.Add(this);
			Cercana = this;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Alejar();
		}
	}

	private void Alejar()
	{
		alLado.Remove(this);
		Cercana = alLado.Count > 0 ? alLado[alLado.Count - 1] : null;
	}
}
