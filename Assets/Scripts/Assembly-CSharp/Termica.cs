using UnityEngine;

// Tablero electrico con la termica de una parte de la escuela. Al levantarla (E) vuelve la luz,
// pero hace ruido: el profesor viene a ver que paso.
// Apagada no brilla: para encontrarla hay que buscarla o escuchar el zumbido de cerca.
public class Termica : MonoBehaviour
{
	[Tooltip("Que parte de la escuela prende. No hace falta que el tablero este en esa parte")]
	public Circuito circuito;

	[Tooltip("La manija. Gira al levantarla")]
	public Transform palanca;

	public float anguloAbajo = 55f;

	public float anguloArriba = -55f;

	[Tooltip("Lucecita verde. Solo se ve cuando ya esta levantada")]
	public Light luz;

	public Renderer foquito;

	public Material apagado;

	public Material verde;

	[Tooltip("Zumbido para encontrarla de oido")]
	public AudioSource zumbido;

	public bool Subida { get; private set; }

	private float angulo;

	private void Start()
	{
		Mostrar(Energia.Actual.Prendido(circuito));
		angulo = Subida ? anguloArriba : anguloAbajo;
	}

	private void Update()
	{
		angulo = Mathf.MoveTowards(angulo, Subida ? anguloArriba : anguloAbajo, 600f * Time.deltaTime);
		palanca.localRotation = Quaternion.Euler(angulo, 0f, 0f);
		zumbido.volume = Ajustes.Efectos && !Pausa.GameIsPaused ? Ajustes.VolumenEfectos * 0.35f : 0f;
	}

	public void Subir()
	{
		if (Subida)
		{
			return;
		}
		Energia.Actual.Prender(circuito);
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.termica : null, 1f);
		Voces.Decir("termica");
		HudJuego.Mensaje("Volvió la luz en " + Nombre(false), "The lights are back " + Nombre(true), 4f);
		IAVidaSeguir profesor = FindFirstObjectByType<IAVidaSeguir>();
		if (profesor != null)
		{
			profesor.Escuchar(transform.position);
		}
	}

	private string Nombre(bool ingles)
	{
		switch (circuito)
		{
			case Circuito.PrimerPiso: return ingles ? "on the first floor" : "el primer piso";
			case Circuito.Talleres: return ingles ? "in the workshops and the yard" : "los talleres y el patio";
			default: return ingles ? "on the ground floor" : "la planta baja";
		}
	}

	public void Mostrar(bool conLuz)
	{
		Subida = conLuz;
		luz.gameObject.SetActive(conLuz);
		foquito.sharedMaterial = conLuz ? verde : apagado;
	}
}
