using UnityEngine;

// La musica y los latidos cambian segun lo que esta haciendo el profesor.
public class TensionSonora : MonoBehaviour
{
	public IAVidaSeguir profesor;

	public Transform jugador;

	public VolumenAudio musica;

	public VolumenAudio latidos;

	[Header("Volumen de la musica")]
	public float tranquilo = 0.22f;

	public float buscando = 0.45f;

	public float persiguiendo = 1f;

	[Tooltip("Desde esta distancia se empiezan a escuchar los latidos")]
	public float distanciaLatidos = 230f;

	private bool perseguiaAntes;
	private float proximoAviso;

	public float Miedo { get; private set; }

	private void Start()
	{
		musica.Mezclar(tranquilo);
		latidos.Mezclar(0f);
	}

	private void Update()
	{
		if (Pausa.GameIsPaused)
		{
			return;
		}
		bool persigue = profesor.Persiguiendo;
		if (persigue && !perseguiaAntes && Time.time >= proximoAviso)
		{
			proximoAviso = Time.time + 12f;
			SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.teVio : null, 0.8f);
			Voces.Decir("te-vio", 15f, 2);
		}
		perseguiaAntes = persigue;

		float quiere = persigue || profesor.EstadoActual == "Caza" ? persiguiendo : (profesor.EstadoActual == "Busca" || profesor.EstadoActual == "Revisa" || profesor.Pensando ? buscando : tranquilo);
		// Sube rapido cuando te ve y baja despacio cuando lo perdes.
		musica.Mezclar(Mathf.MoveTowards(musica.Mezcla, quiere, Time.deltaTime * (quiere > musica.Mezcla ? 0.9f : 0.15f)));

		float distancia = profesor.Distancia();
		float cerca = Mathf.InverseLerp(distanciaLatidos, 40f, distancia);
		Miedo = Mathf.MoveTowards(Miedo, persigue ? Mathf.Max(0.5f, cerca) : cerca * 0.7f, Time.deltaTime);
		latidos.Mezclar(Miedo);
		latidos.Fuente.pitch = Mathf.Lerp(0.85f, 1.45f, Miedo);
	}
}
