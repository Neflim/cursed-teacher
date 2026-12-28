using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Informatica: programar el robot de futbol para que llegue al arco.
// La cancha se arma al azar y siempre tiene solucion.
public class AcertijoRobot : Acertijo
{
	private const int Ancho = 7, Alto = 5;
	private const float Celda = 86f;

	[Tooltip("Cuantas ordenes entran en el programa")]
	public int maximo = 14;

	[Tooltip("Cuantos bancos hay en la cancha")]
	public int obstaculos = 10;

	private enum Orden { Avanzar, Izquierda, Derecha }

	private readonly bool[,] tapado = new bool[Ancho, Alto];
	private readonly List<int> programa = new List<int>();
	private Vector2Int salida, arco;
	private Vector2Int lugar;
	private int mira = 1;
	private int paso = -1;
	private bool corriendo;
	private RectTransform robot;
	private Text[] renglones;

	// 0 arriba, 1 derecha, 2 abajo, 3 izquierda.
	private static readonly Vector2Int[] lados = { new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(-1, 0) };

	private void Awake()
	{
		for (int intento = 0; intento < 800; intento++)
		{
			Sortear(intento < 700 ? obstaculos : 4);
			int largo = Solucion().Count;
			if (largo >= 8 && largo <= maximo - 2)
			{
				break;
			}
		}
		lugar = salida;
	}

	private void Sortear(int cuantos)
	{
		System.Array.Clear(tapado, 0, tapado.Length);
		salida = new Vector2Int(0, Random.Range(0, Alto));
		arco = new Vector2Int(Ancho - 1, Random.Range(0, Alto));
		for (int i = 0; i < cuantos; i++)
		{
			Vector2Int c = new Vector2Int(Random.Range(0, Ancho), Random.Range(0, Alto));
			if (c != salida && c != arco)
			{
				tapado[c.x, c.y] = true;
			}
		}
	}

	private bool Libre(Vector2Int c)
	{
		return c.x >= 0 && c.y >= 0 && c.x < Ancho && c.y < Alto && !tapado[c.x, c.y];
	}

	// El programa mas corto que llega al arco (vacio si no hay ninguno).
	public List<int> Solucion()
	{
		Dictionary<int, KeyValuePair<int, int>> viene = new Dictionary<int, KeyValuePair<int, int>>();
		Queue<int> cola = new Queue<int>();
		int inicio = (salida.y * Ancho + salida.x) * 4 + 1;
		viene[inicio] = new KeyValuePair<int, int>(-1, -1);
		cola.Enqueue(inicio);
		List<int> camino = new List<int>();
		while (cola.Count > 0)
		{
			int e = cola.Dequeue();
			int m = e % 4;
			Vector2Int c = new Vector2Int(e / 4 % Ancho, e / 4 / Ancho);
			if (c == arco)
			{
				for (int x = e; viene[x].Key >= 0; x = viene[x].Key)
				{
					camino.Insert(0, viene[x].Value);
				}
				return camino;
			}
			for (int o = 0; o < 3; o++)
			{
				Vector2Int n = o == 0 ? c + lados[m] : c;
				if (!Libre(n))
				{
					continue;
				}
				int s = (n.y * Ancho + n.x) * 4 + (o == 0 ? m : (m + (o == 1 ? 3 : 1)) % 4);
				if (!viene.ContainsKey(s))
				{
					viene[s] = new KeyValuePair<int, int>(e, o);
					cola.Enqueue(s);
				}
			}
		}
		return camino;
	}

	public override string Titulo()
	{
		return T("Informática: el robot de fútbol", "Computing: the soccer robot");
	}

	public override string Consigna()
	{
		return T("Armá el programa para que el robot llegue al arco sin chocar los bancos. Hace las órdenes de a una, en el orden de la lista.",
			"Write the program that takes the robot to the goal without hitting the desks. It follows the list one order at a time.");
	}

	private static string Nombre(int orden)
	{
		switch ((Orden)orden)
		{
			case Orden.Avanzar: return T("Avanzar", "Forward");
			case Orden.Izquierda: return T("Girar a la izquierda", "Turn left");
			default: return T("Girar a la derecha", "Turn right");
		}
	}

	protected override void Dibujar(RectTransform hoja)
	{
		RectTransform cancha = pantalla.Caja(hoja, "Cancha", 0f, 0f, Ancho * Celda + 8f, Alto * Celda + 8f, new Color(0.8f, 0.85f, 0.8f));
		for (int x = 0; x < Ancho; x++)
		{
			for (int y = 0; y < Alto; y++)
			{
				RectTransform c = pantalla.Caja(cancha, "Casilla", 5f + x * Celda, 5f + y * Celda, Celda - 2f, Celda - 2f, (x + y) % 2 == 0 ? new Color(0.12f, 0.36f, 0.20f) : new Color(0.10f, 0.31f, 0.17f));
				if (tapado[x, y])
				{
					pantalla.Caja(c, "Banco", 10f, 22f, Celda - 22f, 36f, new Color(0.60f, 0.42f, 0.24f));
					pantalla.Caja(c, "Pata", 16f, 58f, 7f, 16f, new Color(0.3f, 0.3f, 0.32f));
					pantalla.Caja(c, "Pata", Celda - 25f, 58f, 7f, 16f, new Color(0.3f, 0.3f, 0.32f));
				}
				if (arco.x == x && arco.y == y)
				{
					pantalla.Caja(c, "Palo", 6f, 8f, Celda - 14f, 7f, Color.white);
					pantalla.Caja(c, "Palo", 6f, 8f, 7f, 62f, Color.white);
					pantalla.Caja(c, "Palo", Celda - 15f, 8f, 7f, 62f, Color.white);
					pantalla.Texto(c, T("ARCO", "GOAL"), 0f, 10f, Celda, Celda - 14f, 19, TextAnchor.MiddleCenter, Color.white);
				}
			}
		}
		robot = pantalla.Caja(cancha, "Robot", 0f, 0f, 54f, 54f, new Color(0.95f, 0.72f, 0.12f));
		robot.pivot = new Vector2(0.5f, 0.5f);
		pantalla.Caja(robot, "Rueda", -7f, 8f, 7f, 38f, new Color(0.08f, 0.08f, 0.09f));
		pantalla.Caja(robot, "Rueda", 54f, 8f, 7f, 38f, new Color(0.08f, 0.08f, 0.09f));
		pantalla.Caja(robot, "Frente", 17f, -11f, 20f, 13f, new Color(0.9f, 0.25f, 0.2f));
		pantalla.Caja(robot, "Ojo", 11f, 9f, 10f, 10f, new Color(0.1f, 0.3f, 0.9f));
		pantalla.Caja(robot, "Ojo", 33f, 9f, 10f, 10f, new Color(0.1f, 0.3f, 0.9f));
		Ubicar();

		float yb = Alto * Celda + 30f;
		pantalla.Boton(hoja, "Avanzar", Nombre(0), 0f, yb, 200f, 62f, () => Sumar(0));
		pantalla.Boton(hoja, "Izquierda", Nombre(1), 212f, yb, 250f, 62f, () => Sumar(1));
		pantalla.Boton(hoja, "Derecha", Nombre(2), 474f, yb, 250f, 62f, () => Sumar(2));
		pantalla.Boton(hoja, "BorrarUltima", T("Borrar la última", "Undo last"), 0f, yb + 76f, 262f, 62f, () => Borrar(false), new Color(0.30f, 0.16f, 0.15f));
		pantalla.Boton(hoja, "BorrarTodo", T("Borrar todo", "Clear all"), 274f, yb + 76f, 200f, 62f, () => Borrar(true), new Color(0.30f, 0.16f, 0.15f));
		pantalla.Boton(hoja, "Ejecutar", T("EJECUTAR", "RUN"), 486f, yb + 76f, 238f, 62f, Ejecutar, new Color(0.15f, 0.42f, 0.22f), 31);

		RectTransform lista = pantalla.Caja(hoja, "Programa", 780f, 0f, 640f, 600f, new Color(0.02f, 0.05f, 0.03f));
		pantalla.Texto(lista, "programa.py", 24f, 10f, 400f, 40f, 24, TextAnchor.MiddleLeft, new Color(0.5f, 0.7f, 0.55f));
		renglones = new Text[maximo];
		for (int i = 0; i < maximo; i++)
		{
			renglones[i] = pantalla.Texto(lista, "", 24f, 56f + i * 37f, 590f, 36f, 26, TextAnchor.MiddleLeft, Color.white);
		}
		Listar();
	}

	private void Listar()
	{
		if (renglones == null || renglones[0] == null)
		{
			return;
		}
		for (int i = 0; i < maximo; i++)
		{
			string n = (i + 1).ToString("00") + "  ";
			renglones[i].text = n + (i < programa.Count ? Nombre(programa[i]) : "...");
			renglones[i].color = i == paso ? new Color(1f, 0.9f, 0.3f) : i < programa.Count ? new Color(0.45f, 1f, 0.55f) : new Color(0.25f, 0.4f, 0.3f);
		}
	}

	private void Ubicar()
	{
		if (robot != null)
		{
			robot.anchoredPosition = new Vector2(5f + (lugar.x + 0.5f) * Celda, -(5f + (lugar.y + 0.5f) * Celda));
			robot.localRotation = Quaternion.Euler(0f, 0f, -90f * mira);
		}
	}

	private void Sumar(int orden)
	{
		if (corriendo)
		{
			return;
		}
		Clic();
		if (programa.Count >= maximo)
		{
			pantalla.Decir(T("No entran más órdenes: se puede llegar con menos", "No room for more orders: it can be done with fewer"), true);
			return;
		}
		programa.Add(orden);
		Listar();
	}

	private void Borrar(bool todo)
	{
		if (corriendo || programa.Count == 0)
		{
			return;
		}
		Clic();
		if (todo)
		{
			programa.Clear();
		}
		else
		{
			programa.RemoveAt(programa.Count - 1);
		}
		Listar();
	}

	private void Ejecutar()
	{
		if (!corriendo && programa.Count > 0)
		{
			StartCoroutine(Correr());
		}
	}

	private IEnumerator Correr()
	{
		corriendo = true;
		lugar = salida;
		mira = 1;
		Ubicar();
		pantalla.Decir(T("Ejecutando...", "Running..."), false);
		yield return new WaitForSeconds(0.35f);
		bool choco = false;
		for (paso = 0; paso < programa.Count && lugar != arco; paso++)
		{
			Listar();
			Clic();
			if (programa[paso] == (int)Orden.Avanzar)
			{
				if (!Libre(lugar + lados[mira]))
				{
					choco = true;
					break;
				}
				lugar += lados[mira];
			}
			else
			{
				mira = (mira + (programa[paso] == (int)Orden.Izquierda ? 3 : 1)) % 4;
			}
			Ubicar();
			yield return new WaitForSeconds(0.3f);
		}
		int donde = paso + 1;
		if (lugar == arco)
		{
			pantalla.Decir(T("¡GOL!", "GOAL!"), false);
			yield return new WaitForSeconds(0.8f);
			corriendo = false;
			paso = -1;
			Bien();
			yield break;
		}
		if (choco)
		{
			Mal("Chocó en la orden " + donde + ". Fijate para dónde estaba mirando", "It crashed at order " + donde + ". Check which way it was facing");
		}
		else
		{
			Mal("Terminó el programa y no llegó al arco: le faltan órdenes", "The program ended before reaching the goal: it needs more orders");
		}
		yield return new WaitForSeconds(1.1f);
		Volver();
	}

	private void Volver()
	{
		corriendo = false;
		paso = -1;
		lugar = salida;
		mira = 1;
		Ubicar();
		Listar();
	}

	public override void AlCerrar()
	{
		StopAllCoroutines();
		if (!Resuelto)
		{
			robot = null;
			Volver();
		}
	}
}
