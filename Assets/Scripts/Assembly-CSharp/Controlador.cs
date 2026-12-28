using UnityEngine;
using UnityEngine.SceneManagement;

public class Controlador : MonoBehaviour
{
	public void CambiarEscena(string nombre)
	{
		SceneManager.LoadScene(nombre);
	}

	public void Salir()
	{
		Ajustes.Salir();
	}
}
