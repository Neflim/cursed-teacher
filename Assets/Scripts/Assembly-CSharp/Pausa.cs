using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Pausa : MonoBehaviour
{
	public GameObject Panel;

	[Tooltip("Boton que queda elegido al abrir la pausa")]
	public Button primerBoton;

	public static bool GameIsPaused;

	private EventSystem eventos;
	private bool enOpciones;

	private void Start()
	{
		GameIsPaused = false;
		Opciones.SobreLaPartida = false;
		Time.timeScale = 1f;
		eventos = EventSystem.current;
		Panel.SetActive(false);
	}

	private void OnEnable()
	{
		SceneManager.sceneUnloaded += AlCerrarEscena;
	}

	private void OnDisable()
	{
		SceneManager.sceneUnloaded -= AlCerrarEscena;
	}

	private void Update()
	{
		if (enOpciones || PantallaAcertijo.Abierta || PantallaAcertijo.RecienCerrada || !Input.GetKeyDown(KeyCode.Escape))
		{
			return;
		}
		if (GameIsPaused)
		{
			Volver();
		}
		else
		{
			PausaMenu();
		}
	}

	public void Volver()
	{
		Panel.SetActive(false);
		Time.timeScale = 1f;
		GameIsPaused = false;
		Ajustes.AtraparMouse();
	}

	public void PausaMenu()
	{
		Panel.SetActive(true);
		Time.timeScale = 0f;
		GameIsPaused = true;
		Ajustes.LiberarMouse();
		if (primerBoton != null)
		{
			EventSystem.current.SetSelectedGameObject(null);
			primerBoton.Select();
		}
	}

	public void CargarMenu()
	{
		GameIsPaused = false;
		Time.timeScale = 1f;
		SceneManager.LoadScene("Menu");
	}

	public void Salir()
	{
		Ajustes.Salir();
	}

	// Abre las opciones encima de la partida, sin perder el progreso.
	public void CargarOpciones()
	{
		if (enOpciones)
		{
			return;
		}
		enOpciones = true;
		Opciones.SobreLaPartida = true;
		Panel.SetActive(false);
		eventos.gameObject.SetActive(false);
		SceneManager.LoadScene("opciones", LoadSceneMode.Additive);
	}

	private void AlCerrarEscena(Scene escena)
	{
		if (!enOpciones || escena.name != "opciones")
		{
			return;
		}
		enOpciones = false;
		Opciones.SobreLaPartida = false;
		eventos.gameObject.SetActive(true);
		PausaMenu();
	}
}
