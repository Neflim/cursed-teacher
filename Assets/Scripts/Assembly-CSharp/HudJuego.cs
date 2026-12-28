using UnityEngine;
using UnityEngine.UI;

// Dibuja lo que se ve en pantalla durante la partida: horas, bateria, aire, llaves y mensajes.
// Los golpes no se muestran: se notan en el cuerpo (ver Heridas).
public class HudJuego : MonoBehaviour
{
	public Juego juego;

	public Lintern linterna;

	public PlayerController jugador;

	[Header("Horas (abajo a la izquierda)")]
	public CanvasGroup grupoHoras;

	public Text textoHoras;

	public Image iconoLibro;

	[Header("Bateria (abajo a la derecha)")]
	public CanvasGroup grupoBateria;

	public Image contorno;

	public Image[] segmentos;

	[Header("Aire para correr (abajo en el medio)")]
	public CanvasGroup grupoAire;

	public RectTransform barraAire;

	[Header("Llaves (arriba de las horas)")]
	[Tooltip("En orden: patio, biblioteca, porteria, administracion")]
	public Image[] llaves;

	[Header("Mensajes")]
	public CanvasGroup grupoMensaje;

	public Text textoMensaje;

	[Tooltip("Donde estan los ultimos libros (arriba a la izquierda)")]
	public Text textoPista;

	[Header("Golpe y final")]
	public Image bordeRojo;

	[Tooltip("Imagen negra que tapa todo al terminar")]
	public Image fundido;

	[Header("Aspecto")]
	public Color normal = new Color(0.93f, 0.91f, 0.85f);

	public Color alerta = new Color(0.88f, 0.22f, 0.17f);

	public Color ganancia = new Color(0.62f, 0.85f, 0.45f);

	[Tooltip("Transparencia cuando no cambia nada")]
	public float reposo = 0.45f;

	private static HudJuego actual;

	private float horasAntes;
	private int golpesAntes;
	private float bateriaAntes;
	private float verHoras = 4f;
	private float verBateria = 4f;
	private float verMensaje;
	private float golpe;
	private float subida;
	private float anchoAire;
	private Image rellenoAire;

	private void Awake()
	{
		actual = this;
		anchoAire = barraAire.sizeDelta.x;
		rellenoAire = barraAire.GetComponent<Image>();
		grupoMensaje.alpha = 0f;
		grupoAire.alpha = 0f;
	}

	private void Start()
	{
		horasAntes = juego.horas;
		bateriaAntes = linterna.Battery;
	}

	private void OnDestroy()
	{
		if (actual == this)
		{
			actual = null;
		}
	}

	// Cartel grande en el medio de la pantalla durante unos segundos.
	public static void Mensaje(string espanol, string ingles, float segundos)
	{
		if (actual != null)
		{
			actual.textoMensaje.text = Ajustes.Ingles ? ingles : espanol;
			actual.verMensaje = segundos;
		}
	}

	// Texto chico que queda fijo: en que cuartos estan los ultimos libros.
	public static void Pista(string espanol, string ingles)
	{
		if (actual == null || actual.textoPista == null)
		{
			return;
		}
		string texto = Ajustes.Ingles ? ingles : espanol;
		actual.textoPista.text = texto;
		if (texto != "")
		{
			Mensaje(espanol, ingles, 6f);
		}
	}

	private void Update()
	{
		if (Pausa.GameIsPaused)
		{
			return;
		}
		float dt = Time.deltaTime;
		MostrarGolpe(dt);
		MostrarHoras(dt);
		MostrarBateria(dt);
		MostrarAire(dt);
		MostrarLlaves();
		verMensaje -= dt;
		grupoMensaje.alpha = Mathf.MoveTowards(grupoMensaje.alpha, verMensaje > 0f ? 1f : 0f, dt * 2.5f);
		Color negro = fundido.color;
		negro.a = Mathf.MoveTowards(negro.a, juego.Termino ? 1f : 0f, dt * 1.3f);
		fundido.color = negro;
	}

	// Destello rojo en el momento del golpe.
	private void MostrarGolpe(float dt)
	{
		if (juego.Golpes != golpesAntes)
		{
			golpesAntes = juego.Golpes;
			golpe = 1f;
		}
		golpe = Mathf.MoveTowards(golpe, 0f, dt * 0.7f);
		Color borde = bordeRojo.color;
		borde.a = golpe * (0.6f + 0.2f * Mathf.Sin(Time.time * 9f));
		bordeRojo.color = borde;
	}

	private void MostrarHoras(float dt)
	{
		if (juego.horas > horasAntes)
		{
			subida = 1f;
			verHoras = 4f;
		}
		horasAntes = juego.horas;
		subida = Mathf.MoveTowards(subida, 0f, dt * 0.7f);
		verHoras -= dt;

		textoHoras.text = Mathf.FloorToInt(juego.horas) + " / " + juego.horasParaGanar.ToString("0");
		Color color = juego.Escapando ? ganancia : Color.Lerp(normal, ganancia, subida);
		textoHoras.color = color;
		iconoLibro.color = color;
		Desvanecer(grupoHoras, verHoras > 0f || juego.Escapando, dt);
	}

	private void MostrarBateria(float dt)
	{
		if (linterna.Prendida || linterna.Rechazo > 0f || Mathf.Abs(linterna.Battery - bateriaAntes) > 5f)
		{
			verBateria = 3f;
		}
		bateriaAntes = linterna.Battery;
		verBateria -= dt;

		float porSegmento = 100f / segmentos.Length;
		bool poca = linterna.Battery < 20f;
		// Sin pilas muestra la reserva: media barrita que se vacia en unos segundos.
		float carga = linterna.Agotada ? linterna.Reserva / linterna.segundosDeReserva * porSegmento * 0.6f : linterna.Battery;
		float titila = poca ? 0.65f + 0.35f * Mathf.Sin(Time.time * 7f) : 1f;
		for (int i = 0; i < segmentos.Length; i++)
		{
			// Cada barra se va apagando de a poco antes de desaparecer.
			float lleno = Mathf.Clamp01((carga - i * porSegmento) / porSegmento);
			Color c = poca ? alerta : normal;
			c.a = Mathf.Lerp(0.1f, 1f, lleno) * titila;
			segmentos[i].color = c;
		}
		contorno.color = poca || linterna.Rechazo > 0f ? alerta : normal;
		Desvanecer(grupoBateria, verBateria > 0f || poca, dt);
	}

	// La barra de aire aparece solo cuando corriste.
	private void MostrarAire(float dt)
	{
		barraAire.sizeDelta = new Vector2(anchoAire * jugador.Aire, barraAire.sizeDelta.y);
		rellenoAire.color = jugador.Agotado ? alerta : normal;
		grupoAire.alpha = Mathf.MoveTowards(grupoAire.alpha, jugador.Aire < 0.995f ? 1f : 0f, dt * 3f);
	}

	// Las llaves que todavia no usaste. Las que faltan no se muestran.
	private void MostrarLlaves()
	{
		for (int i = 0; i < llaves.Length; i++)
		{
			TipoDeLlave t = (TipoDeLlave)(i + 1);
			llaves[i].enabled = Llavero.Tiene(t) && !Llavero.Abierta(t);
			llaves[i].color = Llavero.Tono(t);
		}
	}

	private void Desvanecer(CanvasGroup grupo, bool visible, float dt)
	{
		grupo.alpha = Mathf.MoveTowards(grupo.alpha, visible ? 1f : reposo, dt * (visible ? 6f : 0.8f));
	}
}
