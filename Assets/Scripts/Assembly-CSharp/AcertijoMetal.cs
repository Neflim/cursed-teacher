using UnityEngine;

// Taller de metal: preparar la agujereadora para hacer una rosca. La mecha y la velocidad salen de la tabla.
public class AcertijoMetal : Acertijo
{
	// Rosca metrica comun: medida, mecha que le corresponde y vueltas por minuto para acero y para aluminio.
	private static readonly string[] roscas = { "M6", "M8", "M10", "M12" };
	private static readonly string[] mechas = { "5", "6,8", "8,5", "10,2" };
	private static readonly int[] acero = { 1600, 1200, 950, 800 };
	private static readonly int[] aluminio = { 3800, 2800, 2250, 1900 };
	private static readonly int[] velocidades = { 800, 950, 1200, 1600, 1900, 2250, 2800, 3800 };

	private int rosca;
	private bool esAcero;
	private int mecha, velocidad, macho;

	private void Awake()
	{
		rosca = Random.Range(0, roscas.Length);
		esAcero = Random.Range(0, 2) == 0;
		// Que no arranque con nada bien puesto.
		mecha = (rosca + Random.Range(1, 4)) % 4;
		macho = (rosca + Random.Range(1, 4)) % 4;
		velocidad = (Buena() + Random.Range(1, 7)) % velocidades.Length;
	}

	private int Buena()
	{
		return System.Array.IndexOf(velocidades, esAcero ? acero[rosca] : aluminio[rosca]);
	}

	// Mecha, velocidad y macho, como posicion en cada lista; y lo que esta puesto ahora.
	public int[] Solucion()
	{
		return new[] { rosca, Buena(), rosca };
	}

	public int[] Puesta()
	{
		return new[] { mecha, velocidad, macho };
	}

	public override string Titulo()
	{
		return T("Taller: agujerear y roscar", "Workshop: drill and tap");
	}

	public override string Consigna()
	{
		string m = esAcero ? T("ACERO", "STEEL") : T("ALUMINIO", "ALUMINIUM");
		return T("Pedido del día: una chapa de " + m + " con una rosca " + roscas[rosca] + ". Elegí la mecha, la velocidad de la máquina y el macho.",
			"Today's job: a sheet of " + m + " with an " + roscas[rosca] + " thread. Choose the drill bit, the machine speed and the tap.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		Fila(hoja, "Mecha", T("Mecha para el agujero", "Drill bit"), mechas[mecha] + " mm", 0f, d => mecha = (mecha + d + 4) % 4);
		Fila(hoja, "Velocidad", T("Velocidad", "Speed"), velocidades[velocidad] + T(" vueltas/min", " rpm"), 150f, d => velocidad = (velocidad + d + velocidades.Length) % velocidades.Length);
		Fila(hoja, "Macho", T("Macho para la rosca", "Tap"), roscas[macho], 300f, d => macho = (macho + d + 4) % 4);
		pantalla.Boton(hoja, "Agujerear", T("AGUJEREAR", "DRILL"), 310f, 480f, 380f, 74f, Agujerear, new Color(0.15f, 0.42f, 0.22f), 31);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Fila(RectTransform hoja, string nombre, string texto, string valor, float y, System.Action<int> cambia)
	{
		pantalla.Texto(hoja, texto, 0f, y, 360f, 100f, 30, TextAnchor.MiddleLeft, PantallaAcertijo.Papel);
		pantalla.Boton(hoja, nombre + "-", "<", 370f, y + 16f, 80f, 68f, () => { Clic(); cambia(-1); pantalla.Redibujar(); }, null, 38);
		RectTransform visor = pantalla.Caja(hoja, "Visor", 460f, y + 12f, 340f, 76f, new Color(0.03f, 0.09f, 0.04f));
		pantalla.Texto(visor, valor, 0f, 0f, 340f, 76f, 33, TextAnchor.MiddleCenter, new Color(0.45f, 1f, 0.5f));
		pantalla.Boton(hoja, nombre + "+", ">", 810f, y + 16f, 80f, 68f, () => { Clic(); cambia(1); pantalla.Redibujar(); }, null, 38);
	}

	private void Agujerear()
	{
		if (mecha != rosca)
		{
			Mal(mecha < rosca ? "El agujero quedó chico: el macho no entra" : "El agujero quedó grande: la rosca no agarra", mecha < rosca ? "The hole is too small: the tap won't go in" : "The hole is too big: the thread won't hold");
		}
		else if (velocidad != Buena())
		{
			Mal(velocidad < Buena() ? "La mecha se traba: va muy despacio para ese material" : "Sale humo: va muy rápido para ese material", velocidad < Buena() ? "The bit jams: too slow for that material" : "It's smoking: too fast for that material");
		}
		else if (macho != rosca)
		{
			Mal("El agujero está bien, pero ese macho no es el de la rosca pedida", "The hole is right, but that tap is not for the thread they asked for");
		}
		else
		{
			Bien();
		}
	}
}
