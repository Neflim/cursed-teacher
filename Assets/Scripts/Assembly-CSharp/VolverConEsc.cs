using UnityEngine;
using UnityEngine.SceneManagement;

// Carga una escena al apretar Esc.
public class VolverConEsc : MonoBehaviour
{
	public string escena = "Menu";

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			SceneManager.LoadScene(escena);
		}
	}
}
