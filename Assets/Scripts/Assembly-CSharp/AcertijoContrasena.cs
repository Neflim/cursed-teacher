using UnityEngine;

// Informatica: la contrasena de la computadora quedo guardada en binario. Cada grupo de cinco es el numero de una letra.
public class AcertijoContrasena : Acertijo
{
	private const int Letras = 4;

	private static readonly string[] palabras =
	{
		"AULA", "NOTA", "TIZA", "MATE", "DATO", "CHIP", "WIFI", "PILA", "LUPA", "MAPA", "GOMA", "BYTE",
		"TUBO", "FOCO", "MODO", "RUTA", "TEMA", "HOJA"
	};

	private string palabra;
	private string escrito = "";

	private void Awake()
	{
		palabra = palabras[Random.Range(0, palabras.Length)];
	}

	public string Solucion()
	{
		return palabra;
	}

	public override string Titulo()
	{
		return T("Informática: la computadora bloqueada", "Computing: the locked computer");
	}

	public override string Consigna()
	{
		return T("La contraseña es una palabra de cuatro letras y quedó guardada en binario. Pasá cada grupo de ceros y unos a su letra.",
			"The password is a four-letter Spanish word, saved in binary. Turn each group of zeros and ones into its letter.");
	}

	protected override void Dibujar(RectTransform hoja)
	{
		for (int i = 0; i < Letras; i++)
		{
			float x = i * 240f;
			int numero = palabra[i] - 'A' + 1;
			for (int b = 0; b < 5; b++)
			{
				bool uno = (numero >> (4 - b) & 1) == 1;
				RectTransform r = pantalla.Caja(hoja, "Bit", x + b * 43f, 0f, 39f, 58f, uno ? new Color(0.95f, 0.76f, 0.2f) : new Color(0.12f, 0.14f, 0.17f));
				pantalla.Texto(r, uno ? "1" : "0", 0f, 0f, 39f, 58f, 34, TextAnchor.MiddleCenter, uno ? new Color(0.1f, 0.08f, 0.02f) : new Color(0.5f, 0.52f, 0.55f));
			}
			RectTransform casilla = pantalla.Caja(hoja, "Casilla", x + 52f, 76f, 108f, 108f, new Color(0.03f, 0.09f, 0.04f));
			pantalla.Texto(casilla, i < escrito.Length ? escrito[i].ToString() : "_", 0f, 0f, 108f, 108f, 68, TextAnchor.MiddleCenter, new Color(0.45f, 1f, 0.5f));
		}
		for (int k = 0; k < 26; k++)
		{
			char c = (char)('A' + k);
			pantalla.Boton(hoja, "Letra " + c, c.ToString(), k % 9 * 105f, 218f + k / 9 * 88f, 97f, 78f, () => Escribir(c), null, 32);
		}
		pantalla.Boton(hoja, "Borrar", T("Borrar", "Delete"), 8 * 105f, 218f + 2 * 88f, 97f, 78f, Borrar, new Color(0.42f, 0.16f, 0.13f), 24);
		pantalla.Boton(hoja, "Entrar", T("ENTRAR", "LOG IN"), 290f, 510f, 380f, 74f, Entrar, new Color(0.15f, 0.42f, 0.22f), 31);
		pantalla.Cuaderno(hoja, 990f, 0f, 430f, 616f);
	}

	private void Escribir(char letra)
	{
		if (escrito.Length < Letras)
		{
			Clic();
			escrito += letra;
			pantalla.Redibujar();
		}
	}

	private void Borrar()
	{
		if (escrito.Length > 0)
		{
			Clic();
			escrito = escrito.Substring(0, escrito.Length - 1);
			pantalla.Redibujar();
		}
	}

	private void Entrar()
	{
		if (escrito.Length < Letras)
		{
			Mal("Faltan letras: la contraseña tiene cuatro", "Some letters are missing: the password has four", false);
			return;
		}
		int bien = 0;
		for (int i = 0; i < Letras; i++)
		{
			bien += escrito[i] == palabra[i] ? 1 : 0;
		}
		if (bien == Letras)
		{
			Bien();
			return;
		}
		Mal("Contraseña incorrecta: " + (bien == 1 ? "hay 1 letra bien" : "hay " + bien + " letras bien") + " de " + Letras,
			"Wrong password: " + bien + " of " + Letras + " letters are right");
	}
}
