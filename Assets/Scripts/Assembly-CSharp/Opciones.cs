using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Conecta los controles de la pantalla de opciones con los Ajustes.
// Todo cambio se aplica y se guarda en el momento.
public class Opciones : MonoBehaviour
{
	// Es verdadero cuando se abrio desde la pausa, encima de la partida.
	public static bool SobreLaPartida;

	[Header("Paneles: controles, audio, pantalla, graficos")]
	public RectTransform[] paneles;
	public float[] alturaVisible;
	public float[] alturaOculta;
	public Selectable[] pestanas;

	[Header("Audio")]
	public Toggle efectos;
	public Scrollbar volumenEfectos;
	public Toggle musica;
	public Scrollbar volumenMusica;
	public Toggle silencio;

	[Header("Pantalla")]
	public Dropdown resolucion;
	public Toggle ventana;
	public Toggle completa;
	public Dropdown idioma;

	[Header("Graficos")]
	public Dropdown texturas;
	public Dropdown sombras;
	public Toggle vsync;
	public Scrollbar brillo;

	[Header("Botones de cada panel: audio, pantalla, graficos")]
	public Button[] restaurar;
	public Button[] guardar;

	[Header("Otros")]
	public Camera camara;
	public AudioListener oido;
	public AudioSource musicaMenu;

	private readonly List<Vector2Int> resoluciones = new List<Vector2Int>();
	private int panelActual;
	private bool cargando;
	private bool listaAbierta;
	private bool saliendo;

	private void Awake()
	{
		if (SobreLaPartida)
		{
			oido.enabled = false;
			musicaMenu.enabled = false;
			// Se dibuja por encima de la partida, tapando las horas y la bateria.
			Canvas canvas = GetComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 100;
			camara.enabled = false;
		}
	}

	private void Start()
	{
		ArmarResoluciones();
		LlenarNiveles();
		MostrarValores();

		efectos.onValueChanged.AddListener(v => Cambio(() => Ajustes.Efectos = v));
		volumenEfectos.onValueChanged.AddListener(v => Cambio(() => Ajustes.VolumenEfectos = v));
		musica.onValueChanged.AddListener(v => Cambio(() => Ajustes.Musica = v));
		volumenMusica.onValueChanged.AddListener(v => Cambio(() => Ajustes.VolumenMusica = v));
		silencio.onValueChanged.AddListener(v => Cambio(() => Ajustes.Silencio = v));

		resolucion.onValueChanged.AddListener(CambioResolucion);
		ventana.onValueChanged.AddListener(v => CambioPantallaCompleta(!v));
		completa.onValueChanged.AddListener(CambioPantallaCompleta);
		idioma.onValueChanged.AddListener(CambioIdioma);

		texturas.onValueChanged.AddListener(v => Cambio(() => Ajustes.Texturas = v));
		sombras.onValueChanged.AddListener(v => Cambio(() => Ajustes.Sombras = v));
		vsync.onValueChanged.AddListener(v => Cambio(() => Ajustes.VSync = v));
		brillo.onValueChanged.AddListener(v => Cambio(() => Ajustes.Brillo = v));

		restaurar[0].onClick.AddListener(RestaurarAudio);
		restaurar[1].onClick.AddListener(RestaurarPantalla);
		restaurar[2].onClick.AddListener(RestaurarGraficos);
		foreach (Button b in guardar)
		{
			Button boton = b;
			boton.onClick.AddListener(() => ConfirmarGuardado(boton));
		}

		for (int i = 0; i < paneles.Length; i++)
		{
			Ubicar(i, i == panelActual ? alturaVisible[i] : alturaOculta[i]);
		}
		pestanas[0].Select();
	}

	private void Update()
	{
		GameObject elegido = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
		for (int i = 0; i < pestanas.Length; i++)
		{
			if (elegido == pestanas[i].gameObject)
			{
				panelActual = i;
			}
		}
		for (int i = 0; i < paneles.Length; i++)
		{
			float destino = i == panelActual ? alturaVisible[i] : alturaOculta[i];
			float velocidad = Mathf.Abs(alturaVisible[i] - alturaOculta[i]) / 0.3f;
			Ubicar(i, Mathf.MoveTowards(paneles[i].anchoredPosition.y, destino, velocidad * Time.unscaledDeltaTime));
		}

		// Esc cierra primero una lista abierta y despues la pantalla.
		bool habiaLista = listaAbierta;
		listaAbierta = GameObject.Find("Dropdown List") != null;
		if (Input.GetKeyDown(KeyCode.Escape) && !habiaLista && !listaAbierta)
		{
			Volver();
		}
	}

	private void Ubicar(int i, float y)
	{
		paneles[i].anchoredPosition = new Vector2(paneles[i].anchoredPosition.x, y);
		bool visible = i == panelActual || !Mathf.Approximately(y, alturaOculta[i]);
		if (paneles[i].gameObject.activeSelf != visible)
		{
			paneles[i].gameObject.SetActive(visible);
		}
	}

	public void Volver()
	{
		if (saliendo)
		{
			return;
		}
		saliendo = true;
		Ajustes.Guardar();
		if (SobreLaPartida)
		{
			SceneManager.UnloadSceneAsync(gameObject.scene);
		}
		else
		{
			SceneManager.LoadScene("Menu");
		}
	}

	private void Cambio(System.Action accion)
	{
		if (cargando)
		{
			return;
		}
		accion();
		Ajustes.AplicarTodo();
		Ajustes.Guardar();
	}

	private void CambioResolucion(int indice)
	{
		if (cargando)
		{
			return;
		}
		Ajustes.Ancho = resoluciones[indice].x;
		Ajustes.Alto = resoluciones[indice].y;
		Ajustes.AplicarPantalla();
		Ajustes.Guardar();
	}

	private void CambioPantallaCompleta(bool valor)
	{
		if (cargando)
		{
			return;
		}
		Ajustes.PantallaCompleta = valor;
		if (Ajustes.Ancho <= 0)
		{
			Ajustes.Ancho = resoluciones[resolucion.value].x;
			Ajustes.Alto = resoluciones[resolucion.value].y;
		}
		Ajustes.AplicarPantalla();
		Ajustes.Guardar();
		MostrarValores();
	}

	private void CambioIdioma(int indice)
	{
		if (cargando)
		{
			return;
		}
		Ajustes.Ingles = indice == 1;
		Ajustes.AplicarTodo();
		Ajustes.Guardar();
		LlenarNiveles();
		MostrarValores();
	}

	private void RestaurarAudio()
	{
		Ajustes.Efectos = true;
		Ajustes.VolumenEfectos = 1f;
		Ajustes.Musica = true;
		Ajustes.VolumenMusica = 1f;
		Ajustes.Silencio = false;
		TerminarRestaurar();
	}

	private void RestaurarPantalla()
	{
		Resolution nativa = Screen.currentResolution;
		Ajustes.Ancho = nativa.width;
		Ajustes.Alto = nativa.height;
		Ajustes.PantallaCompleta = true;
		Ajustes.Ingles = false;
		Ajustes.AplicarPantalla();
		LlenarNiveles();
		TerminarRestaurar();
	}

	private void RestaurarGraficos()
	{
		Ajustes.Texturas = 2;
		Ajustes.Sombras = 2;
		Ajustes.VSync = true;
		Ajustes.Brillo = 0.5f;
		TerminarRestaurar();
	}

	private void TerminarRestaurar()
	{
		Ajustes.AplicarTodo();
		Ajustes.Guardar();
		MostrarValores();
	}

	private void ConfirmarGuardado(Button boton)
	{
		Ajustes.Guardar();
		StopAllCoroutines();
		StartCoroutine(MostrarGuardado(boton.GetComponentInChildren<Text>()));
	}

	private IEnumerator MostrarGuardado(Text texto)
	{
		texto.text = Ajustes.Ingles ? "SAVED!" : "¡LISTO!";
		yield return new WaitForSecondsRealtime(1.2f);
		texto.text = Ajustes.Ingles ? "SAVE" : "GUARDAR";
	}

	private void ArmarResoluciones()
	{
		Resolution nativa = Screen.currentResolution;
		int[,] comunes = { { 1280, 720 }, { 1366, 768 }, { 1600, 900 }, { 1920, 1080 }, { 2560, 1440 }, { 3840, 2160 } };
		for (int i = 0; i < comunes.GetLength(0); i++)
		{
			if (comunes[i, 0] <= nativa.width && comunes[i, 1] <= nativa.height)
			{
				resoluciones.Add(new Vector2Int(comunes[i, 0], comunes[i, 1]));
			}
		}
		Agregar(nativa.width, nativa.height);
		if (Ajustes.Ancho > 0)
		{
			Agregar(Ajustes.Ancho, Ajustes.Alto);
		}
		resoluciones.Sort((a, b) => b.x != a.x ? b.x.CompareTo(a.x) : b.y.CompareTo(a.y));

		List<string> nombres = new List<string>();
		foreach (Vector2Int r in resoluciones)
		{
			nombres.Add(r.x + "x" + r.y);
		}
		resolucion.ClearOptions();
		resolucion.AddOptions(nombres);
	}

	private void Agregar(int ancho, int alto)
	{
		Vector2Int r = new Vector2Int(ancho, alto);
		if (!resoluciones.Contains(r))
		{
			resoluciones.Add(r);
		}
	}

	private void LlenarNiveles()
	{
		cargando = true;
		List<string> niveles = Ajustes.Ingles
			? new List<string> { "Low", "Medium", "High" }
			: new List<string> { "Bajo", "Medio", "Alto" };
		texturas.ClearOptions();
		texturas.AddOptions(niveles);
		sombras.ClearOptions();
		sombras.AddOptions(niveles);
		idioma.ClearOptions();
		idioma.AddOptions(new List<string> { "Español", "English" });
		cargando = false;
	}

	private void MostrarValores()
	{
		cargando = true;
		efectos.isOn = Ajustes.Efectos;
		volumenEfectos.value = Ajustes.VolumenEfectos;
		musica.isOn = Ajustes.Musica;
		volumenMusica.value = Ajustes.VolumenMusica;
		silencio.isOn = Ajustes.Silencio;

		int ancho = Ajustes.Ancho > 0 ? Ajustes.Ancho : Screen.width;
		int alto = Ajustes.Ancho > 0 ? Ajustes.Alto : Screen.height;
		int indice = resoluciones.IndexOf(new Vector2Int(ancho, alto));
		resolucion.value = Mathf.Max(0, indice);
		resolucion.RefreshShownValue();
		completa.isOn = Ajustes.PantallaCompleta;
		ventana.isOn = !Ajustes.PantallaCompleta;
		idioma.value = Ajustes.Ingles ? 1 : 0;
		idioma.RefreshShownValue();

		texturas.value = Ajustes.Texturas;
		texturas.RefreshShownValue();
		sombras.value = Ajustes.Sombras;
		sombras.RefreshShownValue();
		vsync.isOn = Ajustes.VSync;
		brillo.value = Ajustes.Brillo;
		cargando = false;
	}
}
