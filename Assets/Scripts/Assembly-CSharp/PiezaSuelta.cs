using UnityEngine;

// Una de las cosas para armar la cortadora de cadenas.
[RequireComponent(typeof(Collider))]
public class PiezaSuelta : MonoBehaviour, IUsable
{
	public Pieza cual;

	public string Aviso(bool ingles)
	{
		return ingles ? "E: take " + Cortadora.Nombre(cual, true) : "E: agarrar " + Cortadora.Nombre(cual, false);
	}

	public void Usar(PlayerController jugador)
	{
		Cortadora.Actual.Juntar(cual);
		gameObject.SetActive(false);
	}
}
