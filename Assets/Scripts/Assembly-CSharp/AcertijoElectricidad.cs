using System.Collections.Generic;
using UnityEngine;

// Taller de electricidad: conectar los cinco cables del motor trifasico segun el codigo de colores.
public class AcertijoElectricidad : Acertijo
{
	private const int Cables = 5;

	private static readonly string[] coloresEs = { "Marrón", "Negro", "Rojo", "Celeste", "Verde y amarillo" };
	private static readonly string[] coloresEn = { "Brown", "Black", "Red", "Light blue", "Green and yellow" };
	private static readonly string[] bornesEs = { "Fase R", "Fase S", "Fase T", "Neutro N", "Tierra" };
	private static readonly string[] bornesEn = { "Phase R", "Phase S", "Phase T", "Neutral N", "Ground" };

	private static readonly Color[] tonos =
	{
		new Color(0.45f, 0.26f, 0.12f), new Color(0.03f, 0.03f, 0.03f), new Color(0.8f, 0.1f, 0.08f), new Color(0.35f, 0.72f, 0.95f), new Color(0.15f, 0.6f, 0.2f)
	};

	// En que orden aparecen, para que no sea siempre igual.
	private int[] ordenCables, ordenBornes;

	// Que cable esta en cada borne (-1 = ninguno). El cable i va en el borne i.
	private readonly int[] conectado = { -1, -1, -1, -1, -1 };
	private int enLaMano = -1;

	private void Awake()
	{
		ordenCables = Mezcla();
		ordenBornes = Mezcla();
	}

	private static int[] Mezcla()
	{
		List<int> l = new List<int>();
		for (int i = 0; i < Cables; i++)
		{
			l.Insert(Random.Range(0, l.Count + 1), i);
		}
		return l.ToArray();
	}

	public override string Titulo()
	{
		return T("Taller: conectar el torno", "Workshop: wiring the lathe");
	}

	public override string Consigna()
	{
		return T("El motor es trifásico. Tocá un cable y después el borne donde va. Cuando estén los cinco, probá la conexión.",
			"It's a three-phase motor. Click a wire, then the terminal where it goes. When all five are in place, test it.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		pantalla.Caja(hoja, "Tablero", 0f, 0f, 950f, 500f, new Color(0.42f, 0.31f, 0.2f));
		for (int i = 0; i < Cables; i++)
		{
			int cable = ordenCables[i];
			float y = 20f + i * 95f;
			bool puesto = System.Array.IndexOf(conectado, cable) >= 0;
			pantalla.Boton(hoja, "Cable " + coloresEs[cable], T(coloresEs[cable], coloresEn[cable]), 20f, y, 240f, 70f, () => Tomar(cable), cable == enLaMano ? new Color(0.5f, 0.42f, 0.1f) : PantallaAcertijo.Gris, 24);
			Cable(hoja, new Vector2(262f, y + 35f), new Vector2(puesto || cable == enLaMano ? 310f : 340f, y + 35f), cable);
		}
		for (int i = 0; i < Cables; i++)
		{
			int borne = ordenBornes[i];
			float y = 20f + i * 95f;
			pantalla.Boton(hoja, "Borne " + bornesEs[borne], T(bornesEs[borne], bornesEn[borne]), 700f, y, 230f, 70f, () => Conectar(borne), new Color(0.3f, 0.31f, 0.34f), 26);
			pantalla.Caja(hoja, "Tornillo", 676f, y + 25f, 20f, 20f, new Color(0.75f, 0.7f, 0.5f));
			if (conectado[borne] >= 0)
			{
				int fila = System.Array.IndexOf(ordenCables, conectado[borne]);
				Cable(hoja, new Vector2(310f, 20f + fila * 95f + 35f), new Vector2(686f, y + 35f), conectado[borne]);
			}
		}
		pantalla.Boton(hoja, "Desconectar", T("Desconectar todo", "Unplug everything"), 0f, 520f, 300f, 74f, Desconectar, new Color(0.30f, 0.16f, 0.15f));
		pantalla.Boton(hoja, "Probar", T("PROBAR", "TEST"), 620f, 520f, 330f, 74f, Probar, new Color(0.15f, 0.42f, 0.22f), 31);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Cable(RectTransform hoja, Vector2 a, Vector2 b, int cual)
	{
		pantalla.Linea(hoja, a, b, 13f, tonos[cual]);
		if (cual == 4)
		{
			pantalla.Linea(hoja, a, b, 5f, new Color(0.98f, 0.85f, 0.1f));
		}
	}

	private void Tomar(int cable)
	{
		Clic();
		int ya = System.Array.IndexOf(conectado, cable);
		if (ya >= 0)
		{
			conectado[ya] = -1;
		}
		enLaMano = enLaMano == cable ? -1 : cable;
		pantalla.Redibujar();
	}

	private void Conectar(int borne)
	{
		if (enLaMano < 0)
		{
			pantalla.Decir(T("Primero elegí un cable", "Pick a wire first"), true);
			return;
		}
		Clic();
		conectado[borne] = enLaMano;
		enLaMano = -1;
		pantalla.Redibujar();
	}

	private void Desconectar()
	{
		Clic();
		for (int i = 0; i < Cables; i++)
		{
			conectado[i] = -1;
		}
		enLaMano = -1;
		pantalla.Redibujar();
	}

	private void Probar()
	{
		int mal = 0;
		for (int i = 0; i < Cables; i++)
		{
			if (conectado[i] < 0)
			{
				Mal("Falta conectar algún cable", "Some wires are not connected yet", false);
				return;
			}
			mal += conectado[i] == i ? 0 : 1;
		}
		if (mal == 0)
		{
			Bien();
			return;
		}
		Mal("¡Chispazo! Hay " + mal + " cables en el borne equivocado. Mirá el código de colores", "Sparks! " + mal + " wires are in the wrong terminal. Check the colour code");
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.chispazo : null, 1f);
	}
}
