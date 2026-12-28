using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ajusta la zona de clic de un boton de texto a lo que ocupa el texto
// y, si se quiere, lo elige al mover el mouse por encima.
[RequireComponent(typeof(Text), typeof(Selectable))]
public class BotonMouse : MonoBehaviour, IPointerEnterHandler
{
	public bool elegirAlPasar = true;
	public float margen = 8f;

	private Text texto;

	private void Start()
	{
		texto = GetComponent<Text>();
		AjustarZona();
	}

	public void OnPointerEnter(PointerEventData datos)
	{
		bool seMovio = Input.GetAxisRaw("Mouse X") != 0f || Input.GetAxisRaw("Mouse Y") != 0f;
		if (elegirAlPasar && seMovio)
		{
			GetComponent<Selectable>().Select();
		}
	}

	private void AjustarZona()
	{
		Rect r = texto.rectTransform.rect;
		float sobraX = Mathf.Max(0f, r.width - Mathf.Min(texto.preferredWidth, r.width) - margen * 2f);
		float sobraY = Mathf.Max(0f, r.height - Mathf.Min(texto.preferredHeight, r.height) - margen);
		int columna = (int)texto.alignment % 3;
		int fila = (int)texto.alignment / 3;
		float izquierda = columna == 0 ? 0f : (columna == 1 ? sobraX / 2f : sobraX);
		float arriba = fila == 0 ? 0f : (fila == 1 ? sobraY / 2f : sobraY);
		texto.raycastPadding = new Vector4(izquierda, sobraY - arriba, sobraX - izquierda, arriba);
	}
}
