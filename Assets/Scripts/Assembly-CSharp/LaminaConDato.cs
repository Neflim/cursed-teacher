using UnityEngine;

// Lamina de la pared con un dato que hace falta para un acertijo. Al leerla (E) queda en el cuaderno.
[RequireComponent(typeof(Collider))]
public class LaminaConDato : MonoBehaviour, IUsable
{
	public Acertijo acertijo;

	public string Aviso(bool ingles)
	{
		if (acertijo == null || !acertijo.Toca || acertijo.Anotado)
		{
			return "·";
		}
		if (!Dificultad.CopiaLaminas)
		{
			return ingles ? "No copying in the exam: remember it" : "En la mesa no se copia: acordate";
		}
		return ingles ? "E: copy it down" : "E: copiar en el cuaderno";
	}

	public void Usar(PlayerController jugador)
	{
		if (acertijo == null || !acertijo.Toca || acertijo.Anotado || !Dificultad.CopiaLaminas)
		{
			return;
		}
		acertijo.Anotar();
		Voces.Decir("apunte");
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.libro : null, 0.8f);
		HudJuego.Mensaje("Lo copiaste en el cuaderno (Tab)", "Copied to your notebook (Tab)", 4f);
	}
}
