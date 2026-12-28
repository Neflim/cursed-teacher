using UnityEngine;

public class Puerta2 : MonoBehaviour
{
	public float speed;

	public float angle;

	public Vector3 direction;

	public bool puedeAbrir;

	public bool abrir;

	private void Start()
	{
		angle = base.transform.eulerAngles.y;
	}

	private void Update()
	{
		if (Mathf.Round(base.transform.eulerAngles.y) != angle)
		{
			base.transform.Rotate(direction * speed);
		}
		if (Input.GetButtonDown("Fire1") && puedeAbrir && !abrir)
		{
			angle = -80f;
			direction = Vector3.up;
			abrir = true;
		}
		else if (Input.GetButtonDown("Fire1") && puedeAbrir && abrir)
		{
			angle = 3.92f;
			direction = Vector3.down;
			abrir = false;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			puedeAbrir = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			puedeAbrir = false;
		}
	}
}
