using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// La hoja donde se resuelven los acertijos. Se arma sola, no hace falta tocar nada en la escena.
// El juego no se pausa mientras esta abierta: hay que estar atento a los pasos.
public class PantallaAcertijo : MonoBehaviour
{
	public static PantallaAcertijo Actual { get; private set; }

	public Font letra;

	public static readonly Color Papel = new Color(0.93f, 0.91f, 0.85f);
	public static readonly Color Rojo = new Color(0.95f, 0.36f, 0.28f);
	public static readonly Color Verde = new Color(0.62f, 0.85f, 0.45f);
	public static readonly Color Gris = new Color(0.17f, 0.19f, 0.22f);

	private static int cerroEn = -1;

	private Acertijo abierto;
	private GameObject lienzo;
	private RectTransform hoja;
	private Text aviso;
	private Text alerta;
	private IAVidaSeguir profesor;
	private Juego juego;

	public static bool Abierta
	{
		get { return Actual != null && Actual.abierto != null; }
	}

	// Verdadero si se cerro en este mismo cuadro: evita que el mismo Esc abra la pausa.
	public static bool RecienCerrada
	{
		get { return cerroEn == Time.frameCount; }
	}

	private void Awake()
	{
		Actual = this;
		profesor = FindFirstObjectByType<IAVidaSeguir>();
		juego = FindFirstObjectByType<Juego>();
	}

	private void OnDestroy()
	{
		if (Actual == this)
		{
			Actual = null;
		}
	}

	private void Update()
	{
		if (abierto == null || Pausa.GameIsPaused)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape) || juego.Termino)
		{
			Cerrar();
			return;
		}
		bool peligro = profesor.Persiguiendo;
		alerta.text = peligro ? (Ajustes.Ingles ? "HE SAW YOU!  Esc: leave" : "¡TE VIO!  Esc: dejar todo") : (Ajustes.Ingles ? "Esc: leave (your work is saved)" : "Esc: salir (se guarda lo que hiciste)");
		alerta.color = peligro ? Color.Lerp(Rojo, Color.white, Mathf.PingPong(Time.time * 3f, 1f)) : new Color(1f, 1f, 1f, 0.55f);
	}

	public void Abrir(Acertijo cual)
	{
		if (abierto != null)
		{
			return;
		}
		abierto = cual;
		Armar();
		cual.Mostrar(this, hoja);
		Ajustes.LiberarMouse();
	}

	public void Cerrar()
	{
		if (abierto == null)
		{
			return;
		}
		Acertijo era = abierto;
		abierto = null;
		cerroEn = Time.frameCount;
		era.AlCerrar();
		Destroy(lienzo);
		if (!Pausa.GameIsPaused)
		{
			Ajustes.AtraparMouse();
		}
	}

	// Vuelve a dibujar el acertijo despues de un cambio.
	public void Redibujar()
	{
		if (abierto == null)
		{
			return;
		}
		string decia = aviso.text;
		Color tono = aviso.color;
		foreach (Transform t in hoja)
		{
			t.gameObject.SetActive(false);
			Destroy(t.gameObject);
		}
		abierto.Mostrar(this, hoja);
		aviso.text = decia;
		aviso.color = tono;
	}

	public void Decir(string texto, bool mal)
	{
		aviso.text = texto;
		aviso.color = mal ? Rojo : Verde;
	}

	private void Armar()
	{
		lienzo = new GameObject("Acertijo", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
		lienzo.transform.SetParent(transform, false);
		Canvas c = lienzo.GetComponent<Canvas>();
		c.renderMode = RenderMode.ScreenSpaceOverlay;
		c.sortingOrder = 20;
		CanvasScaler escala = lienzo.GetComponent<CanvasScaler>();
		escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		escala.referenceResolution = new Vector2(1920f, 1080f);
		escala.matchWidthOrHeight = 1f;

		RectTransform fondo = Caja(lienzo.transform, "Fondo", 0f, 0f, 0f, 0f, new Color(0f, 0f, 0f, 0.55f));
		fondo.anchorMin = Vector2.zero;
		fondo.anchorMax = Vector2.one;
		fondo.offsetMin = fondo.offsetMax = Vector2.zero;
		RectTransform marco = Caja(lienzo.transform, "Marco", 0f, 0f, 1500f, 920f, new Color(0.055f, 0.065f, 0.08f, 0.97f));
		marco.anchorMin = marco.anchorMax = marco.pivot = new Vector2(0.5f, 0.5f);
		marco.anchoredPosition = Vector2.zero;
		Caja(marco, "Linea", 40f, 92f, 1420f, 3f, new Color(1f, 1f, 1f, 0.18f));
		Texto(marco, abierto.Titulo(), 40f, 20f, 1000f, 64f, 44, TextAnchor.MiddleLeft, Papel);
		alerta = Texto(marco, "", 860f, 20f, 600f, 64f, 24, TextAnchor.MiddleRight, Color.white);
		Texto(marco, abierto.Consigna(), 40f, 104f, 1420f, 74f, 27, TextAnchor.MiddleLeft, new Color(0.8f, 0.8f, 0.76f));
		hoja = Caja(marco, "Hoja", 40f, 190f, 1420f, 620f, Color.clear);
		aviso = Texto(marco, "", 40f, 826f, 1420f, 70f, 29, TextAnchor.MiddleCenter, Papel);
	}

	// El recuadro de la derecha con el dato de la lamina, si ya lo copio.
	public void Cuaderno(RectTransform donde, float x, float y, float ancho, float alto)
	{
		RectTransform r = Caja(donde, "Cuaderno", x, y, ancho, alto, new Color(0.91f, 0.88f, 0.76f));
		Caja(r, "Margen", 34f, 0f, 2f, alto, new Color(0.8f, 0.35f, 0.3f, 0.6f));
		Color tinta = new Color(0.12f, 0.16f, 0.32f);
		if (abierto.Anotado)
		{
			Texto(r, abierto.Apunte(), 50f, 12f, ancho - 64f, alto - 24f, 25, TextAnchor.UpperLeft, tinta).lineSpacing = 1.12f;
		}
		else if (!Dificultad.CopiaLaminas)
		{
			Texto(r, Ajustes.Ingles ? "No notebook in the exam.\n\nThe poster is on the walls of this room: read it and remember it." : "En la mesa no hay cuaderno.\n\nLa lámina está en las paredes de este cuarto: leela y acordate.", 50f, 12f, ancho - 64f, alto - 24f, 25, TextAnchor.UpperLeft, tinta);
		}
		else
		{
			Texto(r, Ajustes.Ingles ? "Something is missing.\n\nLook for the poster on the walls of this room and copy it down." : "Te falta un dato.\n\nBuscá la lámina en las paredes de este cuarto y copiala.", 50f, 12f, ancho - 64f, alto - 24f, 25, TextAnchor.UpperLeft, tinta);
		}
	}

	// ---------- piezas para dibujar. x, y desde la esquina de arriba a la izquierda

	public RectTransform Caja(Transform padre, string nombre, float x, float y, float ancho, float alto, Color color)
	{
		GameObject g = new GameObject(nombre, typeof(RectTransform));
		RectTransform r = (RectTransform)g.transform;
		r.SetParent(padre, false);
		r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
		r.anchoredPosition = new Vector2(x, -y);
		r.sizeDelta = new Vector2(ancho, alto);
		if (color.a > 0f)
		{
			Image i = g.AddComponent<Image>();
			i.color = color;
			i.raycastTarget = false;
		}
		return r;
	}

	public Text Texto(Transform padre, string texto, float x, float y, float ancho, float alto, int tamano, TextAnchor lado, Color color)
	{
		Text t = Caja(padre, "Texto", x, y, ancho, alto, Color.clear).gameObject.AddComponent<Text>();
		t.font = letra;
		t.text = texto;
		t.fontSize = tamano;
		t.alignment = lado;
		t.color = color;
		t.raycastTarget = false;
		t.horizontalOverflow = HorizontalWrapMode.Wrap;
		t.verticalOverflow = VerticalWrapMode.Overflow;
		return t;
	}

	public Button Boton(Transform padre, string nombre, string texto, float x, float y, float ancho, float alto, UnityAction accion, Color? fondo = null, int tamano = 27)
	{
		RectTransform r = Caja(padre, nombre, x, y, ancho, alto, fondo ?? Gris);
		Image i = r.GetComponent<Image>();
		i.raycastTarget = true;
		Button b = r.gameObject.AddComponent<Button>();
		b.targetGraphic = i;
		ColorBlock c = b.colors;
		c.normalColor = new Color(0.85f, 0.85f, 0.85f);
		c.highlightedColor = Color.white * 1f;
		c.pressedColor = new Color(0.6f, 0.6f, 0.6f);
		c.selectedColor = c.normalColor;
		c.colorMultiplier = 1.3f;
		b.colors = c;
		Navigation n = b.navigation;
		n.mode = Navigation.Mode.None;
		b.navigation = n;
		b.onClick.AddListener(accion);
		if (texto != "")
		{
			Texto(r, texto, 0f, 0f, ancho, alto, tamano, TextAnchor.MiddleCenter, Papel);
		}
		return b;
	}

	// Una linea entre dos puntos (para los cables).
	public RectTransform Linea(Transform padre, Vector2 a, Vector2 b, float grosor, Color color)
	{
		RectTransform r = Caja(padre, "Cable", a.x, a.y, Vector2.Distance(a, b), grosor, color);
		r.pivot = new Vector2(0f, 0.5f);
		r.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-(b.y - a.y), b.x - a.x) * Mathf.Rad2Deg);
		return r;
	}
}
