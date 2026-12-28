using System.Collections.Generic;
using UnityEngine;

// Las zonas de la escuela que arrancan cerradas. Cada una se abre con su llave.
// "Ninguna" es la parte que esta abierta desde el principio.
public enum TipoDeLlave { Ninguna, Patio, Biblioteca, Porteria, Administracion }

// Las llaves que junto el jugador, que zonas ya abrio y los apuntes que fue tomando.
public class Llavero : MonoBehaviour
{
	public static Llavero Actual { get; private set; }

	private readonly HashSet<TipoDeLlave> tiene = new HashSet<TipoDeLlave>();
	private readonly HashSet<TipoDeLlave> abiertas = new HashSet<TipoDeLlave>();
	private readonly HashSet<TipoDeLlave> conocidas = new HashSet<TipoDeLlave>();

	public readonly List<Acertijo> Apuntes = new List<Acertijo>();

	private void Awake()
	{
		Actual = this;
		abiertas.Add(TipoDeLlave.Ninguna);
	}

	private void OnDestroy()
	{
		if (Actual == this)
		{
			Actual = null;
		}
	}

	public static bool Tiene(TipoDeLlave cual)
	{
		return Actual != null && Actual.tiene.Contains(cual);
	}

	// La zona de esa llave ya esta abierta (si no hay llavero en la escena, esta todo abierto).
	public static bool Abierta(TipoDeLlave cual)
	{
		return Actual == null || Actual.abiertas.Contains(cual);
	}

	// Cuantas llaves consiguio hasta ahora.
	public int Cuantas
	{
		get { return tiene.Count; }
	}

	// El jugador ya sabe que existe: vio el candado o consiguio la llave.
	public bool Conoce(TipoDeLlave cual)
	{
		return conocidas.Contains(cual);
	}

	public void Descubrir(TipoDeLlave cual)
	{
		conocidas.Add(cual);
	}

	public void Agarrar(TipoDeLlave cual)
	{
		tiene.Add(cual);
		conocidas.Add(cual);
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.llave : null, 0.9f);
		Voces.Decir("llave");
		HudJuego.Mensaje("Conseguiste la " + Nombre(cual, false), "You got the " + Nombre(cual, true), 5f);
	}

	// Una llave abre todas las puertas de su zona.
	public void AbrirZona(TipoDeLlave cual)
	{
		abiertas.Add(cual);
		foreach (Puerta p in FindObjectsByType<Puerta>(FindObjectsSortMode.None))
		{
			if (p.llave == cual)
			{
				p.Destrabar();
			}
		}
	}

	public static string Nombre(TipoDeLlave cual, bool ingles)
	{
		switch (cual)
		{
			case TipoDeLlave.Patio: return ingles ? "yard key" : "llave del patio";
			case TipoDeLlave.Biblioteca: return ingles ? "library key" : "llave de la biblioteca";
			case TipoDeLlave.Porteria: return ingles ? "janitor's key" : "llave de la portería";
			case TipoDeLlave.Administracion: return ingles ? "office key" : "llave de administración";
			default: return "";
		}
	}

	public static string Zona(TipoDeLlave cual, bool ingles)
	{
		switch (cual)
		{
			case TipoDeLlave.Patio: return ingles ? "Yard and workshops" : "Patio y talleres";
			case TipoDeLlave.Biblioteca: return ingles ? "Library" : "Biblioteca";
			case TipoDeLlave.Porteria: return ingles ? "Janitor's rooms" : "Portería";
			case TipoDeLlave.Administracion: return ingles ? "Offices" : "Administración";
			default: return ingles ? "School" : "Escuela";
		}
	}

	public static Color Tono(TipoDeLlave cual)
	{
		switch (cual)
		{
			case TipoDeLlave.Patio: return new Color(0.25f, 0.55f, 1f);
			case TipoDeLlave.Biblioteca: return new Color(1f, 0.55f, 0.15f);
			case TipoDeLlave.Porteria: return new Color(0.35f, 0.85f, 0.35f);
			case TipoDeLlave.Administracion: return new Color(1f, 0.25f, 0.2f);
			default: return Color.white;
		}
	}
}
