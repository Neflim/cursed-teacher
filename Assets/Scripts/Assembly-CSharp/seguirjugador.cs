using UnityEngine;
using UnityEngine.AI;

public class seguirjugador : MonoBehaviour
{
	public Transform Player;

	private NavMeshAgent Enemy;

	private bool dentro;

	public int MenosHorass;

	public Transform CamEnemy;

	private void Start()
	{
		Enemy = GetComponent<NavMeshAgent>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			dentro = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			dentro = false;
		}
	}

	private void Update()
	{
		if (!dentro)
		{
			Enemy.destination = Player.position;
		}
		if (dentro)
		{
			Enemy.destination = base.transform.position;
		}
	}
}
