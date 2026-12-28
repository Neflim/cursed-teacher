using UnityEngine;

// Banco con morsa donde se arma la cortadora de cadenas.
[RequireComponent(typeof(Collider))]
public class BancoDeArmado : MonoBehaviour, IUsable
{
	private bool Sirve
	{
		get { return Cortadora.Actual != null && !Cortadora.Actual.Armada && (Cortadora.Actual.Cuantas > 0 || Cortadora.Actual.Tiene(Pieza.Plano)); }
	}

	public string Aviso(bool ingles)
	{
		if (!Sirve)
		{
			return "·";
		}
		return Cortadora.Actual.Completa && Cortadora.Actual.Tiene(Pieza.Plano)
			? (ingles ? "E: build the chain cutter" : "E: armar la cortadora de cadenas")
			: (ingles ? "E: use the workbench" : "E: usar el banco");
	}

	public void Usar(PlayerController jugador)
	{
		Cortadora c = Cortadora.Actual;
		if (!Sirve)
		{
			return;
		}
		if (!c.Tiene(Pieza.Plano))
		{
			HudJuego.Mensaje("Con esto se podría armar algo, pero no sé cómo", "I could build something with this, but I don't know how", 4f);
			return;
		}
		if (!c.Completa)
		{
			HudJuego.Mensaje("Me falta: " + c.Faltan(false), "I still need: " + c.Faltan(true), 6f);
			return;
		}
		c.Armar();
	}
}
