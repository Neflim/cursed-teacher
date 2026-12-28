using UnityEngine;
using UnityEngine.AI;

// Mueve el cuerpo del profesor segun lo que hace IAVidaSeguir:
// quieto, caminando, corriendo, levantando la mano para pegar o pensando.
public class AnimacionProfesor : MonoBehaviour
{
	public IAVidaSeguir ia;

	[Header("Largo de cada paso (mas largo = pasos mas lentos)")]
	public float pasoCaminando = 20f;

	public float pasoCorriendo = 30f;

	private Transform cadera, cintura, cabeza;
	private readonly Transform[] muslo = new Transform[2], pierna = new Transform[2], pie = new Transform[2], punta = new Transform[2];
	private readonly Transform[] brazo = new Transform[2], antebrazo = new Transform[2], mano = new Transform[2];
	private Transform[] huesos;
	private Quaternion[] giroInicial;
	private Vector3 caderaInicial;
	private readonly Quaternion[] pieInicial = new Quaternion[2];
	private float altoTalon, altoPunta;
	private float fase, marcha, correr, agarrar, pensar;
	private Quaternion mirada = Quaternion.identity;

	private void Awake()
	{
		Preparar();
	}

	public void Preparar()
	{
		Animator animator = GetComponent<Animator>();
		if (animator != null)
		{
			animator.enabled = false;
		}
		cadera = Hueso("Hip");
		cintura = Hueso("Waist");
		cabeza = Hueso("Head");
		for (int i = 0; i < 2; i++)
		{
			string lado = i == 0 ? "L_" : "R_";
			muslo[i] = Hueso(lado + "Thigh");
			pierna[i] = Hueso(lado + "Calf");
			pie[i] = Hueso(lado + "Foot");
			punta[i] = Hueso(lado + "ToeBase");
			brazo[i] = Hueso(lado + "Upperarm");
			antebrazo[i] = Hueso(lado + "Forearm");
			mano[i] = Hueso(lado + "Hand");
			// Dedos apenas cerrados, para que las manos no queden duras.
			foreach (string dedo in new[] { "Index", "Mid", "Ring", "Pinky" })
			{
				for (int f = 1; f <= 3; f++)
				{
					Transform falange = Hueso(lado + dedo + f);
					Vector3 direccion = (falange.position - falange.parent.position).normalized;
					falange.Rotate(Vector3.Cross(direccion, -transform.up).normalized, 18f, Space.World);
				}
			}
			pieInicial[i] = Quaternion.Inverse(transform.rotation) * pie[i].rotation;
		}
		altoTalon = transform.InverseTransformPoint(pie[0].position).y;
		altoPunta = transform.InverseTransformPoint(punta[0].position).y;
		huesos = cadera.GetComponentsInChildren<Transform>();
		giroInicial = new Quaternion[huesos.Length];
		for (int i = 0; i < huesos.Length; i++)
		{
			giroInicial[i] = huesos[i].localRotation;
		}
		caderaInicial = cadera.localPosition;
	}

	private Transform Hueso(string nombre)
	{
		foreach (Transform t in GetComponentsInChildren<Transform>(true))
		{
			if (t.name == "CC_Base_" + nombre)
			{
				return t;
			}
		}
		Debug.LogError("Al profesor le falta el hueso " + nombre);
		return transform;
	}

	private void LateUpdate()
	{
		NavMeshAgent agente = ia.Agent;
		Vector3 frente = ia.transform.forward;
		frente.y = 0f;
		Vector3 suelo = ia.transform.position - Vector3.up * agente.baseOffset * ia.transform.lossyScale.y;
		RaycastHit golpe;
		if (Physics.Raycast(suelo + Vector3.up * 8f, Vector3.down, out golpe, 20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
		{
			suelo = golpe.point;
		}
		transform.SetPositionAndRotation(suelo, Quaternion.LookRotation(frente));

		float velocidad = agente.velocity.magnitude;
		float suave = 1f - Mathf.Exp(-8f * Time.deltaTime);
		marcha = Mathf.Lerp(marcha, Mathf.Clamp01(velocidad / 40f), suave);
		correr = Mathf.Lerp(correr, Mathf.InverseLerp(ia.velocidadPatrulla * 1.1f, ia.velocidadPersecucion, velocidad), suave);
		agarrar = Mathf.Lerp(agarrar, ia.Atacando ? 1f : 0f, 1f - Mathf.Exp(-14f * Time.deltaTime));
		pensar = Mathf.MoveTowards(pensar, ia.Pensando ? 1f : 0f, Time.deltaTime * 1.6f);
		int pasoAntes = Mathf.FloorToInt(fase / Mathf.PI + 0.5f);
		fase += velocidad * Time.deltaTime / Mathf.Lerp(pasoCaminando, pasoCorriendo, correr) * Mathf.PI;
		if (Mathf.FloorToInt(fase / Mathf.PI + 0.5f) != pasoAntes && SonidosJuego.Actual != null)
		{
			// Un pie acaba de apoyar.
			SonidosJuego.TocarEn(SonidosJuego.Actual.pasosProfesor, suelo + Vector3.up * 2f, Mathf.Lerp(0.7f, 1f, correr), Mathf.Lerp(380f, 520f, correr));
		}

		// Gira la cabeza hacia vos solo cuando te vio.
		Quaternion quiere = Quaternion.identity;
		if (ia.Persiguiendo)
		{
			Vector3 hacia = transform.InverseTransformDirection(ia.Target.transform.position + Vector3.up * 8f - cabeza.position);
			quiere = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(Vector3.forward, hacia), 55f);
		}
		if (ia.Pensando)
		{
			// Mira para los dos lados, como revisando.
			quiere = Quaternion.Euler(8f, Mathf.Sin(Time.time * 1.5f) * 48f, 0f);
		}
		mirada = Quaternion.Slerp(mirada, quiere, suave);
		Posar(fase, marcha, correr, agarrar, pensar, mirada);
	}

	// fase: en que punto del paso esta. Los demas valores van de 0 a 1.
	public void Posar(float fase, float marcha, float correr, float agarrar, float pensar, Quaternion mirada)
	{
		cadera.localPosition = caderaInicial;
		for (int i = 0; i < huesos.Length; i++)
		{
			huesos[i].localRotation = giroInicial[i];
		}
		float respira = Mathf.Sin(Time.time * 1.6f) * (1f - marcha);
		cintura.Rotate(transform.right, Mathf.Lerp(2f, 14f, correr) + respira, Space.World);
		cintura.Rotate(transform.up, Mathf.Sin(fase) * Mathf.Lerp(5f, 10f, correr) * marcha, Space.World);

		for (int i = 0; i < 2; i++)
		{
			float signo = i == 0 ? -1f : 1f;
			float f = fase + i * Mathf.PI;
			float zancada = (Mathf.Sin(f) * Mathf.Lerp(27f, 40f, correr) + Mathf.Lerp(3f, 12f, correr)) * marcha;
			float rodilla = Mathf.Lerp(3f, Mathf.Lerp(8f, 22f, correr) + Mathf.Max(0f, Mathf.Cos(f)) * Mathf.Lerp(42f, 80f, correr), marcha);
			Apuntar(muslo[i], pierna[i], Direccion(zancada, signo * 0.07f));
			Apuntar(pierna[i], pie[i], Direccion(zancada - rodilla, signo * 0.03f));
			float enElAire = Mathf.Max(0f, Mathf.Cos(f)) * marcha;
			pie[i].rotation = transform.rotation * Quaternion.Euler(Mathf.Lerp(0f, 35f, enElAire), 0f, 0f) * pieInicial[i];

			// Los brazos van al reves que las piernas.
			float balanceo = -Mathf.Sin(f) * Mathf.Lerp(20f, 42f, correr) * marcha;
			float codo = Mathf.Lerp(12f, 85f, correr);
			Vector3 arriba = Vector3.Slerp(Direccion(balanceo - 4f, signo * 0.24f), new Vector3(signo * 0.25f, -0.12f, 1f).normalized, agarrar);
			Vector3 abajo = Vector3.Slerp(Direccion(balanceo + codo, signo * 0.12f), new Vector3(signo * -0.02f, 0.12f, 1f).normalized, agarrar);
			if (pensar > 0f)
			{
				// Una mano en la pera y el otro brazo cruzado abajo.
				float p = Mathf.SmoothStep(0f, 1f, pensar);
				arriba = Vector3.Slerp(arriba, i == 1 ? new Vector3(0.12f, -0.8f, 0.55f).normalized : new Vector3(-0.22f, -0.92f, 0.32f).normalized, p);
				abajo = Vector3.Slerp(abajo, i == 1 ? new Vector3(-0.42f, 0.86f, 0.28f).normalized : new Vector3(0.86f, 0.12f, 0.5f).normalized, p);
			}
			Apuntar(brazo[i], antebrazo[i], arriba);
			Apuntar(antebrazo[i], mano[i], abajo);
		}
		cabeza.rotation = transform.rotation * mirada * Quaternion.Inverse(transform.rotation) * cabeza.rotation;

		// Apoya en el piso el pie que este mas abajo.
		float mas = float.MaxValue;
		for (int i = 0; i < 2; i++)
		{
			mas = Mathf.Min(mas, transform.InverseTransformPoint(pie[i].position).y - altoTalon);
			mas = Mathf.Min(mas, transform.InverseTransformPoint(punta[i].position).y - altoPunta);
		}
		cadera.position -= transform.up * mas * transform.lossyScale.y;
	}

	private static Vector3 Direccion(float gradosAdelante, float haciaAfuera)
	{
		float r = gradosAdelante * Mathf.Deg2Rad;
		return new Vector3(haciaAfuera, -Mathf.Cos(r), Mathf.Sin(r)).normalized;
	}

	private void Apuntar(Transform hueso, Transform siguiente, Vector3 direccion)
	{
		hueso.rotation = Quaternion.FromToRotation(siguiente.position - hueso.position, transform.TransformDirection(direccion)) * hueso.rotation;
	}
}
