using UnityEngine;

// Efecto de camara: bordes oscuros y grano de pelicula. Va en la camara del jugador.
[RequireComponent(typeof(Camera))]
public class Clima : MonoBehaviour
{
	public Shader shader;

	[Range(0f, 1f)] public float bordesOscuros = 0.45f;

	[Range(0f, 0.3f)] public float grano = 0.05f;

	public TensionSonora tension;

	private Material material;

	private void OnRenderImage(RenderTexture origen, RenderTexture destino)
	{
		if (material == null)
		{
			material = new Material(shader);
		}
		float miedo = tension != null ? tension.Miedo : 0f;
		material.SetFloat("_Bordes", bordesOscuros + miedo * 0.25f);
		material.SetFloat("_Grano", grano * (1f + miedo));
		material.SetFloat("_Semilla", Time.unscaledTime % 10f);
		Graphics.Blit(origen, destino, material);
	}

	private void OnDestroy()
	{
		if (material != null)
		{
			Destroy(material);
		}
	}
}
