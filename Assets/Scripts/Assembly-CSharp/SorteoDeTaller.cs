using UnityEngine;

// En cada partida toca uno solo de los trabajos de taller: electricidad, carpinteria o metal.
public class SorteoDeTaller : MonoBehaviour
{
	[Tooltip("Los puestos posibles. Queda uno, al azar")]
	public GameObject[] puestos;

	private void Awake()
	{
		int elegido = Random.Range(0, puestos.Length);
		for (int i = 0; i < puestos.Length; i++)
		{
			puestos[i].SetActive(i == elegido);
		}
	}
}
