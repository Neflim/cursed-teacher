using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Lo que hace falta para armar la cortadora de cadenas. Cada cosa aparece en el aula de una carrera.
public enum Pieza { Plano, Cuchillas, Canos, Bulon, Manijas, Aceite }

// El otro final: juntar las piezas, armar la cortadora en un banco de metalurgica y cortar la cadena de la entrada.
// Guarda lo que el jugador junto y lo que ya sabe.
public class Cortadora : MonoBehaviour
{
	[Serializable]
	public class Parte
	{
		public Pieza pieza;

		public GameObject modelo;

		[Tooltip("En que cuartos puede aparecer (el nombre que dicen las marcas de libros y pilas)")]
		public string[] cuartos;
	}

	public static Cortadora Actual { get; private set; }

	public Parte[] partes;

	// Ya la armo.
	public bool Armada { get; private set; }

	// Ya vio la cadena de la entrada.
	public bool VioCadena { get; set; }

	private readonly HashSet<Pieza> tiene = new HashSet<Pieza>();

	private static readonly Pieza[] materiales = { Pieza.Cuchillas, Pieza.Canos, Pieza.Bulon, Pieza.Manijas, Pieza.Aceite };

	private void Awake()
	{
		Actual = this;
	}

	private void OnDestroy()
	{
		if (Actual == this)
		{
			Actual = null;
		}
	}

	// Lo llama Reparto despues de poner los libros y las pilas, con los lugares que quedaron libres.
	public void Repartir(List<LugarEscondido> libres)
	{
		foreach (Parte p in partes)
		{
			List<LugarEscondido> sirven = libres.FindAll(l => Array.IndexOf(p.cuartos, l.cuarto) >= 0);
			if (sirven.Count == 0)
			{
				Debug.LogWarning("Cortadora: no hay lugar para " + p.pieza);
				continue;
			}
			LugarEscondido lugar = sirven[UnityEngine.Random.Range(0, sirven.Count)];
			libres.Remove(lugar);
			GameObject g = Instantiate(p.modelo, lugar.transform.position, Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f), transform);
			g.name = p.pieza.ToString();
			g.GetComponent<PiezaSuelta>().cual = p.pieza;
		}
	}

	public bool Tiene(Pieza p)
	{
		return tiene.Contains(p);
	}

	// Cosas que lleva encima (sin contar el plano).
	public int Cuantas
	{
		get { return Array.FindAll(materiales, p => tiene.Contains(p)).Length; }
	}

	public bool Completa
	{
		get { return Cuantas == materiales.Length; }
	}

	public void Juntar(Pieza p)
	{
		tiene.Add(p);
		SonidosJuego s = SonidosJuego.Actual;
		if (p == Pieza.Plano)
		{
			SonidosJuego.Tocar(s != null ? s.libro : null, 0.9f);
			HudJuego.Mensaje("Es el plano de una cortadora de cadenas", "It's the plan of a chain cutter", 5f);
			return;
		}
		SonidosJuego.Tocar(s != null ? s.pieza : null, 0.8f);
		HudJuego.Mensaje("Agarraste " + Nombre(p, false) + (Cuantas == 1 && !tiene.Contains(Pieza.Plano) ? ". ¿Servirá para algo?" : ""),
			"You took " + Nombre(p, true) + (Cuantas == 1 && !tiene.Contains(Pieza.Plano) ? ". Could it be useful?" : ""), 4f);
	}

	public void Armar()
	{
		Armada = true;
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.armar : null, 1f);
		HudJuego.Mensaje("Armaste la cortadora de cadenas", "You built the chain cutter", 5f);
	}

	public string Faltan(bool ingles)
	{
		List<string> l = new List<string>();
		foreach (Pieza p in materiales)
		{
			if (!tiene.Contains(p))
			{
				l.Add(Nombre(p, ingles));
			}
		}
		string y = ingles ? " and " : " y ";
		return l.Count < 2 ? string.Join("", l) : string.Join(", ", l.GetRange(0, l.Count - 1)) + y + l[l.Count - 1];
	}

	// La parte del cuaderno sobre la cadena. Vacio si todavia no sabe nada.
	public string Apunte(bool ingles)
	{
		StringBuilder s = new StringBuilder();
		if (VioCadena)
		{
			s.Append(ingles ? "- The entrance is chained shut\n" : "- La entrada está cerrada con una cadena\n");
		}
		if (Armada)
		{
			return s + (ingles ? "- I have the chain cutter" : "- Tengo la cortadora de cadenas");
		}
		if (tiene.Contains(Pieza.Plano))
		{
			s.Append(ingles ? "- Plan of a chain cutter (built on a workbench with a vise):\n" : "- Plano de una cortadora de cadenas (se arma en un banco con morsa):\n");
			foreach (Pieza p in materiales)
			{
				s.Append((tiene.Contains(p) ? "     [x] " : "     [  ] ") + Nombre(p, ingles) + "\n");
			}
			return s.ToString().TrimEnd('\n');
		}
		foreach (Pieza p in materiales)
		{
			if (tiene.Contains(p))
			{
				s.Append("- " + (ingles ? "I have " : "Tengo ") + Nombre(p, ingles) + "\n");
			}
		}
		return s.ToString().TrimEnd('\n');
	}

	public static string Nombre(Pieza p, bool ingles)
	{
		switch (p)
		{
			case Pieza.Cuchillas: return ingles ? "two shear blades" : "dos cuchillas de cizalla";
			case Pieza.Canos: return ingles ? "two long pipes" : "dos caños largos";
			case Pieza.Bulon: return ingles ? "a server rack bolt" : "un bulón de rack";
			case Pieza.Manijas: return ingles ? "two suitcase handles" : "dos manijas de valija";
			case Pieza.Aceite: return ingles ? "a bottle of cooking oil" : "una botella de aceite";
			default: return ingles ? "a rolled-up plan" : "un plano enrollado";
		}
	}
}
