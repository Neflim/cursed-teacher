using UnityEngine;
using UnityEngine.UI;

// Cambia el texto segun el idioma elegido en Opciones.
[RequireComponent(typeof(Text))]
public class TextoTraducible : MonoBehaviour
{
	[TextArea] public string espanol;
	[TextArea] public string ingles;

	private void OnEnable()
	{
		Ajustes.AlCambiar += Aplicar;
		Aplicar();
	}

	private void OnDisable()
	{
		Ajustes.AlCambiar -= Aplicar;
	}

	private void Aplicar()
	{
		GetComponent<Text>().text = Ajustes.Ingles ? ingles : espanol;
	}
}
