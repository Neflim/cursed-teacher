using UnityEngine;
using UnityEngine.EventSystems;

// Si un clic en el fondo deja el menu sin nada elegido, el teclado recupera el ultimo boton.
[RequireComponent(typeof(EventSystem))]
public class RecordarSeleccion : MonoBehaviour
{
	private EventSystem eventos;
	private GameObject ultimo;

	private void Awake()
	{
		eventos = GetComponent<EventSystem>();
	}

	private void Update()
	{
		GameObject elegido = eventos.currentSelectedGameObject;
		if (elegido != null && elegido.activeInHierarchy)
		{
			ultimo = elegido;
			return;
		}
		bool teclado = Input.GetAxisRaw("Vertical") != 0f || Input.GetAxisRaw("Horizontal") != 0f || Input.GetButtonDown("Submit");
		if (teclado && ultimo != null && ultimo.activeInHierarchy)
		{
			eventos.SetSelectedGameObject(ultimo);
		}
	}
}
