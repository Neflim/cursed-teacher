using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Las reglas de la partida:
// 1) juntar horas (libros verdes) hasta llegar a la meta,
// 2) cuando suena el timbre, escapar por una de las salidas,
// 3) si el profesor te pega varias veces, perdes.
// Tambien se puede salir antes cortando la cadena de la entrada (ver Cadena).
// La dificultad cambia algunos de estos valores (ver Dificultad).
public class Juego : MonoBehaviour
{
	[Header("Horas")]
	[Tooltip("Horas con las que arranca la partida")]
	public float horas = 0f;

	[Tooltip("Al llegar a esta cantidad suena el timbre y se abren las salidas")]
	public float horasParaGanar = 1000f;

	[Header("Golpes")]
	[Tooltip("Cuantos golpes del profesor aguantas (con el ultimo perdes)")]
	public int golpesParaPerder = 3;

	public static Juego Actual { get; private set; }

	// Golpes recibidos hasta ahora.
	public int Golpes { get; private set; }

	// Ya junto las horas: las salidas estan abiertas y el profesor corre siempre.
	public bool Escapando { get; private set; }

	public bool Termino { get; private set; }

	private IAVidaSeguir profesor;

	public event Action AlSonarTimbre;

	public int Faltan
	{
		get { return Mathf.Max(0, Mathf.CeilToInt(horasParaGanar - horas)); }
	}

	private void Awake()
	{
		Actual = this;
		profesor = FindFirstObjectByType<IAVidaSeguir>();
		Boletin.Empezar();
	}

	private void Start()
	{
		HudJuego.Mensaje(Progreso.Nombre(Progreso.Elegido, false) + ". Juntá " + horasParaGanar.ToString("0") + " horas para poder salir", Progreso.Nombre(Progreso.Elegido, true) + ". Collect " + horasParaGanar.ToString("0") + " hours to get out", 6f);
		Invoke("AvisarLuz", 7f);
	}

	private void AvisarLuz()
	{
		if (!Escapando && !Termino)
		{
			HudJuego.Mensaje("Se cortó la luz en toda la escuela", "The power is out in the whole school", 5f);
		}
	}

	private void OnDestroy()
	{
		if (Actual == this)
		{
			Actual = null;
		}
	}

	public void SumarHoras(float cantidad)
	{
		if (Termino)
		{
			return;
		}
		horas += cantidad;
		if (!Escapando && horas >= horasParaGanar)
		{
			SonarTimbre();
		}
	}

	private void SonarTimbre()
	{
		Escapando = true;
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.timbre : null, 0.8f);
		HudJuego.Mensaje("¡Sonó el timbre! Escapá por la entrada o por el fondo de los talleres", "The bell rang! Escape through the entrance or the back of the workshops", 8f);
		Voces.Decir("timbre", 0f, 2);
		if (AlSonarTimbre != null)
		{
			AlSonarTimbre();
		}
	}

	public void RecibirGolpe()
	{
		if (Termino)
		{
			return;
		}
		Golpes++;
		Voces.Decir(Golpes >= golpesParaPerder && Voces.Hay("perder") ? "perder" : "golpe", 0f, 3);
		if (Golpes >= golpesParaPerder)
		{
			Termino = true;
			Cerrar(FinalDePartida.Perdio);
			Invoke("Perder", 1.1f);
		}
	}

	// La llama la salida cuando el jugador cruza la puerta.
	public void Escapar()
	{
		if (Termino || !Escapando)
		{
			return;
		}
		Termino = true;
		Cerrar(FinalDePartida.Escapo);
		Voces.Decir("escapar", 0f, 3);
		Invoke("Ganar", 0.9f);
	}

	// El otro final: salio por la entrada despues de cortar la cadena, sin las horas.
	public void Ratearse()
	{
		if (Termino)
		{
			return;
		}
		Termino = true;
		Cerrar(FinalDePartida.SeRateo);
		Voces.Decir("escapar", 0f, 3);
		Invoke("Ganar", 0.9f);
	}

	// Le pasa al boletin como salio la partida.
	private void Cerrar(FinalDePartida final)
	{
		Reparto r = Reparto.Actual;
		Boletin.Cerrar(final, r.Total - r.Quedan, r.Total, Llavero.Actual.Cuantas, Golpes, profesor.Escondidas, Time.timeSinceLevelLoad);
	}

	private void Perder()
	{
		SceneManager.LoadScene("Perder");
	}

	private void Ganar()
	{
		SceneManager.LoadScene("Ganar");
	}
}
