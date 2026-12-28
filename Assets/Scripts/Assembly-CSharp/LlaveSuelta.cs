using UnityEngine;

// Una llave para agarrar. Aparece cuando se resuelve el acertijo de su puesto.
public class LlaveSuelta : MonoBehaviour, IUsable
{
	public TipoDeLlave cual;

	// La convierte en otra llave: cambia de zona y de color (ver SorteoDeLlaves).
	public void Ser(TipoDeLlave nueva, Material tono)
	{
		cual = nueva;
		foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
		{
			Material[] m = r.sharedMaterials;
			for (int i = 0; i < m.Length; i++)
			{
				if (m[i] != null && m[i].name.StartsWith("Llavero"))
				{
					m[i] = tono;
				}
			}
			r.sharedMaterials = m;
		}
	}

	public string Aviso(bool ingles)
	{
		return ingles ? "E: take the " + Llavero.Nombre(cual, true) : "E: agarrar la " + Llavero.Nombre(cual, false);
	}

	public void Usar(PlayerController jugador)
	{
		Llavero.Actual.Agarrar(cual);
		gameObject.SetActive(false);
	}

	private void Update()
	{
		transform.Rotate(0f, 50f * Time.deltaTime, 0f, Space.World);
	}
}
