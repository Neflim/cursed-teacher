using System.Collections.Generic;
using UnityEngine;

// Alimentos: poner en orden los pasos de una elaboracion. Los pasos estan simplificados para el juego.
public class AcertijoPasos : Acertijo
{
	private class Producto
	{
		public string es, en;
		public string[] pasos, steps;

		public Producto(string es, string en, string[] pasos, string[] steps)
		{
			this.es = es;
			this.en = en;
			this.pasos = pasos;
			this.steps = steps;
		}
	}

	// En el orden correcto. Los consejos para deducirlo estan en la lamina "Consejos de elaboracion".
	private static readonly Producto[] productos =
	{
		new Producto("yogur", "yogurt",
			new[] { "Filtrar la leche", "Calentarla a 85 °C", "Enfriarla a 43 °C", "Agregarle el fermento", "Envasar y llevar a la estufa", "Guardar en la heladera" },
			new[] { "Strain the milk", "Heat it to 85 °C", "Cool it to 43 °C", "Add the starter culture", "Pour into jars and incubate", "Store in the fridge" }),
		new Producto("mermelada", "jam",
			new[] { "Lavar la fruta", "Pelarla y cortarla", "Mezclarla con el azúcar", "Cocinar hasta que espese", "Llenar los frascos", "Tapar y pegar la etiqueta" },
			new[] { "Wash the fruit", "Peel and chop it", "Mix it with the sugar", "Cook until it thickens", "Fill the jars", "Close and label them" }),
		new Producto("pan", "bread",
			new[] { "Pesar los ingredientes", "Amasar", "Dejar levar la masa", "Darle forma a los panes", "Hornear", "Enfriar y embolsar" },
			new[] { "Weigh the ingredients", "Knead", "Let the dough rise", "Shape the loaves", "Bake", "Cool down and bag" }),
		new Producto("queso fresco", "fresh cheese",
			new[] { "Pasteurizar la leche", "Agregarle el cuajo", "Cortar la cuajada", "Escurrir el suero", "Poner en el molde", "Salar" },
			new[] { "Pasteurise the milk", "Add the rennet", "Cut the curd", "Drain the whey", "Put it in the mould", "Salt it" })
	};

	private int cual;

	// En que orden aparecen los renglones, y en que orden los fue marcando.
	private readonly List<int> mezcla = new List<int>();
	private readonly List<int> marcados = new List<int>();

	private void Awake()
	{
		cual = Random.Range(0, productos.Length);
		do
		{
			mezcla.Clear();
			for (int i = 0; i < 6; i++)
			{
				mezcla.Insert(Random.Range(0, mezcla.Count + 1), i);
			}
		}
		while (mezcla[0] == 0 && mezcla[1] == 1);
	}

	public override string Titulo()
	{
		return T("Alimentos: la elaboración desordenada", "Food: the jumbled recipe");
	}

	public override string Consigna()
	{
		return T("Alguien mezcló los pasos para hacer " + productos[cual].es + ". Tocalos en el orden en que se hacen. Si te equivocás, tocá un paso marcado para sacarlo.",
			"Someone jumbled the steps for making " + productos[cual].en + ". Click them in the right order. Click a marked step to clear it.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		string[] pasos = Ajustes.Ingles ? productos[cual].steps : productos[cual].pasos;
		for (int i = 0; i < 6; i++)
		{
			int k = mezcla[i];
			int orden = marcados.IndexOf(k);
			float y = i * 82f;
			RectTransform r = pantalla.Caja(hoja, "Numero", 60f, y, 72f, 70f, orden < 0 ? new Color(0.1f, 0.11f, 0.13f) : new Color(0.12f, 0.42f, 0.2f));
			pantalla.Texto(r, orden < 0 ? "" : (orden + 1).ToString(), 0f, 0f, 72f, 70f, 40, TextAnchor.MiddleCenter, PantallaAcertijo.Papel);
			pantalla.Boton(hoja, "Paso" + k, pasos[k], 142f, y, 740f, 70f, () => Marcar(k), orden < 0 ? PantallaAcertijo.Gris : new Color(0.13f, 0.24f, 0.17f), 30);
		}
		pantalla.Boton(hoja, "Confirmar", T("CONFIRMAR EL ORDEN", "CONFIRM THE ORDER"), 290f, 518f, 380f, 74f, Confirmar, new Color(0.15f, 0.42f, 0.22f), 29);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Marcar(int paso)
	{
		Clic();
		if (!marcados.Remove(paso))
		{
			marcados.Add(paso);
		}
		pantalla.Redibujar();
	}

	private void Confirmar()
	{
		if (marcados.Count < 6)
		{
			Mal("Todavía faltan pasos", "Some steps are still missing", false);
			return;
		}
		int bien = 0;
		while (bien < 6 && marcados[bien] == bien)
		{
			bien++;
		}
		if (bien == 6)
		{
			Bien();
			return;
		}
		Mal(bien == 0 ? "No se empieza por ahí" : bien == 1 ? "El primer paso está bien. Después algo está cambiado" : "Los primeros " + bien + " pasos están bien. Después algo está cambiado",
			bien == 0 ? "That's not how it starts" : bien == 1 ? "The first step is right. Something is off after that" : "The first " + bien + " steps are right. Something is off after that");
	}
}
