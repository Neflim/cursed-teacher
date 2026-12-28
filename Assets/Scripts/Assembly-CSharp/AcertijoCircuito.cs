using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Turismo: armar el circuito que pidio un grupo, marcando los destinos en el mapa en orden.
public class AcertijoCircuito : Acertijo
{
	[Tooltip("Mapa de la Argentina (720 x 1024)")]
	public Texture mapa;

	private const int Paradas = 4;

	private class Destino
	{
		public string nombre;
		public Vector2 punto;
		public string es, en;

		public Destino(string nombre, float x, float y, string es, string en)
		{
			this.nombre = nombre;
			punto = new Vector2(x, y);
			this.es = es;
			this.en = en;
		}
	}

	// Lo que pide el grupo. Los datos para saber cual es cada lugar estan en la lamina.
	private static readonly Destino[] destinos =
	{
		new Destino("Salta", 317f, 130f, "Subir a un tren que llega hasta las nubes", "Ride a train that climbs up to the clouds"),
		new Destino("Iguazú", 577f, 150f, "Mojarnos con las cataratas en plena selva", "Get wet at the waterfalls in the jungle"),
		new Destino("Córdoba", 357f, 290f, "Caminar por una manzana de los jesuitas", "Walk around an old Jesuit block"),
		new Destino("Mendoza", 242f, 360f, "Ver el cerro más alto de América", "See the highest mountain in the Americas"),
		new Destino("Buenos Aires", 492f, 410f, "Escuchar tango y sacarnos una foto con el Obelisco", "Hear some tango and take a photo at the Obelisk"),
		new Destino("Mar del Plata", 487f, 480f, "Comer alfajores mirando a los lobos marinos", "Eat alfajores while watching the sea lions"),
		new Destino("Bariloche", 224f, 610f, "Probar chocolate al lado del Nahuel Huapi", "Taste chocolate by the Nahuel Huapi lake"),
		new Destino("El Calafate", 237f, 820f, "Ver cómo se rompe un glaciar", "Watch a glacier break apart"),
		new Destino("Ushuaia", 327f, 935f, "Llegar a la ciudad del fin del mundo", "Reach the city at the end of the world")
	};

	private readonly int[] pedido = new int[Paradas];
	private readonly int[] elegido = { -1, -1, -1, -1 };

	private void Awake()
	{
		List<int> l = new List<int>();
		for (int i = 0; i < destinos.Length; i++)
		{
			l.Insert(Random.Range(0, l.Count + 1), i);
		}
		for (int i = 0; i < Paradas; i++)
		{
			pedido[i] = l[i];
		}
	}

	public string[] Solucion()
	{
		string[] s = new string[Paradas];
		for (int i = 0; i < Paradas; i++)
		{
			s[i] = destinos[pedido[i]].nombre;
		}
		return s;
	}

	public override string Titulo()
	{
		return T("Turismo: el circuito del grupo", "Tourism: the group's tour");
	}

	public override string Consigna()
	{
		return T("El grupo dejó anotado qué quiere hacer, en orden. Marcá en el mapa a dónde los llevás. Si te equivocás, tocá un renglón para borrarlo.",
			"The group wrote down what they want to do, in order. Mark on the map where you take them. Click a line to clear it.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		const float e = 0.605f;
		RectTransform m = pantalla.Caja(hoja, "Mapa", 0f, 0f, 720f * e, 1024f * e, Color.clear);
		RawImage r = m.gameObject.AddComponent<RawImage>();
		r.texture = mapa;
		r.raycastTarget = false;
		for (int i = 0; i < destinos.Length; i++)
		{
			int cual = i;
			Destino d = destinos[i];
			bool usado = System.Array.IndexOf(elegido, i) >= 0;
			bool izquierda = d.punto.x < 260f;
			const float ancho = 126f;
			// Iguazu esta contra el borde: su nombre va abajo del punto.
			bool borde = d.punto.x > 560f;
			pantalla.Caja(m, "Punto", d.punto.x * e - 6f, d.punto.y * e - 6f, 12f, 12f, usado ? new Color(0.1f, 0.5f, 0.2f) : new Color(0.75f, 0.1f, 0.1f));
			pantalla.Boton(m, d.nombre, d.nombre, izquierda ? d.punto.x * e - ancho - 10f : borde ? d.punto.x * e - 44f : d.punto.x * e + 10f, d.punto.y * e + (borde ? 10f : -16f), ancho, 32f, () => Marcar(cual), usado ? new Color(0.12f, 0.42f, 0.2f) : new Color(0.16f, 0.2f, 0.3f), 19);
		}
		for (int i = 0; i < Paradas; i++)
		{
			int cual = i;
			float y = i * 104f;
			pantalla.Texto(hoja, (i + 1) + ". " + T(destinos[pedido[i]].es, destinos[pedido[i]].en), 470f, y, 500f, 50f, 24, TextAnchor.MiddleLeft, PantallaAcertijo.Papel);
			pantalla.Boton(hoja, "Parada" + (i + 1), elegido[i] < 0 ? "- - -" : destinos[elegido[i]].nombre, 498f, y + 50f, 380f, 44f, () => Sacar(cual), elegido[i] < 0 ? new Color(0.1f, 0.11f, 0.13f) : PantallaAcertijo.Gris, 24);
		}
		pantalla.Boton(hoja, "Confirmar", T("CONFIRMAR EL CIRCUITO", "CONFIRM THE TOUR"), 498f, 440f, 380f, 70f, Confirmar, new Color(0.15f, 0.42f, 0.22f));
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Marcar(int cual)
	{
		int libre = System.Array.IndexOf(elegido, -1);
		if (libre < 0 || System.Array.IndexOf(elegido, cual) >= 0)
		{
			return;
		}
		Clic();
		elegido[libre] = cual;
		pantalla.Redibujar();
	}

	private void Sacar(int parada)
	{
		if (elegido[parada] >= 0)
		{
			Clic();
			elegido[parada] = -1;
			pantalla.Redibujar();
		}
	}

	private void Confirmar()
	{
		int bien = 0;
		for (int i = 0; i < Paradas; i++)
		{
			if (elegido[i] < 0)
			{
				Mal("Todavía faltan destinos", "Some stops are still missing", false);
				return;
			}
			bien += elegido[i] == pedido[i] ? 1 : 0;
		}
		if (bien == Paradas)
		{
			Bien();
			return;
		}
		Mal(bien == 1 ? "El grupo no está conforme: hay 1 parada bien de " + Paradas : "El grupo no está conforme: hay " + bien + " paradas bien de " + Paradas,
			"The group is not happy: " + bien + " of " + Paradas + " stops are right");
	}
}
