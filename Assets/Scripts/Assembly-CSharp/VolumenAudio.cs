using UnityEngine;

// Hace que un AudioSource respete los volumenes elegidos en Opciones.
[RequireComponent(typeof(AudioSource))]
public class VolumenAudio : MonoBehaviour
{
	public enum Tipo { Musica, Efecto }

	public Tipo tipo;

	private AudioSource fuente;
	private float volumenOriginal;

	// Volumen extra que ponen otros scripts, de 0 a 1.
	public float Mezcla { get; private set; } = 1f;

	public AudioSource Fuente
	{
		get { return fuente; }
	}

	public void Mezclar(float cuanto)
	{
		Mezcla = cuanto;
		Aplicar();
	}

	private void Awake()
	{
		fuente = GetComponent<AudioSource>();
		volumenOriginal = fuente.volume;
		Ajustes.AlCambiar += Aplicar;
		Aplicar();
	}

	private void OnDestroy()
	{
		Ajustes.AlCambiar -= Aplicar;
	}

	private void Aplicar()
	{
		float volumen = tipo == Tipo.Musica
			? (Ajustes.Musica ? Ajustes.VolumenMusica : 0f)
			: (Ajustes.Efectos ? Ajustes.VolumenEfectos : 0f);
		fuente.volume = volumenOriginal * volumen * Mezcla;
	}
}
