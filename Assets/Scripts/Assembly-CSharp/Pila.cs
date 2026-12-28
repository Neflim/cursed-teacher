using UnityEngine;

// Pila escondida: al agarrarla carga la linterna.
public class Pila : MonoBehaviour
{
	[Tooltip("Porcentaje de bateria que suma (40 = un minuto de luz)")]
	public float carga = 40f;
}
