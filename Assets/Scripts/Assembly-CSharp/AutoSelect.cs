using UnityEngine;
using UnityEngine.UI;

public class AutoSelect : MonoBehaviour
{
	public Button selectButton;

	private void Start()
	{
		selectButton.Select();
	}
}
