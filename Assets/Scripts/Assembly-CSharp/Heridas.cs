using UnityEngine;
using UnityEngine.UI;

// No hay barra de vida: los golpes se notan en el cuerpo.
// Con cada uno se cierran los bordes de la vista y la respiracion se hace mas pesada.
public class Heridas : MonoBehaviour
{
	public Juego juego;

	[Tooltip("Imagen con los bordes de la pantalla")]
	public Image borde;

	public VolumenAudio respiracion;

	[Header("Con 1 golpe y con el ultimo que aguantas")]
	public Vector2 oscuridad = new Vector2(0.5f, 0.95f);

	public Vector2 volumen = new Vector2(0.4f, 1f);

	public Vector2 ritmo = new Vector2(0.95f, 1.25f);

	private float cuanto;

	private void Start()
	{
		respiracion.Mezclar(0f);
		Pintar(0f);
	}

	private void Update()
	{
		if (Pausa.GameIsPaused)
		{
			return;
		}
		int golpes = juego.Golpes;
		cuanto = Mathf.MoveTowards(cuanto, golpes > 0 ? 1f : 0f, Time.deltaTime * 0.5f);
		// 0 con el primer golpe, 1 cuando ya no aguantas otro.
		float mal = Mathf.InverseLerp(1f, Mathf.Max(2, juego.golpesParaPerder - 1), golpes);
		respiracion.Mezclar(juego.Termino ? 0f : cuanto * Mathf.Lerp(volumen.x, volumen.y, mal));
		respiracion.Fuente.pitch = Mathf.Lerp(ritmo.x, ritmo.y, mal);
		// Los bordes laten con la respiracion.
		AudioSource f = respiracion.Fuente;
		float fase = f.clip != null ? f.time / f.clip.length : 0f;
		Pintar(cuanto * Mathf.Lerp(oscuridad.x, oscuridad.y, mal) * (0.88f + 0.12f * Mathf.Cos(fase * Mathf.PI * 2f)));
	}

	private void Pintar(float alfa)
	{
		Color c = borde.color;
		c.a = alfa;
		borde.color = c;
	}
}
