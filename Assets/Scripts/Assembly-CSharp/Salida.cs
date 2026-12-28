using UnityEngine;

// Zona afuera de una puerta de salida. La puerta esta trabada hasta juntar todas las horas;
// despues el cartel se pone verde y al cruzar se gana la partida.
[RequireComponent(typeof(BoxCollider))]
public class Salida : MonoBehaviour
{
	public Puerta puerta;

	[Tooltip("La cadena que la cierra, si tiene. Cortandola se puede salir sin las horas")]
	public Cadena cadena;

	[Header("Cartel de SALIDA")]
	public Renderer cartel;

	public Material cerrado;

	public Material abierto;

	public Light luz;

	private void Start()
	{
		Mostrar(false);
		Juego.Actual.AlSonarTimbre += Destrabar;
	}

	private void OnDestroy()
	{
		if (Juego.Actual != null)
		{
			Juego.Actual.AlSonarTimbre -= Destrabar;
		}
	}

	private void Destrabar()
	{
		puerta.trabada = false;
		Mostrar(true);
	}

	private void Mostrar(bool libre)
	{
		if (cartel != null)
		{
			cartel.sharedMaterial = libre ? abierto : cerrado;
		}
		if (luz != null)
		{
			luz.color = libre ? new Color(0.35f, 1f, 0.5f) : new Color(1f, 0.25f, 0.18f);
			luz.intensity = libre ? 2.4f : 1f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}
		if (!Juego.Actual.Escapando && cadena != null && cadena.Cortada)
		{
			Juego.Actual.Ratearse();
		}
		else
		{
			Juego.Actual.Escapar();
		}
	}
}
