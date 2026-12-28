using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerON : MonoBehaviour
{
	public void changeSceneGame()
	{
		SceneManager.LoadScene("Pruebas Juego (3)");
	}

	public void changeSceneSettings()
	{
		SceneManager.LoadScene("opciones");
	}

	public void changeSceneCredits()
	{
		SceneManager.LoadScene("creditos");
	}
}
