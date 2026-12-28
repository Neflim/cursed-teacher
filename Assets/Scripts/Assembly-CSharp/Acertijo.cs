using UnityEngine;

// Base de todos los acertijos. Cada uno sortea sus datos al empezar la partida,
// se dibuja en PantallaAcertijo y guarda lo que el jugador lleva hecho aunque cierre la pantalla.
public abstract class Acertijo : MonoBehaviour
{
	[Tooltip("Dato que hay que encontrar en una lamina del cuarto. Vacio = no hace falta ninguno")]
	[TextArea(3, 14)] public string apunte;

	[TextArea(3, 14)] public string apunteIngles;

	[Tooltip("Que dice el cartelito, despues de la E")]
	public string accion = "usar";

	public string accionIngles = "use";

	public bool Resuelto { get; private set; }

	// El jugador ya leyo la lamina con el dato.
	public bool Anotado { get; private set; }

	// Vacio si en esta partida toco otra version.
	public Puesto Puesto { get; set; }

	// Es el que hay que resolver en esta partida.
	public bool Toca
	{
		get { return Puesto != null && Puesto.gameObject.activeInHierarchy; }
	}

	protected PantallaAcertijo pantalla;

	public abstract string Titulo();

	public abstract string Consigna();

	protected abstract void Dibujar(RectTransform hoja);

	// Se llama al cerrar la pantalla.
	public virtual void AlCerrar()
	{
	}

	public void Mostrar(PantallaAcertijo donde, RectTransform hoja)
	{
		pantalla = donde;
		Dibujar(hoja);
	}

	public string Apunte()
	{
		return Ajustes.Ingles ? apunteIngles : apunte;
	}

	public void Anotar()
	{
		if (Anotado)
		{
			return;
		}
		Anotado = true;
		if (Llavero.Actual != null)
		{
			Llavero.Actual.Apuntes.Add(this);
		}
	}

	protected static string T(string espanol, string ingles)
	{
		return Ajustes.Ingles ? ingles : espanol;
	}

	protected void Bien()
	{
		Resuelto = true;
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.acierto : null, 0.8f);
		Voces.Decir("acierto");
		pantalla.Cerrar();
		Puesto.Entregar();
	}

	// Un error nunca traba el acertijo: explica que paso y se puede probar de nuevo.
	// cuenta = false si solo faltaba completar algo: eso no va al boletin.
	protected void Mal(string espanol, string ingles, bool cuenta = true)
	{
		if (cuenta)
		{
			Boletin.AnotarError();
		}
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.error : null, 0.7f);
		Voces.Decir("error");
		pantalla.Decir(T(espanol, ingles), true);
	}

	protected static void Clic()
	{
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.tecla : null, 0.45f);
	}
}
