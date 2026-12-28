using System;
using UnityEngine;

// Lo que cambia en cada año. Cuarto es el juego tal como esta armado en el Inspector;
// los demas suman o restan sobre eso, asi si cambias un valor en Juego o en el profesor se mueven todos.
[Serializable]
public class NivelDeDificultad
{
	public Anio anio;

	[Tooltip("Golpes que se suman o restan a los de Juego")]
	public int golpes;

	[Tooltip("Pilas que se suman o restan a las de Reparto")]
	public int pilas;

	[Tooltip("Cuanto descansa el profesor despues de perderte, y cuanto tarda en acercarse si no te encuentra (1 = lo normal)")]
	public float descanso = 1f;

	[Tooltip("Que tan rapido patrulla (1 = lo normal)")]
	public float patrulla = 1f;

	[Tooltip("Que tan rapido te persigue (1 = lo normal). Con mas de 1.15 no se lo puede dejar atras")]
	public float persecucion = 1f;

	[Tooltip("Avisa en que cuarto esta el ultimo libro")]
	public bool pista = true;

	[Tooltip("El cuaderno anota los candados y las cosas sueltas")]
	public bool anotaCandados = true;

	[Tooltip("Se pueden copiar las laminas en el cuaderno")]
	public bool copiaLaminas = true;

	[Tooltip("Cuantas veces te podes esconder antes de que empiece a revisar los armarios (0 = nunca revisa)")]
	public int escondidas;

	[Tooltip("Baldosas flojas en los pasillos: si las pisas, hacen ruido")]
	public int baldosas;
}

// Aplica la dificultad elegida en el menu, antes de que arranque todo lo demas.
[DefaultExecutionOrder(-200)]
public class Dificultad : MonoBehaviour
{
	public static NivelDeDificultad Actual { get; private set; }

	public Juego juego;

	public Reparto reparto;

	public IAVidaSeguir profesor;

	public BaldosasFlojas baldosas;

	public NivelDeDificultad[] niveles =
	{
		new NivelDeDificultad { anio = Anio.Primero, golpes = 1, pilas = 2, descanso = 1.35f, escondidas = 0, baldosas = 0 },
		new NivelDeDificultad { anio = Anio.Cuarto, golpes = 0, pilas = 0, descanso = 1f, escondidas = 3, baldosas = 0 },
		new NivelDeDificultad { anio = Anio.Septimo, golpes = -1, pilas = -2, descanso = 0.45f, patrulla = 1.3f, persecucion = 1.03f, pista = false, anotaCandados = false, escondidas = 2, baldosas = 10 },
		new NivelDeDificultad { anio = Anio.Mesa, golpes = -2, pilas = -3, descanso = 0.25f, patrulla = 1.5f, persecucion = 1.06f, pista = false, anotaCandados = false, copiaLaminas = false, escondidas = 1, baldosas = 20 }
	};

	private void Awake()
	{
		Actual = niveles[1];
		foreach (NivelDeDificultad n in niveles)
		{
			if (n.anio == Progreso.Elegido)
			{
				Actual = n;
			}
		}
		juego.golpesParaPerder = Mathf.Max(1, juego.golpesParaPerder + Actual.golpes);
		reparto.pilas = Mathf.Max(0, reparto.pilas + Actual.pilas);
		if (!Actual.pista)
		{
			reparto.pistaCuandoQuedan = 0;
		}
		profesor.tregua *= Actual.descanso;
		profesor.treguaEncerrado *= Actual.descanso;
		profesor.paciencia *= Actual.descanso;
		profesor.alejarse *= Actual.descanso;
		profesor.velocidadPatrulla *= Actual.patrulla;
		profesor.velocidadPersecucion *= Actual.persecucion;
		profesor.escondidasParaAprender = Actual.escondidas;
		baldosas.cuantas = Actual.baldosas;
	}

	private void OnDestroy()
	{
		Actual = null;
	}

	// Si no hay ninguna dificultad en la escena, el cuaderno anota todo.
	public static bool AnotaCandados
	{
		get { return Actual == null || Actual.anotaCandados; }
	}

	public static bool CopiaLaminas
	{
		get { return Actual == null || Actual.copiaLaminas; }
	}
}
