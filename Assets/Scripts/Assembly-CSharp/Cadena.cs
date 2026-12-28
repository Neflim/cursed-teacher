using UnityEngine;

// La cadena que cierra la entrada. Con la cortadora se puede cortar y salir sin las horas (el otro final).
// Hay que mantener la E varios segundos, y hace mucho ruido.
[RequireComponent(typeof(Collider))]
public class Cadena : MonoBehaviour, IUsable
{
	public Puerta puerta;

	public IAVidaSeguir profesor;

	[Tooltip("La cortadora puesta en la cadena. Se ve mientras corta")]
	public Transform cortadora;

	[Tooltip("Los dos brazos de la cortadora: se abren y se cierran")]
	public Transform[] brazos;

	[Tooltip("Segundos que hay que mantener la E")]
	public float segundos = 7f;

	[Tooltip("Cada cuanto suena un golpe de la cortadora")]
	public float cadaGolpe = 1.15f;

	public bool Cortada { get; private set; }

	// De 0 a 1. No se pierde si el jugador suelta la E.
	public float Hecho { get; private set; }

	private PlayerController jugador;
	private bool cortando;
	private float proximoRuido;

	private void Start()
	{
		cortadora.gameObject.SetActive(false);
		Juego.Actual.AlSonarTimbre += Soltar;
	}

	private void OnDestroy()
	{
		if (Juego.Actual != null)
		{
			Juego.Actual.AlSonarTimbre -= Soltar;
		}
	}

	// Al sonar el timbre se abren las salidas: la cadena ya no hace falta.
	private void Soltar()
	{
		cortando = false;
		gameObject.SetActive(false);
	}

	public string Aviso(bool ingles)
	{
		if (!Cortadora.Actual.Armada)
		{
			return ingles ? "E: check the chain" : "E: mirar la cadena";
		}
		if (cortando)
		{
			int n = Mathf.FloorToInt(Hecho * 10f);
			return (ingles ? "Cutting " : "Cortando ") + new string('■', n) + new string('□', 10 - n);
		}
		return ingles ? "Hold E: cut the chain" : "Mantené E: cortar la cadena";
	}

	public void Usar(PlayerController quien)
	{
		Cortadora.Actual.VioCadena = true;
		if (!Cortadora.Actual.Armada)
		{
			SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.cadena : null, 0.7f);
			HudJuego.Mensaje("Una cadena gruesa. Sin algo para cortarla, no se abre hasta juntar las horas", "A thick chain. Without something to cut it, this stays shut until I have the hours", 5f);
			return;
		}
		jugador = quien;
		cortando = true;
		proximoRuido = 0f;
	}

	private void Update()
	{
		if (!cortando || Pausa.GameIsPaused)
		{
			return;
		}
		// Se corta si suelta la tecla, se aleja o le pegan.
		Vector3 hacia = transform.position - jugador.transform.position;
		hacia.y = 0f;
		if (!Input.GetKey(KeyCode.E) || hacia.magnitude > 45f || profesor.Pensando || Juego.Actual.Termino)
		{
			Parar();
			return;
		}
		Avanzar(Time.deltaTime);
	}

	public void Parar()
	{
		cortando = false;
		cortadora.gameObject.SetActive(false);
	}

	public void Avanzar(float tiempo)
	{
		Hecho = Mathf.Min(1f, Hecho + tiempo / segundos);
		cortadora.gameObject.SetActive(true);
		float abre = 17f * Mathf.Abs(Mathf.Cos(Hecho * segundos / cadaGolpe * Mathf.PI));
		brazos[0].localRotation = Quaternion.Euler(0f, 0f, abre);
		brazos[1].localRotation = Quaternion.Euler(0f, 0f, -abre);
		if (Time.time >= proximoRuido)
		{
			proximoRuido = Time.time + cadaGolpe;
			SonidosJuego.TocarEn(SonidosJuego.Actual != null ? SonidosJuego.Actual.corte : null, transform.position, 1f, 500f);
			profesor.Escuchar(jugador != null ? jugador.transform.position : transform.position);
		}
		if (Hecho >= 1f)
		{
			Cortar();
		}
	}

	private void Cortar()
	{
		Cortada = true;
		cortando = false;
		puerta.Destrabar();
		puerta.Abrir();
		SonidosJuego.TocarEn(SonidosJuego.Actual != null ? SonidosJuego.Actual.cadenaCae : null, transform.position, 1f, 600f);
		HudJuego.Mensaje("¡Se cortó! Salí antes de que llegue", "It broke! Get out before he gets here", 5f);
		gameObject.SetActive(false);
	}
}
