using System.Collections.Generic;
using UnityEngine;

// Informatica: arreglar un programa con dos errores. Tres renglones se pueden cambiar y el programa se ejecuta de verdad.
public class AcertijoPrograma : Acertijo
{
	private class Programa
	{
		public string meta, goal;

		// Renglones que se pueden cambiar. La primera opcion de cada uno es la que anda.
		public string[][] opciones, options;

		// El ultimo renglon.
		public string muestra, prints;

		// El segundo renglon que se cambia va adentro de otro (con mas sangria).
		public bool anidado;
	}

	private static readonly Programa[] programas =
	{
		new Programa
		{
			meta = "calcular el promedio de las notas", goal = "work out the average grade",
			opciones = new[] { new[] { "suma = 0", "suma = 10", "suma = 1" }, new[] { "suma = suma + nota", "suma = nota", "suma = suma - nota" }, new[] { "promedio = suma / 4", "promedio = suma x 4", "promedio = suma / 2" } },
			options = new[] { new[] { "sum = 0", "sum = 10", "sum = 1" }, new[] { "sum = sum + grade", "sum = grade", "sum = sum - grade" }, new[] { "average = sum / 4", "average = sum x 4", "average = sum / 2" } },
			muestra = "mostrar promedio", prints = "print average"
		},
		new Programa
		{
			meta = "contar cuántas notas están aprobadas (7 o más)", goal = "count how many grades are a pass (7 or more)",
			opciones = new[] { new[] { "aprobadas = 0", "aprobadas = 1", "aprobadas = 7" }, new[] { "si nota >= 7:", "si nota > 7:", "si nota < 7:" }, new[] { "aprobadas = aprobadas + 1", "aprobadas = 1", "aprobadas = aprobadas + nota" } },
			options = new[] { new[] { "passed = 0", "passed = 1", "passed = 7" }, new[] { "if grade >= 7:", "if grade > 7:", "if grade < 7:" }, new[] { "passed = passed + 1", "passed = 1", "passed = passed + grade" } },
			muestra = "mostrar aprobadas", prints = "print passed", anidado = true
		},
		new Programa
		{
			meta = "encontrar la nota más alta", goal = "find the highest grade",
			opciones = new[] { new[] { "mayor = 0", "mayor = 10", "mayor = 50" }, new[] { "si nota > mayor:", "si nota < mayor:", "si nota = 7:" }, new[] { "mayor = nota", "mayor = mayor + nota", "nota = mayor" } },
			options = new[] { new[] { "highest = 0", "highest = 10", "highest = 50" }, new[] { "if grade > highest:", "if grade < highest:", "if grade = 7:" }, new[] { "highest = grade", "highest = highest + grade", "grade = highest" } },
			muestra = "mostrar mayor", prints = "print highest", anidado = true
		}
	};

	private int cual;
	private int[] notas;
	private readonly int[] puesto = new int[3];
	private string salida = "?";

	private void Awake()
	{
		cual = Random.Range(0, programas.Length);
		notas = Sortear();
		// Dos renglones mal, y que se note en el resultado.
		do
		{
			int sano = Random.Range(0, 3);
			for (int i = 0; i < 3; i++)
			{
				puesto[i] = i == sano ? 0 : Random.Range(1, 3);
			}
		}
		while (Mathf.Approximately(Ejecutar(puesto, notas), Ejecutar(new int[3], notas)));
	}

	// Cuatro notas distintas, con un 7 (para que importe si es "mayor" o "mayor o igual") y promedio redondo.
	private static int[] Sortear()
	{
		while (true)
		{
			List<int> l = new List<int> { 7 };
			while (l.Count < 4)
			{
				int n = Random.Range(2, 10);
				if (!l.Contains(n))
				{
					l.Insert(Random.Range(0, l.Count + 1), n);
				}
			}
			int suma = l[0] + l[1] + l[2] + l[3];
			int aprobadas = l.FindAll(n => n >= 7).Count;
			if (suma % 4 == 0 && aprobadas >= 2 && Mathf.Max(l.ToArray()) > 7)
			{
				return l.ToArray();
			}
		}
	}

	// Hace lo mismo que dice el programa en la pantalla.
	private float Ejecutar(int[] r, int[] datos)
	{
		float v;
		switch (cual)
		{
			case 0:
				v = new[] { 0f, 10f, 1f }[r[0]];
				foreach (int n in datos)
				{
					v = r[1] == 0 ? v + n : r[1] == 1 ? n : v - n;
				}
				return r[2] == 0 ? v / 4f : r[2] == 1 ? v * 4f : v / 2f;
			case 1:
				v = new[] { 0f, 1f, 7f }[r[0]];
				foreach (int n in datos)
				{
					if (r[1] == 0 ? n >= 7 : r[1] == 1 ? n > 7 : n < 7)
					{
						v = r[2] == 0 ? v + 1 : r[2] == 1 ? 1 : v + n;
					}
				}
				return v;
			default:
				v = new[] { 0f, 10f, 50f }[r[0]];
				foreach (int n in datos)
				{
					if (r[1] == 0 ? n > v : r[1] == 1 ? n < v : n == 7)
					{
						v = r[2] == 0 ? n : r[2] == 1 ? v + n : v;
					}
				}
				return v;
		}
	}

	// Que opcion esta puesta en cada renglon (la que anda es la 0).
	public int[] Elegidas()
	{
		return puesto;
	}

	public override string Titulo()
	{
		return T("Informática: el programa con errores", "Computing: the broken program");
	}

	public override string Consigna()
	{
		return T("Este programa tiene que " + programas[cual].meta + ", pero tiene dos errores. Tocá los renglones grises para cambiarlos y ejecutalo.",
			"This program should " + programas[cual].goal + ", but it has two bugs. Click the grey lines to change them, then run it.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		Programa p = programas[cual];
		string[][] o = Ajustes.Ingles ? p.options : p.opciones;
		RectTransform fondo = pantalla.Caja(hoja, "Programa", 0f, 0f, 640f, 616f, new Color(0.03f, 0.04f, 0.06f));
		Renglon(fondo, 0, 0, T("notas = ", "grades = ") + string.Join(", ", notas), -1);
		Renglon(fondo, 1, 0, o[0][puesto[0]], 0);
		Renglon(fondo, 2, 0, T("para cada nota:", "for each grade:"), -1);
		Renglon(fondo, 3, 1, o[1][puesto[1]], 1);
		Renglon(fondo, 4, p.anidado ? 2 : 0, o[2][puesto[2]], 2);
		Renglon(fondo, 5, 0, Ajustes.Ingles ? p.prints : p.muestra, -1);

		pantalla.Texto(hoja, T("Tiene que mostrar", "It should print"), 660f, 20f, 310f, 40f, 27, TextAnchor.MiddleCenter, PantallaAcertijo.Papel);
		pantalla.Texto(hoja, Numero(Ejecutar(new int[3], notas)), 660f, 62f, 310f, 80f, 60, TextAnchor.MiddleCenter, PantallaAcertijo.Verde);
		pantalla.Texto(hoja, T("Muestra", "It prints"), 660f, 190f, 310f, 40f, 27, TextAnchor.MiddleCenter, PantallaAcertijo.Papel);
		pantalla.Texto(hoja, salida, 660f, 232f, 310f, 80f, 60, TextAnchor.MiddleCenter, PantallaAcertijo.Papel);
		pantalla.Boton(hoja, "Ejecutar", T("EJECUTAR", "RUN"), 680f, 510f, 270f, 74f, Probar, new Color(0.15f, 0.42f, 0.22f), 31);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Renglon(RectTransform fondo, int fila, int sangria, string texto, int cambia)
	{
		float y = 22f + fila * 96f;
		float x = 74f + sangria * 54f;
		pantalla.Texto(fondo, (fila + 1).ToString(), 12f, y, 40f, 70f, 24, TextAnchor.MiddleCenter, new Color(0.45f, 0.48f, 0.52f));
		if (cambia < 0)
		{
			pantalla.Texto(fondo, texto, x + 14f, y, 540f, 70f, 28, TextAnchor.MiddleLeft, new Color(0.7f, 0.85f, 1f));
			return;
		}
		Transform b = pantalla.Boton(fondo, "Renglon" + (cambia + 1), "", x, y, 626f - x, 70f, () => Cambiar(cambia), new Color(0.23f, 0.26f, 0.31f)).transform;
		pantalla.Texto(b, texto, 14f, 0f, 600f - x, 70f, 28, TextAnchor.MiddleLeft, new Color(1f, 0.9f, 0.6f));
	}

	private static string Numero(float n)
	{
		string s = (Mathf.Round(n * 100f) / 100f).ToString(System.Globalization.CultureInfo.InvariantCulture);
		return Ajustes.Ingles ? s : s.Replace('.', ',');
	}

	private void Cambiar(int renglon)
	{
		Clic();
		puesto[renglon] = (puesto[renglon] + 1) % 3;
		salida = "?";
		pantalla.Redibujar();
	}

	private void Probar()
	{
		float da = Ejecutar(puesto, notas);
		float tiene = Ejecutar(new int[3], notas);
		salida = Numero(da);
		pantalla.Redibujar();
		if (puesto[0] + puesto[1] + puesto[2] == 0)
		{
			Bien();
			return;
		}
		if (Mathf.Approximately(da, tiene))
		{
			Mal("Con estas notas da bien de casualidad: con otras fallaría", "It works by chance with these grades: it would fail with others");
			return;
		}
		Mal("Mostró " + Numero(da) + " y tenía que mostrar " + Numero(tiene), "It printed " + Numero(da) + " and it should print " + Numero(tiene));
	}
}
