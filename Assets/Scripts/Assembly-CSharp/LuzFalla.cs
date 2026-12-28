using UnityEngine;

// Tubo fluorescente viejo: queda prendido y cada tanto titila.
public class LuzFalla : MonoBehaviour
{
	public Light luz;

	public Renderer tubo;

	[Tooltip("El otro tubo del mismo artefacto (puede no tener)")]
	public Renderer tubo2;

	[Tooltip("Segundos entre fallas (minimo y maximo). 0 = nunca falla")]
	public Vector2 cada = new Vector2(4f, 14f);

	private float intensidad;
	private float proximo;
	private int parpadeos;
	private bool prendida = true;
	private MaterialPropertyBlock propiedades;
	private Color emision;
	private Artefacto artefacto;

	private void Start()
	{
		intensidad = luz.intensity;
		artefacto = GetComponent<Artefacto>();
		propiedades = new MaterialPropertyBlock();
		emision = tubo.sharedMaterial.GetColor("_EmissionColor");
		proximo = Time.time + Random.Range(cada.x, cada.y);
	}

	private void Update()
	{
		if (cada.y <= 0f || Time.time < proximo || (artefacto != null && !artefacto.Prendido))
		{
			return;
		}
		if (parpadeos <= 0)
		{
			parpadeos = Random.Range(2, 6) * 2;
		}
		prendida = !prendida;
		parpadeos--;
		if (parpadeos == 0)
		{
			prendida = true;
			proximo = Time.time + Random.Range(cada.x, cada.y);
		}
		else
		{
			proximo = Time.time + Random.Range(0.03f, prendida ? 0.12f : 0.3f);
		}
		luz.intensity = prendida ? intensidad : intensidad * 0.08f;
		propiedades.SetColor("_EmissionColor", prendida ? emision : emision * 0.05f);
		tubo.SetPropertyBlock(propiedades);
		if (tubo2 != null)
		{
			tubo2.SetPropertyBlock(propiedades);
		}
		if (prendida && SonidosJuego.Actual != null)
		{
			SonidosJuego.TocarEn(SonidosJuego.Actual.tuboQueFalla, transform.position, 0.35f, 170f);
		}
	}
}
