using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ventana del menu para elegir la dificultad. Se abre con Jugar.
public class ElegirAnio : MonoBehaviour
{
	public GameObject panel;

	public GameObject opcionesDelMenu;

	public Button botonJugar;

	[Tooltip("En orden: primero, cuarto, septimo y mesa de examen")]
	public Button[] anios;

	[Tooltip("La mejor nota de cada uno, al lado del nombre")]
	public Text[] marcas;

	public Text descripcion;

	private static readonly string[] nombres = { "Primer año", "Cuarto año", "Séptimo año", "Mesa de examen" };

	private static readonly string[] nombresIngles = { "First year", "Fourth year", "Seventh year", "Final exam" };

	private static readonly string[] espanol =
	{
		"Para conocer la escuela. Aguantás 4 golpes, hay más pilas y el profesor te da más respiro.",
		"El juego como fue pensado. Aguantás 3 golpes. Si abusás de los armarios, empieza a revisarlos.",
		"Aguantás 2 golpes y hay menos pilas. Hay baldosas flojas que hacen ruido, nadie te avisa dónde está el último libro y el cuaderno ya no anota los candados.",
		"Un golpe y se terminó. Casi sin pilas, sin cuaderno y con el profesor siempre cerca."
	};

	private static readonly string[] ingles =
	{
		"To get to know the school. You can take 4 hits, there are more batteries and the teacher gives you more room.",
		"The game as intended. You can take 3 hits. Hide in lockers too often and he starts checking them.",
		"You can take 2 hits and there are fewer batteries. Loose tiles make noise, no one tells you where the last book is and the notebook no longer tracks padlocks.",
		"One hit and it's over. Barely any batteries, no notebook, and the teacher is never far."
	};

	private void Start()
	{
		panel.SetActive(false);
	}

	public void Abrir()
	{
		panel.SetActive(true);
		opcionesDelMenu.SetActive(false);
		for (int i = 0; i < anios.Length; i++)
		{
			Anio a = (Anio)i;
			bool abierto = Progreso.Abierto(a);
			anios[i].GetComponent<Text>().text = (Ajustes.Ingles ? nombresIngles : nombres)[i];
			int nota = Progreso.Nota(a);
			marcas[i].text = !abierto ? (Ajustes.Ingles ? "locked" : "cerrada")
				: nota == 0 ? (Ajustes.Ingles ? "not passed yet" : "sin aprobar")
				: (Ajustes.Ingles ? "best grade " : "mejor nota ") + nota + "   " + Progreso.Reloj(Progreso.Tiempo(a));
			marcas[i].color = nota >= Progreso.Aprobado ? new Color(0.62f, 0.85f, 0.45f) : new Color(0.75f, 0.75f, 0.72f);
		}
		anios[(int)Progreso.Elegido].Select();
	}

	public void Cerrar()
	{
		panel.SetActive(false);
		opcionesDelMenu.SetActive(true);
		botonJugar.Select();
	}

	// Lo llaman los cuatro botones.
	public void Elegir(int cual)
	{
		if (!Progreso.Abierto((Anio)cual))
		{
			descripcion.text = Cerrada();
			return;
		}
		Progreso.Elegido = (Anio)cual;
		SceneManager.LoadScene(Ajustes.EscenaJuego);
	}

	private static string Cerrada()
	{
		return Ajustes.Ingles ? "Opens when you pass seventh year with a grade of 7 or more." : "Se abre aprobando séptimo año con 7 o más.";
	}

	private void Update()
	{
		if (!panel.activeSelf)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Cerrar();
			return;
		}
		GameObject elegido = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
		for (int i = 0; i < anios.Length; i++)
		{
			if (elegido == anios[i].gameObject)
			{
				descripcion.text = Progreso.Abierto((Anio)i) ? (Ajustes.Ingles ? ingles[i] : espanol[i]) : Cerrada();
			}
		}
	}
}
