using UnityEngine;

// Cada luz con sombras cuesta caro. Apaga las que el jugador no llega a ver:
// las que estan muy lejos y las del otro piso (salvo que esten cerca, por el patio y las escaleras).
// Las que dependen de la termica ademas necesitan que haya electricidad (ver Energia y Artefacto).
public class AhorroDeLuces : MonoBehaviour
{
	public Transform jugador;

	[Tooltip("Las luces mas lejos que esto se apagan (12.8 = un metro)")]
	public float lejos = 520f;

	[Tooltip("Lo mismo para las luces del otro piso")]
	public float lejosOtroPiso = 250f;

	[Tooltip("Altura que separa la planta baja del primer piso")]
	public float mitad = 46.6f;

	[Tooltip("Estas no se apagan nunca (por ejemplo la luna)")]
	public Light[] siemprePrendidas;

	private Light[] luces;
	private Artefacto[] artefactos;
	private float proximo;

	private void Start()
	{
		luces = FindObjectsByType<Light>(FindObjectsSortMode.None);
		artefactos = new Artefacto[luces.Length];
		for (int i = 0; i < luces.Length; i++)
		{
			artefactos[i] = luces[i].GetComponentInParent<Artefacto>();
			if (luces[i].transform.IsChildOf(jugador) || System.Array.IndexOf(siemprePrendidas, luces[i]) >= 0)
			{
				luces[i] = null;
			}
		}
	}

	private void Update()
	{
		if (Time.time < proximo)
		{
			return;
		}
		proximo = Time.time + 0.15f;
		Vector3 ojos = jugador.position + Vector3.up * 9f;
		for (int i = 0; i < luces.Length; i++)
		{
			Light luz = luces[i];
			if (luz == null)
			{
				continue;
			}
			Vector3 lugar = luz.transform.position;
			bool mismoPiso = lugar.y > mitad == ojos.y > mitad;
			float limite = mismoPiso ? lejos : lejosOtroPiso;
			// Un margen, para que no parpadee justo en el limite.
			bool electricidad = artefactos[i] == null || artefactos[i].Prendido;
			luz.enabled = electricidad && Vector3.Distance(lugar, ojos) < limite + (luz.enabled ? 25f : 0f);
		}
	}
}
