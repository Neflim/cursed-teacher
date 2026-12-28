using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Guarda y aplica los ajustes del menu de opciones en todo el juego.
// Se inicia solo, no hace falta ponerlo en ninguna escena.
public static class Ajustes
{
	public const string EscenaJuego = "Pruebas Juego (3)";

	// Avisa a los sonidos y textos cuando cambia algo.
	public static event Action AlCambiar;

	// Sonido
	public static bool Efectos = true;
	public static float VolumenEfectos = 1f;
	public static bool Musica = true;
	public static float VolumenMusica = 1f;
	public static bool Silencio;

	// Pantalla (ancho 0 = todavia no se eligio ninguna resolucion)
	public static int Ancho;
	public static int Alto;
	public static bool PantallaCompleta = true;
	public static bool Ingles;

	// Graficos (0 bajo, 1 medio, 2 alto)
	public static int Texturas = 2;
	public static int Sombras = 2;
	public static bool VSync = true;
	public static float Brillo = 0.5f;

	private static Material materialBrillo;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Iniciar()
	{
		AlCambiar = null;
		Cargar();
		CrearCapaDeBrillo();
		AplicarTodo();
		if (Ancho > 0)
		{
			AplicarPantalla();
		}
		SceneManager.sceneLoaded -= AlCargarEscena;
		SceneManager.sceneLoaded += AlCargarEscena;
	}

	private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
	{
		// En los menus el mouse tiene que estar libre.
		if (modo == LoadSceneMode.Single && escena.name != EscenaJuego)
		{
			LiberarMouse();
		}
	}

	public static void LiberarMouse()
	{
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	public static void AtraparMouse()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	public static void Salir()
	{
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
		Application.Quit();
#endif
	}

	private static bool LeerBool(string clave, bool defecto)
	{
		return PlayerPrefs.GetInt(clave, defecto ? 1 : 0) == 1;
	}

	private static void GuardarBool(string clave, bool valor)
	{
		PlayerPrefs.SetInt(clave, valor ? 1 : 0);
	}

	public static void Cargar()
	{
		Efectos = LeerBool("efectos", true);
		VolumenEfectos = PlayerPrefs.GetFloat("volEfectos", 1f);
		Musica = LeerBool("musica", true);
		VolumenMusica = PlayerPrefs.GetFloat("volMusica", 1f);
		Silencio = LeerBool("silencio", false);
		Ancho = PlayerPrefs.GetInt("ancho", 0);
		Alto = PlayerPrefs.GetInt("alto", 0);
		PantallaCompleta = LeerBool("pantallaCompleta", true);
		Ingles = LeerBool("ingles", false);
		Texturas = PlayerPrefs.GetInt("texturas", 2);
		Sombras = PlayerPrefs.GetInt("sombras", 2);
		VSync = LeerBool("vsync", true);
		Brillo = PlayerPrefs.GetFloat("brillo", 0.5f);
	}

	public static void Guardar()
	{
		GuardarBool("efectos", Efectos);
		PlayerPrefs.SetFloat("volEfectos", VolumenEfectos);
		GuardarBool("musica", Musica);
		PlayerPrefs.SetFloat("volMusica", VolumenMusica);
		GuardarBool("silencio", Silencio);
		PlayerPrefs.SetInt("ancho", Ancho);
		PlayerPrefs.SetInt("alto", Alto);
		GuardarBool("pantallaCompleta", PantallaCompleta);
		GuardarBool("ingles", Ingles);
		PlayerPrefs.SetInt("texturas", Texturas);
		PlayerPrefs.SetInt("sombras", Sombras);
		GuardarBool("vsync", VSync);
		PlayerPrefs.SetFloat("brillo", Brillo);
		PlayerPrefs.Save();
	}

	// Aplica todo menos la resolucion, que va aparte para que la pantalla no parpadee.
	public static void AplicarTodo()
	{
		AudioListener.volume = Silencio ? 0f : 1f;

		QualitySettings.globalTextureMipmapLimit = 2 - Mathf.Clamp(Texturas, 0, 2);
		switch (Sombras)
		{
			case 0:
				// Nunca se apagan del todo: sin sombras, la luz traspasa las paredes.
				QualitySettings.shadows = ShadowQuality.HardOnly;
				QualitySettings.shadowResolution = ShadowResolution.Low;
				QualitySettings.shadowDistance = 350f;
				break;
			case 1:
				QualitySettings.shadows = ShadowQuality.HardOnly;
				QualitySettings.shadowResolution = ShadowResolution.Medium;
				QualitySettings.shadowDistance = 420f;
				break;
			default:
				QualitySettings.shadows = ShadowQuality.All;
				QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
				QualitySettings.shadowDistance = 500f;
				break;
		}
		QualitySettings.vSyncCount = VSync ? 1 : 0;

		if (materialBrillo != null)
		{
			// La mitad de la barra deja la imagen igual; los extremos son x0.5 y x2.
			materialBrillo.SetFloat("_Brillo", Mathf.Pow(2f, (Brillo - 0.5f) * 2f));
		}
		if (AlCambiar != null)
		{
			AlCambiar();
		}
	}

	public static void AplicarPantalla()
	{
		if (Ancho <= 0 || Alto <= 0)
		{
			Resolution r = Screen.currentResolution;
			Ancho = r.width;
			Alto = r.height;
		}
		Screen.SetResolution(Ancho, Alto, PantallaCompleta ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
	}

	private static void CrearCapaDeBrillo()
	{
		Shader shader = Resources.Load<Shader>("Brillo");
		if (shader == null)
		{
			Debug.LogWarning("Ajustes: falta el shader Resources/Brillo");
			return;
		}
		materialBrillo = new Material(shader);
		GameObject capa = new GameObject("CapaDeBrillo");
		UnityEngine.Object.DontDestroyOnLoad(capa);
		Canvas canvas = capa.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 32000;
		GameObject hijo = new GameObject("Imagen");
		hijo.transform.SetParent(capa.transform, false);
		RawImage imagen = hijo.AddComponent<RawImage>();
		imagen.material = materialBrillo;
		imagen.raycastTarget = false;
		RectTransform rt = imagen.rectTransform;
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.offsetMin = Vector2.zero;
		rt.offsetMax = Vector2.zero;
	}
}
