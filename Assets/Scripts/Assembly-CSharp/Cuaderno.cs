using System.Text;
using UnityEngine;
using UnityEngine.UI;

// El cuaderno del alumno (Tab): las puertas con candado que ya vio, los libros que junto y los datos que copio de las laminas.
// Solo anota lo que el jugador descubrio: no dice donde estan las llaves ni los libros.
public class Cuaderno : MonoBehaviour
{
	public static bool Abierto { get; private set; }

	public Font letra;

	private GameObject lienzo;
	private Text llaves;
	private Text apuntes;
	private float proximo;

	private void Start()
	{
		Abierto = false;
	}

	private void OnDestroy()
	{
		Abierto = false;
	}

	private void Update()
	{
		if (Pausa.GameIsPaused)
		{
			return;
		}
		if (PantallaAcertijo.Abierta)
		{
			Poner(false);
			return;
		}
		if (Input.GetKeyDown(KeyCode.Tab))
		{
			if (!Dificultad.CopiaLaminas)
			{
				HudJuego.Mensaje("En la mesa de examen no se puede usar el cuaderno", "No notebooks allowed in the final exam", 3f);
				return;
			}
			Poner(!Abierto);
		}
		if (Abierto && Time.time >= proximo)
		{
			proximo = Time.time + 0.25f;
			Escribir();
		}
	}

	public void Poner(bool abrir)
	{
		if (Abierto == abrir)
		{
			return;
		}
		Abierto = abrir;
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.libro : null, 0.5f);
		if (!abrir)
		{
			lienzo.SetActive(false);
			return;
		}
		if (lienzo == null)
		{
			Armar();
		}
		lienzo.SetActive(true);
		Escribir();
	}

	private void Escribir()
	{
		bool en = Ajustes.Ingles;
		Llavero l = Llavero.Actual;
		StringBuilder s = new StringBuilder();
		if (Dificultad.AnotaCandados)
		{
			Candados(s, l, en);
		}
		Reparto r = Reparto.Actual;
		s.Append(en ? "<b>BOOKS</b>\nI have " + (r.Total - r.Quedan) + " of " + r.Total : "<b>LIBROS</b>\nJunté " + (r.Total - r.Quedan) + " de " + r.Total);
		string suelto = Cortadora.Actual != null ? Cortadora.Actual.Apunte(en) : "";
		if (suelto != "")
		{
			s.Append((en ? "\n\n<b>OTHER THINGS</b>\n" : "\n\n<b>OTRAS COSAS</b>\n") + suelto);
		}
		llaves.text = s.ToString();

		s = new StringBuilder(en ? "<b>NOTES</b>\n" : "<b>APUNTES</b>\n");
		foreach (Acertijo a in l.Apuntes)
		{
			s.Append(a.Apunte() + "\n\n");
		}
		if (l.Apuntes.Count == 0)
		{
			s.Append(en ? "Nothing yet. I can copy down the posters that look useful." : "Todavía nada. Puedo copiar las láminas que sirvan.");
		}
		apuntes.text = s.ToString();
	}

	private static void Candados(StringBuilder s, Llavero l, bool en)
	{
		s.Append(en ? "<b>LOCKED DOORS</b>\n" : "<b>PUERTAS CON CANDADO</b>\n");
		bool alguna = false;
		foreach (TipoDeLlave t in new[] { TipoDeLlave.Patio, TipoDeLlave.Biblioteca, TipoDeLlave.Porteria, TipoDeLlave.Administracion })
		{
			if (!l.Conoce(t))
			{
				continue;
			}
			alguna = true;
			string estado = Llavero.Abierta(t) ? (en ? "open" : "abierta") : Llavero.Tiene(t) ? (en ? "I have the key" : "tengo la llave") : (en ? "I need the " : "necesito la ") + Llavero.Nombre(t, en);
			s.Append("- " + Llavero.Zona(t, en) + ": " + estado + "\n");
		}
		if (!alguna)
		{
			s.Append(en ? "I haven't found any yet.\n" : "Todavía no encontré ninguna.\n");
		}
		s.Append("\n");
	}

	private void Armar()
	{
		lienzo = new GameObject("Cuaderno", typeof(Canvas), typeof(CanvasScaler));
		lienzo.transform.SetParent(transform, false);
		Canvas c = lienzo.GetComponent<Canvas>();
		c.renderMode = RenderMode.ScreenSpaceOverlay;
		c.sortingOrder = 15;
		CanvasScaler e = lienzo.GetComponent<CanvasScaler>();
		e.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		e.referenceResolution = new Vector2(1920f, 1080f);
		e.matchWidthOrHeight = 1f;
		llaves = Hoja(-1f);
		apuntes = Hoja(1f);
	}

	private Text Hoja(float lado)
	{
		GameObject g = new GameObject("Hoja", typeof(RectTransform), typeof(Image));
		RectTransform r = (RectTransform)g.transform;
		r.SetParent(lienzo.transform, false);
		r.sizeDelta = new Vector2(640f, 800f);
		r.anchoredPosition = new Vector2(lado * 322f, 20f);
		Image i = g.GetComponent<Image>();
		i.color = new Color(0.88f, 0.85f, 0.73f, 0.97f);
		i.raycastTarget = false;
		for (int k = 0; k < 24; k++)
		{
			Renglon(r, new Vector2(0f, 340f - k * 31f), new Vector2(600f, 1.5f), new Color(0.35f, 0.5f, 0.75f, 0.28f));
		}
		Renglon(r, new Vector2(-270f, 0f), new Vector2(2f, 800f), new Color(0.8f, 0.35f, 0.3f, 0.5f));
		GameObject tg = new GameObject("Texto", typeof(RectTransform), typeof(Text));
		RectTransform tr = (RectTransform)tg.transform;
		tr.SetParent(r, false);
		tr.sizeDelta = new Vector2(540f, 740f);
		tr.anchoredPosition = new Vector2(12f, 4f);
		Text t = tg.GetComponent<Text>();
		t.font = letra;
		t.fontSize = 25;
		t.lineSpacing = 1.08f;
		t.color = new Color(0.10f, 0.14f, 0.30f);
		t.alignment = TextAnchor.UpperLeft;
		t.supportRichText = true;
		t.raycastTarget = false;
		t.resizeTextForBestFit = true;
		t.resizeTextMinSize = 14;
		t.resizeTextMaxSize = 25;
		return t;
	}

	private static void Renglon(RectTransform padre, Vector2 lugar, Vector2 tamano, Color color)
	{
		GameObject g = new GameObject("Linea", typeof(RectTransform), typeof(Image));
		RectTransform r = (RectTransform)g.transform;
		r.SetParent(padre, false);
		r.sizeDelta = tamano;
		r.anchoredPosition = lugar;
		Image i = g.GetComponent<Image>();
		i.color = color;
		i.raycastTarget = false;
	}
}
