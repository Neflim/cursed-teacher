using UnityEngine;

// Un lugar donde puede aparecer un libro o una pila. Es un objeto vacio: se puede mover, borrar o duplicar.
// El script Reparto elige al azar cuales se usan en cada partida.
// El profesor tambien los usa: cuando patrulla va de un cuarto a otro.
public class LugarEscondido : MonoBehaviour
{
	public enum Sector { PlantaBaja, PrimerPiso, Talleres }

	[Tooltip("Nombre del cuarto, como sale en la pista de los ultimos libros. En la misma partida no se repiten cuartos mientras queden otros libres")]
	public string cuarto;

	[Tooltip("El mismo nombre en ingles")]
	public string cuartoIngles;

	[Tooltip("Los libros se reparten parejo entre los tres sectores")]
	public Sector sector;

	[Tooltip("Si esta en una zona cerrada, con que llave se abre")]
	public TipoDeLlave zona;

	private void OnDrawGizmos()
	{
		Gizmos.color = new Color(0.3f, 0.9f, 0.35f);
		Gizmos.DrawSphere(transform.position + Vector3.up * 1.5f, 2f);
	}
}
