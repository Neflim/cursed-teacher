using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

// Alimentos: llego la mercaderia. Hay que guardar cada cosa donde va y tirar lo que no sirve.
public class AcertijoHeladera : Acertijo
{
	private const int Cuantos = 6;
	private const int Tirar = 3;

	private class Producto
	{
		public string es, en;

		// 0 = freezer, 1 = heladera, 2 = estante.
		public int lugar;
		public bool lata;

		public Producto(string es, string en, int lugar, bool lata = false)
		{
			this.es = es;
			this.en = en;
			this.lugar = lugar;
			this.lata = lata;
		}
	}

	private static readonly Producto[] productos =
	{
		new Producto("Hamburguesas congeladas", "Frozen burgers", 0), new Producto("Espinaca congelada", "Frozen spinach", 0), new Producto("Helado", "Ice cream", 0),
		new Producto("Leche", "Milk", 1), new Producto("Yogur", "Yogurt", 1), new Producto("Queso", "Cheese", 1), new Producto("Manteca", "Butter", 1), new Producto("Carne picada", "Minced meat", 1),
		new Producto("Harina", "Flour", 2), new Producto("Azúcar", "Sugar", 2), new Producto("Fideos", "Pasta", 2), new Producto("Arroz", "Rice", 2),
		new Producto("Lata de tomate", "Canned tomatoes", 2, true), new Producto("Lata de arvejas", "Canned peas", 2, true)
	};

	private class Caja
	{
		public Producto producto;
		public DateTime vence;
		public bool enMalEstado;
		public int grados;
		public int elegido = -1;
	}

	private DateTime hoy;
	private readonly List<Caja> cajas = new List<Caja>();

	private void Awake()
	{
		// En la mitad del ano, para que ninguna fecha pase al ano siguiente.
		hoy = new DateTime(2026, 3, 10).AddDays(Random.Range(0, 180));
		int[] deCada = { Random.Range(1, 3), 2, 0 };
		deCada[2] = Cuantos - deCada[0] - deCada[1];
		for (int lugar = 0; lugar < 3; lugar++)
		{
			List<Producto> hay = new List<Producto>(Array.FindAll(productos, p => p.lugar == lugar));
			for (int i = 0; i < deCada[lugar]; i++)
			{
				Producto p = hay[Random.Range(0, hay.Count)];
				hay.Remove(p);
				Caja c = new Caja { producto = p, vence = hoy.AddDays(Random.Range(6, 90)), grados = lugar == 0 ? -18 : Random.Range(2, 6) };
				cajas.Insert(Random.Range(0, cajas.Count + 1), c);
			}
		}
		// Una vencida y otra en mal estado.
		int vencida = Random.Range(0, Cuantos);
		int mala = (vencida + Random.Range(1, Cuantos)) % Cuantos;
		cajas[vencida].vence = hoy.AddDays(-Random.Range(1, 25));
		cajas[mala].enMalEstado = true;
		cajas[mala].grados = Random.Range(14, 22);
	}

	// Donde va cada cosa: 0 freezer, 1 heladera, 2 estante, 3 tirar.
	public int[] Solucion()
	{
		int[] s = new int[Cuantos];
		for (int i = 0; i < Cuantos; i++)
		{
			s[i] = cajas[i].enMalEstado || cajas[i].vence < hoy ? Tirar : cajas[i].producto.lugar;
		}
		return s;
	}

	private static string Fecha(DateTime d)
	{
		return d.Day.ToString("00") + "/" + d.Month.ToString("00");
	}

	private static string Etiqueta(Caja c)
	{
		string estado;
		if (c.producto.lugar == 2)
		{
			estado = c.producto.lata ? (c.enMalEstado ? T("lata hinchada", "swollen can") : T("lata sana", "can in good shape"))
				: (c.enMalEstado ? T("bolsa rota", "torn bag") : T("bolsa cerrada", "sealed bag"));
		}
		else if (c.producto.lugar == 0 && c.enMalEstado)
		{
			estado = T("llegó descongelado", "arrived thawed");
		}
		else
		{
			estado = T("llegó a ", "arrived at ") + c.grados + " °C";
		}
		return T("Vence ", "Best before ") + Fecha(c.vence) + "   -   " + estado;
	}

	public override string Titulo()
	{
		return T("Alimentos: llegó la mercadería", "Food: the delivery is here");
	}

	public override string Consigna()
	{
		return T("Hoy es " + Fecha(hoy) + " (día/mes). Mirá cada etiqueta y decidí dónde se guarda, o si hay que tirarla.",
			"Today is " + Fecha(hoy) + " (day/month). Read each label and decide where it goes, or whether to throw it away.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		string[] lugares = { "Freezer", T("Heladera", "Fridge"), T("Estante", "Shelf"), T("Tirar", "Bin") };
		for (int i = 0; i < Cuantos; i++)
		{
			int k = i;
			Caja c = cajas[i];
			float y = i * 84f;
			pantalla.Texto(hoja, Ajustes.Ingles ? c.producto.en : c.producto.es, 0f, y, 470f, 40f, 30, TextAnchor.MiddleLeft, PantallaAcertijo.Papel);
			pantalla.Texto(hoja, Etiqueta(c), 0f, y + 38f, 480f, 34f, 22, TextAnchor.MiddleLeft, new Color(0.72f, 0.76f, 0.7f));
			for (int j = 0; j < 4; j++)
			{
				int donde = j;
				Color fondo = c.elegido != j ? PantallaAcertijo.Gris : j == Tirar ? new Color(0.55f, 0.18f, 0.14f) : new Color(0.12f, 0.42f, 0.2f);
				pantalla.Boton(hoja, "Caja" + i + "-" + j, lugares[j], 486f + j * 122f, y + 3f, 116f, 66f, () => { Clic(); c.elegido = donde; pantalla.Redibujar(); }, fondo, 23);
			}
		}
		pantalla.Boton(hoja, "Guardar", T("GUARDAR TODO", "PUT IT AWAY"), 290f, 522f, 380f, 74f, Terminar, new Color(0.15f, 0.42f, 0.22f), 30);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Terminar()
	{
		int[] s = Solucion();
		int bien = 0;
		for (int i = 0; i < Cuantos; i++)
		{
			if (cajas[i].elegido < 0)
			{
				Mal("Todavía quedan cosas sin guardar", "Some things still need a place", false);
				return;
			}
			bien += cajas[i].elegido == s[i] ? 1 : 0;
		}
		if (bien == Cuantos)
		{
			Bien();
			return;
		}
		Mal(bien == 1 ? "Hay 1 bien de " + Cuantos : "Hay " + bien + " bien de " + Cuantos, bien + " of " + Cuantos + " are right");
	}
}
