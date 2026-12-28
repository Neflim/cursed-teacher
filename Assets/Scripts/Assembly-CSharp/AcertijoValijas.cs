using System.Collections.Generic;
using UnityEngine;

// Turismo: cuatro valijas quedaron en el camino. Hay que leer la etiqueta y mandarlas a la ciudad que sigue.
public class AcertijoValijas : Acertijo
{
	private const int Cuantas = 4;

	private static readonly string[] codigos = { "AEP", "BRC", "COR", "FTE", "IGR", "MDQ", "MDZ", "SLA", "USH" };

	private static readonly string[] ciudades = { "Buenos Aires", "Bariloche", "Córdoba", "El Calafate", "Iguazú", "Mar del Plata", "Mendoza", "Salta", "Ushuaia" };

	private static readonly Color[] tonos = { new Color(0.62f, 0.18f, 0.16f), new Color(0.16f, 0.36f, 0.58f), new Color(0.78f, 0.56f, 0.14f), new Color(0.2f, 0.45f, 0.26f) };

	private class Valija
	{
		// Los cuatro aeropuertos del viaje, en orden.
		public List<int> viaje = new List<int>();

		// En cual quedo (0 a 2) y en que orden estan escritos los tramos.
		public int quedo;
		public List<int> tramos = new List<int>();

		public int elegida = -1;
	}

	private readonly Valija[] valijas = new Valija[Cuantas];

	private void Awake()
	{
		for (int i = 0; i < Cuantas; i++)
		{
			Valija v = new Valija();
			while (v.viaje.Count < 4)
			{
				int c = Random.Range(0, codigos.Length);
				if (!v.viaje.Contains(c))
				{
					v.viaje.Add(c);
				}
			}
			for (int t = 0; t < 3; t++)
			{
				v.tramos.Insert(Random.Range(0, v.tramos.Count + 1), t);
			}
			v.quedo = Random.Range(0, 3);
			valijas[i] = v;
		}
	}

	// A que ciudad va cada valija, como posicion en la lista.
	public int[] Solucion()
	{
		int[] s = new int[Cuantas];
		for (int i = 0; i < Cuantas; i++)
		{
			s[i] = valijas[i].viaje[valijas[i].quedo + 1];
		}
		return s;
	}

	public override string Titulo()
	{
		return T("Turismo: las valijas perdidas", "Tourism: the lost suitcases");
	}

	public override string Consigna()
	{
		return T("Cuatro valijas quedaron en el camino. Fijate en qué aeropuerto está cada una y mandala a la ciudad que sigue en su viaje. Los vuelos de la etiqueta están desordenados.",
			"Four suitcases were left behind. See which airport each one is at and send it to the next city on its trip. The flights on the tag are out of order.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		for (int i = 0; i < Cuantas; i++)
		{
			int k = i;
			Valija v = valijas[i];
			float y = i * 122f;
			pantalla.Caja(hoja, "Manija", 26f, y + 6f, 38f, 12f, new Color(0.08f, 0.08f, 0.08f));
			pantalla.Caja(hoja, "Valija", 0f, y + 16f, 90f, 72f, tonos[i]);
			pantalla.Texto(hoja, T("Está en ", "It is at ") + codigos[v.viaje[v.quedo]], 112f, y + 2f, 440f, 46f, 31, TextAnchor.MiddleLeft, PantallaAcertijo.Papel);
			string vuelos = "";
			foreach (int t in v.tramos)
			{
				vuelos += (vuelos == "" ? "" : "      ") + codigos[v.viaje[t]] + " a " + codigos[v.viaje[t + 1]];
			}
			pantalla.Texto(hoja, Ajustes.Ingles ? vuelos.Replace(" a ", " to ") : vuelos, 112f, y + 50f, 470f, 42f, 23, TextAnchor.MiddleLeft, new Color(0.75f, 0.77f, 0.72f));
			pantalla.Boton(hoja, "Valija" + (i + 1) + "-", "<", 586f, y + 14f, 62f, 70f, () => Cambiar(k, -1), null, 34);
			RectTransform r = pantalla.Caja(hoja, "Ciudad", 654f, y + 14f, 244f, 70f, new Color(0.03f, 0.09f, 0.04f));
			pantalla.Texto(r, v.elegida < 0 ? "- - -" : ciudades[v.elegida], 0f, 0f, 244f, 70f, 28, TextAnchor.MiddleCenter, new Color(0.45f, 1f, 0.5f));
			pantalla.Boton(hoja, "Valija" + (i + 1) + "+", ">", 904f, y + 14f, 62f, 70f, () => Cambiar(k, 1), null, 34);
		}
		pantalla.Boton(hoja, "Mandar", T("MANDAR LAS VALIJAS", "SEND THE SUITCASES"), 290f, 510f, 380f, 74f, Mandar, new Color(0.15f, 0.42f, 0.22f), 29);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Cambiar(int cual, int paso)
	{
		Clic();
		Valija v = valijas[cual];
		int n = ciudades.Length;
		v.elegida = v.elegida < 0 ? (paso > 0 ? 0 : n - 1) : (v.elegida + paso + n) % n;
		pantalla.Redibujar();
	}

	private void Mandar()
	{
		int[] s = Solucion();
		int bien = 0;
		for (int i = 0; i < Cuantas; i++)
		{
			if (valijas[i].elegida < 0)
			{
				Mal("Todavía hay valijas sin destino", "Some suitcases still have no destination", false);
				return;
			}
			bien += valijas[i].elegida == s[i] ? 1 : 0;
		}
		if (bien == Cuantas)
		{
			Bien();
			return;
		}
		Mal(bien == 1 ? "Hay 1 valija bien de " + Cuantas : "Hay " + bien + " valijas bien de " + Cuantas, bien + " of " + Cuantas + " suitcases are right");
	}
}
