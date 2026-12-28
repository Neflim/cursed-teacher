using UnityEngine;

// Alimentos: pesar los ingredientes para la cantidad de porciones de hoy. La receta de la lamina es para 4.
public class AcertijoReceta : Acertijo
{
	private class Receta
	{
		public string es, en;
		public string[] ingredientes, ingredients;
		public int[] gramos;
		public int horno;

		public Receta(string es, string en, string[] ingredientes, string[] ingredients, int[] gramos, int horno)
		{
			this.es = es;
			this.en = en;
			this.ingredientes = ingredientes;
			this.ingredients = ingredients;
			this.gramos = gramos;
			this.horno = horno;
		}
	}

	// Las mismas cantidades que estan en la lamina "Recetario". Estan simplificadas para el juego.
	private static readonly Receta[] recetas =
	{
		new Receta("chipá", "chipá", new[] { "Almidón de mandioca", "Queso", "Manteca" }, new[] { "Cassava starch", "Cheese", "Butter" }, new[] { 500, 300, 100 }, 200),
		new Receta("medialunas", "medialunas", new[] { "Harina", "Manteca", "Azúcar" }, new[] { "Flour", "Butter", "Sugar" }, new[] { 600, 200, 100 }, 220),
		new Receta("magdalenas", "muffins", new[] { "Harina", "Azúcar", "Manteca" }, new[] { "Flour", "Sugar", "Butter" }, new[] { 300, 200, 100 }, 180),
		new Receta("galletitas", "cookies", new[] { "Harina", "Manteca", "Azúcar" }, new[] { "Flour", "Butter", "Sugar" }, new[] { 400, 200, 100 }, 160)
	};

	private static readonly int[] porcionesPosibles = { 6, 8, 10, 12 };

	private int cual;
	private int porciones;
	private readonly int[] puesto = { 0, 0, 0 };
	private int horno = 100;

	private void Awake()
	{
		cual = Random.Range(0, recetas.Length);
		porciones = porcionesPosibles[Random.Range(0, porcionesPosibles.Length)];
	}

	// Los tres pesos en gramos y la temperatura.
	public int[] Solucion()
	{
		Receta r = recetas[cual];
		return new[] { r.gramos[0] * porciones / 4, r.gramos[1] * porciones / 4, r.gramos[2] * porciones / 4, r.horno };
	}

	public override string Titulo()
	{
		return T("Alimentos: la receta de hoy", "Food: today's recipe");
	}

	public override string Consigna()
	{
		return T("Hoy hay que hacer " + recetas[cual].es + " para " + porciones + " personas. Pesá cada ingrediente, poné la temperatura del horno y mandalo a cocinar.",
			"Today we need " + recetas[cual].en + " for " + porciones + " people. Weigh each ingredient, set the oven and start baking.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		Receta r = recetas[cual];
		for (int i = 0; i < 3; i++)
		{
			int k = i;
			Fila(hoja, "Ingrediente" + (i + 1), Ajustes.Ingles ? r.ingredients[i] : r.ingredientes[i], puesto[i] + " g", i * 122f, new[] { -250, -50, 50, 250 }, d => { puesto[k] = Mathf.Clamp(puesto[k] + d, 0, 3000); });
		}
		Fila(hoja, "Horno", T("Horno", "Oven"), horno + " °C", 366f, new[] { -20, 20 }, d => { horno = Mathf.Clamp(horno + d, 60, 300); });
		pantalla.Boton(hoja, "Hornear", T("HORNEAR", "BAKE"), 290f, 510f, 380f, 74f, Hornear, new Color(0.15f, 0.42f, 0.22f), 31);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Fila(RectTransform hoja, string nombre, string texto, string valor, float y, int[] pasos, System.Action<int> cambia)
	{
		pantalla.Texto(hoja, texto, 0f, y, 330f, 92f, 29, TextAnchor.MiddleLeft, PantallaAcertijo.Papel);
		int mitad = pasos.Length / 2;
		for (int i = 0; i < pasos.Length; i++)
		{
			int d = pasos[i];
			float x = i < mitad ? 530f - (mitad - i) * 96f : 740f + (i - mitad) * 96f;
			pantalla.Boton(hoja, nombre + (d > 0 ? "+" : "") + d, (d > 0 ? "+" : "") + d, x, y + 16f, 90f, 60f, () => { Clic(); cambia(d); pantalla.Redibujar(); });
		}
		RectTransform visor = pantalla.Caja(hoja, "Visor", 538f, y + 10f, 194f, 72f, new Color(0.03f, 0.09f, 0.04f));
		pantalla.Texto(visor, valor, 0f, 0f, 194f, 72f, 34, TextAnchor.MiddleCenter, new Color(0.45f, 1f, 0.5f));
	}

	private void Hornear()
	{
		int[] s = Solucion();
		Receta r = recetas[cual];
		for (int i = 0; i < 3; i++)
		{
			if (puesto[i] != s[i])
			{
				bool falta = puesto[i] < s[i];
				Mal("Salió mal: " + (falta ? "le falta " : "le sobra ") + r.ingredientes[i].ToLower() + ". La receta es para 4 y hoy son " + porciones,
					"It came out wrong: " + (falta ? "not enough " : "too much ") + r.ingredients[i].ToLower() + ". The recipe serves 4 and today there are " + porciones);
				return;
			}
		}
		if (horno != s[3])
		{
			Mal(horno < s[3] ? "La masa está bien, pero quedó cruda: el horno estaba frío" : "La masa está bien, pero se quemó: el horno estaba muy fuerte",
				horno < s[3] ? "The dough is right, but it came out raw: the oven was too cold" : "The dough is right, but it burned: the oven was too hot");
			return;
		}
		Bien();
	}
}
