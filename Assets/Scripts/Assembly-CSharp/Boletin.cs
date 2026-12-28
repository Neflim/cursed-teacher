using UnityEngine;
using UnityEngine.UI;

public enum FinalDePartida { Perdio, Escapo, SeRateo }

// El boletin que se ve al terminar, en "Ganaste" y en "Perdiste". Se arma solo.
// Juego le pasa como salio la partida; la nota va del 1 al 10 y se aprueba con 7.
public class Boletin : MonoBehaviour
{
	// ---------- como salio la ultima partida

	public static FinalDePartida Final { get; private set; }
	public static Anio Curso { get; private set; }
	public static int Libros { get; private set; }
	public static int LibrosTotales { get; private set; }
	public static int Llaves { get; private set; }
	public static int Golpes { get; private set; }
	public static int Errores { get; private set; }
	public static int Escondidas { get; private set; }
	public static float Segundos { get; private set; }

	// 0 = libre (se fue sin las horas).
	public static int Nota { get; private set; }
	public static bool MejorNota { get; private set; }
	public static bool MejorTiempo { get; private set; }
	public static bool AbrioLaMesa { get; private set; }

	public static void Empezar()
	{
		Errores = 0;
	}

	// Un intento equivocado en un acertijo.
	public static void AnotarError()
	{
		Errores++;
	}

	public static void Cerrar(FinalDePartida final, int libros, int librosTotales, int llaves, int golpes, int escondidas, float segundos)
	{
		Final = final;
		Curso = Progreso.Elegido;
		Libros = libros;
		LibrosTotales = librosTotales;
		Llaves = llaves;
		Golpes = golpes;
		Escondidas = escondidas;
		Segundos = segundos;
		Nota = Calcular(final, libros, librosTotales, golpes, Errores, segundos);
		MejorNota = MejorTiempo = AbrioLaMesa = false;
		if (final == FinalDePartida.Escapo)
		{
			bool cerrada = !Progreso.Abierto(Anio.Mesa);
			bool nota, tiempo;
			Progreso.Guardar(Curso, Nota, segundos, out nota, out tiempo);
			MejorNota = nota;
			MejorTiempo = tiempo;
			AbrioLaMesa = cerrada && Progreso.Abierto(Anio.Mesa);
		}
		else if (final == FinalDePartida.SeRateo)
		{
			Progreso.GuardarRateada();
		}
	}

	// Escapando se arranca de 10: menos uno por golpe, menos uno cada tres errores (hasta dos) y menos uno
	// por cada cinco minutos que pasen de quince (hasta tres). Nunca baja de 4. Perdiendo, de 1 a 4 segun los libros.
	public static int Calcular(FinalDePartida final, int libros, int librosTotales, int golpes, int errores, float segundos)
	{
		if (final == FinalDePartida.SeRateo)
		{
			return 0;
		}
		if (final == FinalDePartida.Perdio)
		{
			return 1 + (librosTotales > 0 ? Mathf.FloorToInt(3f * libros / librosTotales) : 0);
		}
		int tarde = Mathf.Clamp(Mathf.CeilToInt((segundos / 60f - 15f) / 5f), 0, 3);
		return Mathf.Max(4, 10 - golpes - Mathf.Min(2, errores / 3) - tarde);
	}

	// ---------- la hoja

	public Font letra;

	[Tooltip("El titulo grande de la pantalla. Cambia si se escapo por la cadena")]
	public Text titulo;

	[Tooltip("Donde va el centro de la hoja, en una pantalla de 1920 x 1080")]
	public Vector2 lugar = new Vector2(560f, 0f);

	public float inclinacion = -1.6f;

	private static readonly Color Tinta = new Color(0.10f, 0.14f, 0.30f);
	private static readonly Color Rojo = new Color(0.74f, 0.08f, 0.07f);

	private RectTransform hoja;

	private void Start()
	{
		if (Final == FinalDePartida.SeRateo && titulo != null)
		{
			titulo.text = T("TE RATEASTE", "YOU DITCHED");
			titulo.fontSize = Mathf.RoundToInt(titulo.fontSize * 0.72f);
		}
		if (LibrosTotales > 0)
		{
			Armar();
		}
	}

	private static string T(string espanol, string ingles)
	{
		return Ajustes.Ingles ? ingles : espanol;
	}

	private void Armar()
	{
		GameObject lienzo = new GameObject("Boletin", typeof(Canvas), typeof(CanvasScaler));
		lienzo.transform.SetParent(transform, false);
		Canvas c = lienzo.GetComponent<Canvas>();
		c.renderMode = RenderMode.ScreenSpaceOverlay;
		c.sortingOrder = 5;
		CanvasScaler e = lienzo.GetComponent<CanvasScaler>();
		e.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		e.referenceResolution = new Vector2(1920f, 1080f);
		e.matchWidthOrHeight = 1f;

		Caja(lienzo.transform, "Sombra", lugar + new Vector2(10f, -12f), new Vector2(660f, 900f), new Color(0f, 0f, 0f, 0.45f)).localRotation = Quaternion.Euler(0f, 0f, inclinacion);
		hoja = Caja(lienzo.transform, "Hoja", lugar, new Vector2(660f, 900f), new Color(0.91f, 0.88f, 0.77f));
		hoja.localRotation = Quaternion.Euler(0f, 0f, inclinacion);

		Texto(T("BOLETÍN DE CALIFICACIONES", "REPORT CARD"), 0f, 402f, 600f, 50f, 34, TextAnchor.MiddleCenter, Tinta).fontStyle = FontStyle.Bold;
		Texto(T("Curso: ", "Class: ") + Progreso.Nombre(Curso, Ajustes.Ingles), 0f, 358f, 600f, 40f, 27, TextAnchor.MiddleCenter, Tinta);
		Caja(hoja, "Linea", new Vector2(0f, 330f), new Vector2(590f, 3f), Tinta);

		float y = 296f;
		Fila(T("Libros de horas", "Hour books"), Libros + T(" de ", " of ") + LibrosTotales, ref y);
		Fila(T("Llaves conseguidas", "Keys found"), Llaves + T(" de 4", " of 4"), ref y);
		Fila(T("Golpes recibidos", "Hits taken"), Golpes.ToString(), ref y);
		Fila(T("Errores en los trabajos", "Mistakes in the assignments"), Errores.ToString(), ref y);
		Fila(T("Tiempo", "Time"), Progreso.Reloj(Segundos), ref y);

		Texto(T("NOTA FINAL", "FINAL GRADE"), -170f, -28f, 260f, 44f, 31, TextAnchor.MiddleCenter, Tinta).fontStyle = FontStyle.Bold;
		Texto(Resultado(), -170f, -82f, 290f, 76f, 28, TextAnchor.UpperCenter, Aprobo() ? Tinta : Rojo);
		Texto(Nota > 0 ? Nota.ToString() : T("LIBRE", "EXPELLED"), 150f, -52f, 300f, 170f, Nota > 0 ? 150 : (Ajustes.Ingles ? 56 : 84), TextAnchor.MiddleCenter, Rojo).rectTransform.localRotation = Quaternion.Euler(0f, 0f, 7f);

		Caja(hoja, "Linea", new Vector2(0f, -156f), new Vector2(590f, 2f), new Color(Tinta.r, Tinta.g, Tinta.b, 0.5f));
		Texto(T("Observaciones del profesor", "Teacher's remarks"), 0f, -182f, 590f, 36f, 23, TextAnchor.MiddleLeft, new Color(Tinta.r, Tinta.g, Tinta.b, 0.75f));
		Text o = Texto(Observacion(), 0f, -246f, 590f, 90f, 30, TextAnchor.UpperLeft, Rojo);
		o.fontStyle = FontStyle.Italic;

		Caja(hoja, "Linea", new Vector2(0f, -304f), new Vector2(590f, 2f), new Color(Tinta.r, Tinta.g, Tinta.b, 0.5f));
		Texto(Marca(), 0f, -366f, 590f, 108f, 25, TextAnchor.MiddleLeft, Tinta);
	}

	private static bool Aprobo()
	{
		return Final == FinalDePartida.Escapo && Nota >= Progreso.Aprobado;
	}

	private static string Resultado()
	{
		if (Final == FinalDePartida.SeRateo)
		{
			return T("Quedaste libre", "You are out");
		}
		if (Final == FinalDePartida.Perdio)
		{
			return T("Desaprobado:\na febrero", "Failed:\nsee you in February");
		}
		if (Nota == 10)
		{
			return T("Sobresaliente", "Outstanding");
		}
		return Nota >= Progreso.Aprobado ? T("Aprobado", "Passed") : T("Te la llevás\na diciembre", "Retake it\nin December");
	}

	// Lo mas llamativo de la partida, dicho por el profesor.
	public static string Observacion()
	{
		if (Final == FinalDePartida.SeRateo)
		{
			return T("Se retiró sin autorización. Rompió una cadena. La va a pagar.", "Left without permission. Broke a chain. This will be paid for.");
		}
		if (Final == FinalDePartida.Perdio)
		{
			if (Libros == 0)
			{
				return T("No trajo los útiles.", "Came to class without supplies.");
			}
			if (Libros >= LibrosTotales)
			{
				return T("Lo tenía todo. No le alcanzó.", "Had it all. It wasn't enough.");
			}
			if (Escondidas >= 4)
			{
				return T("Se esconde cuando lo llaman a dar lección.", "Hides whenever called to the blackboard.");
			}
			if (Errores >= 5)
			{
				return T("Contesta sin leer la consigna.", "Answers without reading the question.");
			}
			return Libros * 2 >= LibrosTotales ? T("Puede más. Yo también.", "Could do better. So could I.") : T("Se distrae con facilidad.", "Gets distracted easily.");
		}
		if (Nota == 10)
		{
			return T("No tengo nada para decir. Por ahora.", "I have nothing to say. For now.");
		}
		if (Golpes > 0 && Nota >= Progreso.Aprobado)
		{
			return T("Aprende a los golpes.", "Learns the hard way.");
		}
		if (Escondidas >= 4)
		{
			return T("Pasa demasiado tiempo en los armarios.", "Spends too much time in the lockers.");
		}
		if (Errores >= 6)
		{
			return T("Prueba hasta que sale. No es lo mismo que saber.", "Keeps guessing until it works. That is not knowing.");
		}
		return Nota >= Progreso.Aprobado ? T("Corre en los pasillos, pero cumple.", "Runs in the hallways, but gets it done.") : T("Llegó justo. Como siempre.", "Barely made it. As usual.");
	}

	// Las mejores marcas de este año, o que se desbloqueo.
	private static string Marca()
	{
		if (Final == FinalDePartida.SeRateo)
		{
			return T("Final secreto encontrado.\nSin las horas no hay nota: para aprobar hay que juntar los libros.", "Secret ending found.\nNo hours, no grade: to pass you have to collect the books.");
		}
		int nota = Progreso.Nota(Curso);
		string s = nota > 0
			? T("Mejor nota de este año: ", "Best grade in this year: ") + nota + (MejorNota ? T("   ¡nueva!", "   new!") : "")
				+ T("\nMejor tiempo: ", "\nBest time: ") + Progreso.Reloj(Progreso.Tiempo(Curso)) + (MejorTiempo ? T("   ¡nuevo!", "   new!") : "")
			: T("Todavía no escapaste en este año.", "You haven't escaped in this year yet.");
		if (AbrioLaMesa)
		{
			s += T("\n¡Se abrió la mesa de examen!", "\nThe final exam is now open!");
		}
		else if (Curso == Anio.Septimo && !Progreso.Abierto(Anio.Mesa))
		{
			s += T("\nCon 7 o más se abre la mesa de examen.", "\nGet 7 or more to open the final exam.");
		}
		return s;
	}

	private void Fila(string que, string cuanto, ref float y)
	{
		Texto(que, -75f, y, 440f, 46f, 29, TextAnchor.MiddleLeft, Tinta);
		Texto(cuanto, 195f, y, 200f, 46f, 31, TextAnchor.MiddleRight, Tinta).fontStyle = FontStyle.Bold;
		Caja(hoja, "Renglon", new Vector2(0f, y - 27f), new Vector2(590f, 1.5f), new Color(0.35f, 0.5f, 0.75f, 0.45f));
		y -= 56f;
	}

	private static RectTransform Caja(Transform padre, string nombre, Vector2 lugar, Vector2 tamano, Color color)
	{
		GameObject g = new GameObject(nombre, typeof(RectTransform), typeof(Image));
		RectTransform r = (RectTransform)g.transform;
		r.SetParent(padre, false);
		r.anchoredPosition = lugar;
		r.sizeDelta = tamano;
		Image i = g.GetComponent<Image>();
		i.color = color;
		i.raycastTarget = false;
		return r;
	}

	private Text Texto(string texto, float x, float y, float ancho, float alto, int tamano, TextAnchor lado, Color color)
	{
		GameObject g = new GameObject("Texto", typeof(RectTransform), typeof(Text));
		RectTransform r = (RectTransform)g.transform;
		r.SetParent(hoja, false);
		r.anchoredPosition = new Vector2(x, y);
		r.sizeDelta = new Vector2(ancho, alto);
		Text t = g.GetComponent<Text>();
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
}
