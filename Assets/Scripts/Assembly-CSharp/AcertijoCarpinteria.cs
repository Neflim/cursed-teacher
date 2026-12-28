using UnityEngine;

// Taller de carpinteria: calcular el largo de las maderas para una mesa, descontando el espesor de las otras piezas.
public class AcertijoCarpinteria : Acertijo
{
	private int ancho, alto, tapa, pata, vuelo;
	private readonly int[] corte = { 500, 500, 500 };

	private void Awake()
	{
		ancho = Random.Range(6, 11) * 100;
		alto = Random.Range(70, 80) * 10;
		tapa = Random.Range(0, 2) == 0 ? 20 : 30;
		pata = Random.Range(0, 2) == 0 ? 40 : 50;
		vuelo = Random.Range(2, 6) * 10;
	}

	// Largo de la tapa, de las patas y del travesano, en milimetros.
	public int[] Solucion()
	{
		return new[] { ancho + 2 * vuelo, alto - tapa, ancho - 2 * pata };
	}

	public override string Titulo()
	{
		return T("Taller: cortar las maderas", "Workshop: cutting the wood");
	}

	public override string Consigna()
	{
		return T("Hay que cortar tres maderas para esta mesa. Mirá el plano, calculá cuánto mide cada una en milímetros y cortá.",
			"We need to cut three pieces for this table. Read the plan, work out the length of each one in millimetres, and cut.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		// Vista de frente, a escala.
		RectTransform plano = pantalla.Caja(hoja, "Plano", 0f, 0f, 480f, 616f, new Color(0.08f, 0.2f, 0.34f));
		Color t = new Color(0.8f, 0.9f, 1f), relleno = new Color(0.62f, 0.45f, 0.27f);
		float e = 0.33f, x0 = 240f - ancho * e / 2f, piso = 430f, arriba = piso - alto * e;
		pantalla.Texto(plano, T("PLANO DE LA MESA (de frente)", "TABLE PLAN (front view)"), 0f, 10f, 480f, 40f, 23, TextAnchor.MiddleCenter, t);
		float gp = pata * e * 1.4f, gt = tapa * e * 1.8f;
		pantalla.Caja(plano, "Tapa", x0 - vuelo * e, arriba, (ancho + 2 * vuelo) * e, gt, relleno);
		pantalla.Caja(plano, "Pata", x0, arriba + gt, gp, piso - arriba - gt, relleno * 0.85f + Color.black * 0.15f);
		pantalla.Caja(plano, "Pata", x0 + ancho * e - gp, arriba + gt, gp, piso - arriba - gt, relleno * 0.85f + Color.black * 0.15f);
		pantalla.Caja(plano, "Travesano", x0 + gp, arriba + gt + 70f, ancho * e - 2f * gp, 20f, relleno * 0.7f + Color.black * 0.3f);
		pantalla.Caja(plano, "Cota", x0, piso + 22f, ancho * e, 2f, t);
		pantalla.Texto(plano, T("de pata a pata, por afuera: ", "outside of leg to leg: ") + ancho, 0f, piso + 26f, 480f, 36f, 21, TextAnchor.MiddleCenter, t);
		pantalla.Caja(plano, "Cota", 22f, arriba, 2f, alto * e, t);
		pantalla.Texto(plano, T("alto total: ", "total height: ") + alto, 8f, arriba - 44f, 260f, 34f, 21, TextAnchor.MiddleLeft, t);
		pantalla.Texto(plano, T("espesor de la tapa: ", "top thickness: ") + tapa + "\n" + T("ancho de cada pata: ", "width of each leg: ") + pata + "\n" + T("la tapa sobresale de cada lado: ", "top overhang on each side: ") + vuelo, 24f, piso + 72f, 440f, 106f, 22, TextAnchor.UpperLeft, t);

		string[] n = Ajustes.Ingles ? new[] { "Top", "Legs", "Crossbar\n(between the legs)" } : new[] { "Tapa", "Patas", "Travesaño\n(entre las patas)" };
		for (int i = 0; i < 3; i++)
		{
			int k = i;
			float y = i * 160f;
			pantalla.Texto(hoja, n[i], 505f, y, 440f, 62f, 26, TextAnchor.MiddleLeft, PantallaAcertijo.Papel);
			RectTransform visor = pantalla.Caja(hoja, "Visor", 665f, y + 66f, 144f, 62f, new Color(0.03f, 0.09f, 0.04f));
			pantalla.Texto(visor, corte[i].ToString(), 0f, 0f, 144f, 62f, 32, TextAnchor.MiddleCenter, new Color(0.45f, 1f, 0.5f));
			foreach (int d in new[] { -100, -10, 10, 100 })
			{
				int paso = d;
				float x = d == -100 ? 505f : d == -10 ? 583f : d == 10 ? 817f : 895f;
				pantalla.Boton(hoja, "Corte" + (i + 1) + (d > 0 ? "+" : "") + d, (d > 0 ? "+" : "") + d, x, y + 67f, 72f, 60f, () => { Clic(); corte[k] = Mathf.Clamp(corte[k] + paso, 100, 1500); pantalla.Redibujar(); }, null, 23);
			}
		}
		pantalla.Boton(hoja, "Cortar", T("CORTAR", "CUT"), 560f, 510f, 340f, 74f, Cortar, new Color(0.15f, 0.42f, 0.22f), 31);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Cortar()
	{
		int[] s = Solucion();
		string[] es = { "La tapa", "La pata", "El travesaño" }, en = { "The top", "The leg", "The crossbar" };
		string[] porque = { "acordate de lo que sobresale de cada lado", "acordate de que la tapa va apoyada arriba", "acordate de descontar las dos patas" };
		string[] why = { "remember the overhang on each side", "remember the top sits on it", "remember to take away both legs" };
		for (int i = 0; i < 3; i++)
		{
			if (corte[i] != s[i])
			{
				bool corta = corte[i] < s[i];
				Mal(es[i] + (i == 2 ? (corta ? " quedó corto" : " quedó largo") : (corta ? " quedó corta" : " quedó larga")) + ": " + porque[i], en[i] + (corta ? " came out short: " : " came out long: ") + why[i]);
				return;
			}
		}
		Bien();
	}
}
