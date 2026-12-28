using UnityEngine;

// Todos los sonidos de la partida. Los scripts lo llaman con SonidosJuego.Tocar(...).
public class SonidosJuego : MonoBehaviour
{
	public static SonidosJuego Actual { get; private set; }

	[Header("Pasos")]
	public AudioClip[] pasosJugador;

	public AudioClip[] pasosProfesor;

	[Header("Puertas")]
	public AudioClip[] abrirPuerta;

	public AudioClip[] cerrarPuerta;

	[Tooltip("Al querer abrir una salida cerrada con llave")]
	public AudioClip[] trabada;

	public AudioClip[] armario;

	[Tooltip("Al levantar la termica")]
	public AudioClip[] termica;

	[Header("Llaves y acertijos")]
	public AudioClip[] llave;

	public AudioClip[] candado;

	public AudioClip[] tecla;

	public AudioClip[] acierto;

	public AudioClip[] error;

	[Tooltip("Cuando se conecta mal un cable")]
	public AudioClip[] chispazo;

	[Header("Partida")]
	[Tooltip("Suena al juntar todas las horas")]
	public AudioClip[] timbre;

	[Tooltip("Al pisar una baldosa floja")]
	public AudioClip[] baldosa;

	[Header("Cortadora de cadenas")]
	public AudioClip[] pieza;

	public AudioClip[] armar;

	public AudioClip[] cadena;

	public AudioClip[] corte;

	public AudioClip[] cadenaCae;

	[Tooltip("Al quedarse sin aire")]
	public AudioClip[] jadeo;

	[Header("Objetos")]
	public AudioClip[] libro;

	public AudioClip[] pila;

	public AudioClip[] prenderLinterna;

	public AudioClip[] sinBateria;

	[Header("Profesor")]
	public AudioClip[] golpe;

	[Tooltip("Cuando levanta la mano para pegar")]
	public AudioClip[] manotazo;

	public AudioClip[] teVio;

	public AudioClip[] tuboQueFalla;

	private const int Cantidad = 16;

	private readonly AudioSource[] fuentes = new AudioSource[Cantidad];
	private readonly AudioLowPassFilter[] filtros = new AudioLowPassFilter[Cantidad];
	private int siguiente;
	private Transform oido;

	private void Awake()
	{
		Actual = this;
		for (int i = 0; i < Cantidad; i++)
		{
			GameObject g = new GameObject("Sonido " + i);
			g.transform.SetParent(transform, false);
			AudioSource fuente = g.AddComponent<AudioSource>();
			fuente.playOnAwake = false;
			fuente.dopplerLevel = 0f;
			fuente.rolloffMode = AudioRolloffMode.Linear;
			fuentes[i] = fuente;
			filtros[i] = g.AddComponent<AudioLowPassFilter>();
		}
	}

	private void OnDestroy()
	{
		if (Actual == this)
		{
			Actual = null;
		}
	}

	// Sonido en un lugar del mapa. Si hay una pared en el medio se escucha apagado.
	public static void TocarEn(AudioClip[] clips, Vector3 lugar, float volumen, float alcance)
	{
		if (Actual != null)
		{
			Actual.Sonar(clips, lugar, volumen, alcance);
		}
	}

	// Sonido propio del jugador, sin direccion.
	public static void Tocar(AudioClip[] clips, float volumen)
	{
		if (Actual != null)
		{
			Actual.Sonar(clips, null, volumen, 0f);
		}
	}

	private void Sonar(AudioClip[] clips, Vector3? lugar, float volumen, float alcance)
	{
		float general = Ajustes.Efectos ? Ajustes.VolumenEfectos : 0f;
		if (clips == null || clips.Length == 0 || general <= 0f)
		{
			return;
		}
		bool tapado = false;
		if (lugar.HasValue)
		{
			Vector3 desde = Oido().position;
			if (Vector3.Distance(desde, lugar.Value) > alcance)
			{
				return;
			}
			tapado = HayPared(desde, lugar.Value);
		}
		AudioSource fuente = fuentes[siguiente];
		AudioLowPassFilter filtro = filtros[siguiente];
		siguiente = (siguiente + 1) % Cantidad;

		fuente.transform.position = lugar ?? transform.position;
		fuente.spatialBlend = lugar.HasValue ? 1f : 0f;
		fuente.minDistance = 25f;
		fuente.maxDistance = Mathf.Max(alcance, 26f);
		fuente.clip = clips[Random.Range(0, clips.Length)];
		// Una variacion minima evita que suene siempre igual.
		fuente.pitch = Random.Range(0.93f, 1.07f);
		fuente.volume = volumen * general * (tapado ? 0.6f : 1f);
		filtro.cutoffFrequency = tapado ? 900f : 22000f;
		fuente.Play();
	}

	private Transform Oido()
	{
		if (oido == null)
		{
			AudioListener escucha = FindFirstObjectByType<AudioListener>();
			oido = escucha != null ? escucha.transform : transform;
		}
		return oido;
	}

	private static bool HayPared(Vector3 desde, Vector3 hasta)
	{
		Vector3 hacia = hasta - desde;
		foreach (RaycastHit golpe in Physics.RaycastAll(desde, hacia.normalized, hacia.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
		{
			Transform t = golpe.collider.transform;
			// El jugador, el profesor y la puerta que esta sonando no tapan el sonido.
			if (golpe.distance < hacia.magnitude - 12f && t.GetComponentInParent<PlayerController>() == null && t.GetComponentInParent<IAVidaSeguir>() == null)
			{
				return true;
			}
		}
		return false;
	}
}
