using UnityEngine;
using UnityEngine.SceneManagement;

// Presentacion del juego: muestra los bocetos en orden y despues carga el menu.
// Las imagenes estan en Assets/Resources/Intro (intro_01, intro_02, ...).
// Para usar versiones coloreadas alcanza con reemplazar esos archivos.
public class Intro : MonoBehaviour
{
	[System.Serializable]
	public class Cuadro
	{
		public string imagen;
		public string texto;
		public string ingles;
		public float duracion;

		public Cuadro(string imagen, string texto, string ingles, float duracion)
		{
			this.imagen = imagen;
			this.texto = texto;
			this.ingles = ingles;
			this.duracion = duracion;
		}
	}

	public string escenaSiguiente = "Menu";
	public float fundido = 0.8f;
	[Range(0f, 0.2f)] public float zoom = 0.06f;

	// Para cambiar los textos, editar esta lista.
	private readonly Cuadro[] cuadros =
	{
		new Cuadro("intro_01", "Otra clase interminable...", "Another endless class...", 5f),
		new Cuadro("intro_02", "", "Is class over?", 4.5f),
		new Cuadro("intro_03", "No queda nadie. ¿O sí?", "Nobody left. Or is there?", 5f),
		new Cuadro("intro_04", "Alguien me está siguiendo...", "Someone is following me...", 4.5f),
		new Cuadro("intro_05", "Eso no es un profesor.", "That is not a teacher.", 4f),
		new Cuadro("intro_06", "¡CORRÉ!", "RUN!", 4.5f),
		new Cuadro("intro_07", "Creo que lo perdí...", "I think I lost it...", 5f),
		new Cuadro("intro_08", "¿Una nota en la puerta? ¿Y una linterna?", "A note on the door? And a flashlight?", 5f),
		new Cuadro("intro_09", "", "", 7f),
		new Cuadro("intro_10", "Hay que salir de acá.", "I have to get out of here.", 5f)
	};

	private Texture2D[] imagenes;
	private AudioSource musica;
	private float volumenInicial;
	private int actual;
	private float tiempo;
	private bool saliendo;
	private bool cargando;
	private float tiempoSalida;
	private GUIStyle estiloTexto;
	private GUIStyle estiloAyuda;

	private void Start()
	{
		Time.timeScale = 1f;
		imagenes = new Texture2D[cuadros.Length];
		for (int i = 0; i < cuadros.Length; i++)
		{
			imagenes[i] = Resources.Load<Texture2D>("Intro/" + cuadros[i].imagen);
			if (imagenes[i] == null)
			{
				Debug.LogWarning("Intro: falta la imagen " + cuadros[i].imagen);
			}
		}
		musica = GetComponent<AudioSource>();
		if (musica != null)
		{
			volumenInicial = musica.volume;
		}
		Hablar();
	}

	// Si hay un audio para este dibujo (Resources/Voces/intro-01, intro-02...), lo dice y el dibujo lo espera.
	private void Hablar()
	{
		Voces.Callar();
		float dura = Voces.Decir("intro-" + (actual + 1).ToString("00"), 0f, 5);
		cuadros[actual].duracion = Mathf.Max(cuadros[actual].duracion, dura + 0.8f);
	}

	private void Update()
	{
		if (cargando)
		{
			return;
		}
		if (saliendo)
		{
			tiempoSalida += Time.deltaTime;
			if (musica != null)
			{
				musica.volume = volumenInicial * Mathf.Clamp01(1f - tiempoSalida / fundido);
			}
			if (tiempoSalida >= fundido)
			{
				cargando = true;
				SceneManager.LoadScene(escenaSiguiente);
			}
			return;
		}

		tiempo += Time.deltaTime;
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			saliendo = true;
			Voces.Callar();
		}
		else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0) || tiempo >= cuadros[actual].duracion)
		{
			Avanzar();
		}
	}

	private void Avanzar()
	{
		if (actual >= cuadros.Length - 1)
		{
			saliendo = true;
			return;
		}
		actual++;
		tiempo = 0f;
		Hablar();
	}

	private void OnGUI()
	{
		if (imagenes == null || Event.current.type != EventType.Repaint)
		{
			return;
		}
		CrearEstilos();

		Rect pantalla = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.color = Color.black;
		GUI.DrawTexture(pantalla, Texture2D.whiteTexture);

		float entrada = Mathf.Clamp01(tiempo / fundido);
		if (actual > 0 && entrada < 1f)
		{
			DibujarImagen(actual - 1, 1f, 1f);
		}
		DibujarImagen(actual, entrada, Mathf.Clamp01(tiempo / cuadros[actual].duracion));

		string leyenda = Ajustes.Ingles ? cuadros[actual].ingles : cuadros[actual].texto;
		if (leyenda != "")
		{
			float alto = Screen.height * 0.12f;
			Rect franja = new Rect(0f, Screen.height - alto * 1.35f, Screen.width, alto);
			GUI.color = new Color(0f, 0f, 0f, 0.6f * entrada);
			GUI.DrawTexture(franja, Texture2D.whiteTexture);
			GUI.color = new Color(1f, 1f, 1f, entrada);
			estiloTexto.Draw(franja, leyenda, false, false, false, false);
		}

		GUI.color = new Color(1f, 1f, 1f, 0.55f);
		float margen = Screen.height * 0.02f;
		estiloAyuda.Draw(new Rect(margen, margen, Screen.width - margen * 2f, Screen.height * 0.05f), Ajustes.Ingles ? "Space: next    Esc: skip" : "Espacio: siguiente    Esc: saltear", false, false, false, false);

		if (saliendo)
		{
			GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(tiempoSalida / fundido));
			GUI.DrawTexture(pantalla, Texture2D.whiteTexture);
		}
		GUI.color = Color.white;
	}

	private void DibujarImagen(int indice, float alfa, float avance)
	{
		if (imagenes[indice] == null)
		{
			return;
		}
		float escala = 1f + zoom * avance;
		float ancho = Screen.width * escala;
		float alto = Screen.height * escala;
		Rect zona = new Rect((Screen.width - ancho) / 2f, (Screen.height - alto) / 2f, ancho, alto);
		GUI.color = new Color(1f, 1f, 1f, alfa);
		GUI.DrawTexture(zona, imagenes[indice], ScaleMode.ScaleAndCrop);
	}

	private void CrearEstilos()
	{
		if (estiloTexto == null)
		{
			estiloTexto = new GUIStyle();
			estiloTexto.alignment = TextAnchor.MiddleCenter;
			estiloTexto.normal.textColor = Color.white;
			estiloAyuda = new GUIStyle();
			estiloAyuda.alignment = TextAnchor.UpperRight;
			estiloAyuda.normal.textColor = Color.white;
		}
		estiloTexto.fontSize = Mathf.Max(12, Screen.height / 20);
		estiloAyuda.fontSize = Mathf.Max(10, Screen.height / 45);
	}
}
