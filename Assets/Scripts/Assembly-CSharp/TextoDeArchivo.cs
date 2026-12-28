using UnityEngine;
using UnityEngine.UI;

// Muestra lo que dice un archivo de texto del proyecto. Para cambiarlo se edita el archivo.
[RequireComponent(typeof(Text))]
public class TextoDeArchivo : MonoBehaviour
{
	public TextAsset archivo;

	[Tooltip("Que columna muestra. En el archivo las columnas se separan con un renglon que dice ===")]
	public int columna;

	private void OnEnable()
	{
		string[] partes = archivo != null ? archivo.text.Replace("\r", "").Split(new[] { "\n===\n" }, System.StringSplitOptions.None) : new string[0];
		GetComponent<Text>().text = columna < partes.Length ? partes[columna].Trim() : "";
	}
}
