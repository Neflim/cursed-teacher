using System.Collections.Generic;
using UnityEngine;

// Turismo: combinar tres micros para una excursion de un dia, cumpliendo lo que pidio el grupo.
// Los horarios son inventados para el juego y estan en la lamina "Horarios de micros".
public class AcertijoMicros : Acertijo
{
	// Todo en minutos desde las 0 horas.
	private static readonly int[][] salidas =
	{
		new[] { 420, 480, 540, 600 },
		new[] { 630, 720, 810, 900 },
		new[] { 930, 1020, 1110, 1200 }
	};

	private static readonly int[] tarda = { 60, 60, 120 };

	private static readonly int[] desdePosibles = { 390, 450, 510, 570 };
	private static readonly int[] estadias = { 60, 90, 120, 150, 180, 210, 240 };
	private static readonly int[] hastaPosibles = { 1080, 1170, 1260, 1350 };

	// Lo que pide el grupo: no salir antes de, cuanto en cada pueblo, y volver antes de.
	private int desde, enLujan, enAreco, hasta;
	private readonly int[] solucion = new int[3];
	private readonly int[] elegido = { 0, 0, 0 };

	private void Awake()
	{
		// Todos los pedidos que tienen una sola respuesta, y que no es la que ya viene puesta.
		List<int[]> sirven = new List<int[]>();
		foreach (int d in desdePosibles)
		{
			foreach (int l in estadias)
			{
				foreach (int a in estadias)
				{
					foreach (int h in hastaPosibles)
					{
						int cuantas = 0, cual = 0;
						for (int c = 0; c < 64; c++)
						{
							if (Falla(c / 16, c / 4 % 4, c % 4, d, l, a, h) == 0)
							{
								cuantas++;
								cual = c;
							}
						}
						if (cuantas == 1 && cual != 0)
						{
							sirven.Add(new[] { d, l, a, h, cual });
						}
					}
				}
			}
		}
		int[] s = sirven[Random.Range(0, sirven.Count)];
		desde = s[0];
		enLujan = s[1];
		enAreco = s[2];
		hasta = s[3];
		solucion[0] = s[4] / 16;
		solucion[1] = s[4] / 4 % 4;
		solucion[2] = s[4] % 4;
	}

	// 0 = cumple todo. Si no, que es lo primero que no cumple.
	private static int Falla(int i, int j, int k, int d, int l, int a, int h)
	{
		int estaEnLujan = salidas[1][j] - salidas[0][i] - tarda[0];
		int estaEnAreco = salidas[2][k] - salidas[1][j] - tarda[1];
		return salidas[0][i] < d ? 1 : estaEnLujan < l ? 2 : estaEnAreco < a ? 3 : salidas[2][k] + tarda[2] > h ? 4 : 0;
	}

	public int[] Solucion()
	{
		return solucion;
	}

	public override string Titulo()
	{
		return T("Turismo: la excursión", "Tourism: the day trip");
	}

	public override string Consigna()
	{
		return T("Un grupo sale de excursión a Luján y a San Antonio de Areco, y vuelve en el día. Elegí los tres micros para que se cumpla todo lo que pidieron.",
			"A group is taking a day trip to Luján and San Antonio de Areco. Choose the three buses so that everything they asked for works out.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		string[] pedido =
		{
			T("No quieren salir antes de las " + Hora(desde), "They don't want to leave before " + Hora(desde)),
			T("En Luján quieren estar por lo menos " + Rato(enLujan), "In Luján they want at least " + Rato(enLujan)),
			T("En Areco quieren estar por lo menos " + Rato(enAreco), "In Areco they want at least " + Rato(enAreco)),
			T("Tienen que estar de vuelta a las " + Hora(hasta) + ", como muy tarde", "They must be back by " + Hora(hasta))
		};
		for (int i = 0; i < pedido.Length; i++)
		{
			pantalla.Caja(hoja, "Punto", 6f, i * 48f + 19f, 10f, 10f, PantallaAcertijo.Verde);
			pantalla.Texto(hoja, pedido[i], 32f, i * 48f, 930f, 48f, 28, TextAnchor.MiddleLeft, PantallaAcertijo.Papel);
		}
		string[] tramos = { T("De la escuela a Luján", "From school to Luján"), T("De Luján a Areco", "From Luján to Areco"), T("De Areco a la escuela", "From Areco to school") };
		for (int i = 0; i < 3; i++)
		{
			int k = i;
			float y = 216f + i * 96f;
			pantalla.Texto(hoja, tramos[i], 32f, y, 460f, 76f, 31, TextAnchor.MiddleLeft, new Color(0.7f, 0.85f, 1f));
			pantalla.Boton(hoja, "Micro" + (i + 1) + "-", "<", 520f, y, 76f, 76f, () => Cambiar(k, -1), null, 36);
			RectTransform r = pantalla.Caja(hoja, "Hora", 604f, y, 200f, 76f, new Color(0.03f, 0.09f, 0.04f));
			pantalla.Texto(r, Hora(salidas[i][elegido[i]]), 0f, 0f, 200f, 76f, 40, TextAnchor.MiddleCenter, new Color(0.45f, 1f, 0.5f));
			pantalla.Boton(hoja, "Micro" + (i + 1) + "+", ">", 812f, y, 76f, 76f, () => Cambiar(k, 1), null, 36);
		}
		pantalla.Boton(hoja, "Reservar", T("RESERVAR LOS PASAJES", "BOOK THE TICKETS"), 290f, 516f, 400f, 74f, Reservar, new Color(0.15f, 0.42f, 0.22f), 29);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private static string Hora(int minutos)
	{
		return minutos / 60 + ":" + (minutos % 60).ToString("00");
	}

	private static string Rato(int minutos)
	{
		return minutos / 60 + (minutos % 60 == 0 ? " h" : " h " + minutos % 60);
	}

	private void Cambiar(int tramo, int paso)
	{
		Clic();
		elegido[tramo] = (elegido[tramo] + paso + 4) % 4;
		pantalla.Redibujar();
	}

	private void Reservar()
	{
		int sale = salidas[0][elegido[0]];
		int lujan = salidas[1][elegido[1]] - sale - tarda[0];
		int areco = salidas[2][elegido[2]] - salidas[1][elegido[1]] - tarda[1];
		int vuelve = salidas[2][elegido[2]] + tarda[2];
		switch (Falla(elegido[0], elegido[1], elegido[2], desde, enLujan, enAreco, hasta))
		{
			case 0:
				Bien();
				break;
			case 1:
				Mal("Salen a las " + Hora(sale) + ": es demasiado temprano para el grupo", "They leave at " + Hora(sale) + ": too early for the group");
				break;
			case 2:
				Quejarse("Luján", lujan);
				break;
			case 3:
				Quejarse("Areco", areco);
				break;
			default:
				Mal("Vuelven a las " + Hora(vuelve) + ": es demasiado tarde", "They get back at " + Hora(vuelve) + ": too late");
				break;
		}
	}

	private void Quejarse(string pueblo, int rato)
	{
		if (rato < 0)
		{
			Mal("Cuando llegan a " + pueblo + ", ese micro ya se fue", "By the time they get to " + pueblo + ", that bus is gone");
		}
		else
		{
			Mal("En " + pueblo + " se quedan " + Rato(rato) + ": es poco para el grupo", "They get " + Rato(rato) + " in " + pueblo + ": not enough for the group");
		}
	}
}
