using UnityEngine;

// El lugar donde se resuelve un acertijo (una mesa, una maquina, una caja fuerte). Al resolverlo aparece una llave.
// Puede tener varias versiones del acertijo: en cada partida toca una, al azar.
[RequireComponent(typeof(Collider))]
public class Puesto : MonoBehaviour, IUsable
{
	[Tooltip("Los acertijos posibles de este puesto. Queda uno, al azar")]
	public Acertijo[] versiones;

	[Tooltip("La llave que aparece al resolverlo. Arranca apagada")]
	public LlaveSuelta llave;

	[Tooltip("No funciona hasta que hay luz en esta parte de la escuela")]
	public bool necesitaLuz = true;

	// El que toco en esta partida.
	public Acertijo acertijo { get; private set; }

	private void Awake()
	{
		Elegir(Random.Range(0, versiones.Length));
		llave.gameObject.SetActive(false);
	}

	public void Elegir(int cual)
	{
		if (acertijo != null)
		{
			acertijo.Puesto = null;
		}
		acertijo = versiones[cual];
		acertijo.Puesto = this;
	}

	public string Aviso(bool ingles)
	{
		return acertijo.Resuelto ? "·" : "E: " + (ingles ? acertijo.accionIngles : acertijo.accion);
	}

	public void Usar(PlayerController jugador)
	{
		if (acertijo.Resuelto)
		{
			return;
		}
		if (necesitaLuz && !Energia.HayLuz(transform.position))
		{
			SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.trabada : null, 0.7f);
			Voces.Decir("sin-luz");
			HudJuego.Mensaje("No anda. Acá no hay corriente", "It's dead. There is no power here", 4f);
			return;
		}
		PantallaAcertijo.Actual.Abrir(acertijo);
	}

	public void Entregar()
	{
		llave.gameObject.SetActive(true);
		HudJuego.Mensaje("¡Lo resolviste! Quedó una llave al lado", "Solved! There is a key next to it", 5f);
	}
}
