using UnityEngine;

// Algo que funciona con la electricidad de la escuela: un tubo, un farol o la pantalla de una computadora.
// Prende cuando se levanta la termica de su piso (ver Energia).
public class Artefacto : MonoBehaviour
{
	[Tooltip("La luz que da (puede no tener, como una pantalla)")]
	public Light luz;

	[Tooltip("Las partes que brillan")]
	public Renderer[] vidrios;

	[Tooltip("El material que brilla")]
	public Material prendido;

	[Tooltip("El que lo reemplaza sin electricidad")]
	public Material apagado;

	// Tiene electricidad y ya termino de prender.
	public bool Prendido { get; private set; }

	private float cuando = -1f;

	public void Conectar(bool electricidad, float demora)
	{
		if (electricidad && demora > 0f)
		{
			cuando = Time.time + demora;
			enabled = true;
			return;
		}
		cuando = -1f;
		Poner(electricidad);
	}

	private void Update()
	{
		if (cuando < 0f)
		{
			enabled = false;
		}
		else if (Time.time >= cuando)
		{
			cuando = -1f;
			Poner(true);
			if (luz != null && SonidosJuego.Actual != null)
			{
				SonidosJuego.TocarEn(SonidosJuego.Actual.tuboQueFalla, transform.position, 0.4f, 200f);
			}
		}
	}

	private void Poner(bool si)
	{
		Prendido = si;
		if (luz != null && !si)
		{
			// Para prenderla se encarga AhorroDeLuces, que mira si esta cerca.
			luz.enabled = false;
		}
		foreach (Renderer vidrio in vidrios)
		{
			Material[] m = vidrio.sharedMaterials;
			for (int i = 0; i < m.Length; i++)
			{
				if (m[i] == prendido || m[i] == apagado)
				{
					m[i] = si ? prendido : apagado;
				}
			}
			vidrio.sharedMaterials = m;
		}
	}
}
