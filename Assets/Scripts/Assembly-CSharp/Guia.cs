using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ventana del menu: la guia con los controles, y la de las ideas pendientes, que se abre desde la guia.
public class Guia : MonoBehaviour
{
	public GameObject panel;
	public Button botonVolver;
	public Button botonGuia;
	public GameObject opcionesDelMenu;

	// Para que un mismo Esc no cierre dos ventanas juntas.
	private static int cerroEn = -1;

	private void Start()
	{
		panel.SetActive(false);
	}

	public void Abrir()
	{
		panel.SetActive(true);
		opcionesDelMenu.SetActive(false);
		botonVolver.Select();
	}

	public void Cerrar()
	{
		cerroEn = Time.frameCount;
		panel.SetActive(false);
		opcionesDelMenu.SetActive(true);
		botonGuia.Select();
	}

	private void Update()
	{
		if (panel.activeSelf && cerroEn != Time.frameCount && Input.GetKeyDown(KeyCode.Escape))
		{
			Cerrar();
		}
	}
}
