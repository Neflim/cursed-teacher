using UnityEngine;

// Armario donde el jugador se puede esconder con la E.
// Si el profesor te ve entrar, va y te saca; si no te vio, pasa de largo.
public class Escondite : MonoBehaviour
{
	[Tooltip("Donde quedan los ojos del jugador adentro. Mira hacia la puerta del armario")]
	public Transform ojos;

	[Tooltip("Donde aparece el jugador al salir")]
	public Transform salida;

	[Tooltip("Cuanto se puede girar la cabeza adentro, en grados")]
	public float giro = 38f;
}
