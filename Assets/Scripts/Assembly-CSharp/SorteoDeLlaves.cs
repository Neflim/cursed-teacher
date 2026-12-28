using System.Collections.Generic;
using UnityEngine;

// En cada partida Turismo, Alimentos y el taller entregan una llave distinta.
// La del patio no se mezcla: siempre la da Informatica, porque los otros puestos estan del otro lado.
public class SorteoDeLlaves : MonoBehaviour
{
	private static readonly TipoDeLlave[] mezcladas = { TipoDeLlave.Biblioteca, TipoDeLlave.Porteria, TipoDeLlave.Administracion };

	public Puesto turismo;

	public Puesto alimentos;

	[Tooltip("Los tres trabajos de taller: todos dan la misma llave, porque aparece uno solo")]
	public Puesto[] taller;

	[Tooltip("Color del llavero, en orden: biblioteca, porteria, administracion")]
	public Material[] tonos;

	private void Awake()
	{
		List<int> orden = new List<int>();
		for (int i = 0; i < mezcladas.Length; i++)
		{
			orden.Insert(Random.Range(0, orden.Count + 1), i);
		}
		Dar(turismo, orden[0]);
		Dar(alimentos, orden[1]);
		foreach (Puesto p in taller)
		{
			Dar(p, orden[2]);
		}
	}

	private void Dar(Puesto puesto, int cual)
	{
		puesto.llave.Ser(mezcladas[cual], tonos[cual]);
	}
}
