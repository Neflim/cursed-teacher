using UnityEngine;

// Los años de la tecnica: cada uno es una dificultad.
public enum Anio { Primero, Cuarto, Septimo, Mesa }

// Lo que queda guardado entre partidas: el año elegido, la mejor nota y el mejor tiempo de cada uno.
public static class Progreso
{
	// Con esta nota se aprueba.
	public const int Aprobado = 7;

	public static Anio Elegido
	{
		get
		{
			Anio a = (Anio)Mathf.Clamp(PlayerPrefs.GetInt("anio", (int)Anio.Cuarto), 0, 3);
			return Abierto(a) ? a : Anio.Cuarto;
		}
		set
		{
			PlayerPrefs.SetInt("anio", (int)value);
			PlayerPrefs.Save();
		}
	}

	// La mesa de examen se abre aprobando septimo. El resto esta siempre.
	public static bool Abierto(Anio a)
	{
		return a != Anio.Mesa || Nota(Anio.Septimo) >= Aprobado;
	}

	// La mejor nota escapando (0 = todavia no gano en ese año).
	public static int Nota(Anio a)
	{
		return PlayerPrefs.GetInt("nota" + (int)a, 0);
	}

	// El mejor tiempo escapando, en segundos (0 = ninguno).
	public static float Tiempo(Anio a)
	{
		return PlayerPrefs.GetFloat("tiempo" + (int)a, 0f);
	}

	// Ya encontro el final de la cadena.
	public static bool SeRateo
	{
		get { return PlayerPrefs.GetInt("rateada", 0) == 1; }
	}

	public static void GuardarRateada()
	{
		PlayerPrefs.SetInt("rateada", 1);
		PlayerPrefs.Save();
	}

	// Guarda la partida ganada si mejora lo que habia.
	public static void Guardar(Anio a, int nota, float segundos, out bool mejorNota, out bool mejorTiempo)
	{
		mejorNota = nota > Nota(a);
		mejorTiempo = Tiempo(a) <= 0f || segundos < Tiempo(a);
		if (mejorNota)
		{
			PlayerPrefs.SetInt("nota" + (int)a, nota);
		}
		if (mejorTiempo)
		{
			PlayerPrefs.SetFloat("tiempo" + (int)a, segundos);
		}
		PlayerPrefs.Save();
	}

	public static string Nombre(Anio a, bool ingles)
	{
		switch (a)
		{
			case Anio.Primero: return ingles ? "1st year" : "1.er año";
			case Anio.Cuarto: return ingles ? "4th year" : "4.º año";
			case Anio.Septimo: return ingles ? "7th year" : "7.º año";
			default: return ingles ? "Final exam" : "Mesa de examen";
		}
	}

	public static string Reloj(float segundos)
	{
		int s = Mathf.FloorToInt(segundos);
		return s / 60 + ":" + (s % 60).ToString("00");
	}
}
