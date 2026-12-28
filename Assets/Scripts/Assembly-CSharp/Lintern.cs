using UnityEngine;

// Linterna a pilas. Prendida se gasta y no se recarga sola: hay que buscar pilas.
// Si se agota, descansando un rato junta fuerza para unos segundos mas de luz debil.
public class Lintern : MonoBehaviour
{
	[Tooltip("Porcentaje de bateria con el que arranca")]
	public float Battery = 100f;

	public GameObject Light;

	[Tooltip("Porcentaje que gasta por segundo prendida (0.667 = dura dos minutos y medio)")]
	public float gasto = 0.667f;

	[Header("Cuando se agota")]
	[Tooltip("Segundos de luz debil que da despues de descansar")]
	public float segundosDeReserva = 10f;

	[Tooltip("Segundos que tiene que estar apagada para juntar esa reserva")]
	public float descanso = 12f;

	[Tooltip("Que tan fuerte alumbra con la reserva (1 = como con pilas)")]
	public float luzDeReserva = 0.45f;

	[Tooltip("Debajo de este porcentaje titila")]
	public float bateriaBaja = 20f;

	[Header("Modelo")]
	public Transform modelo;

	[Tooltip("El vidrio de adelante")]
	public Renderer lente;

	public Material lentePrendida;

	public Material lenteApagada;

	public bool Prendida
	{
		get { return Light.activeSelf; }
	}

	// Se quedo sin pilas.
	public bool Agotada
	{
		get { return Battery <= 0f; }
	}

	// Segundos que quedan de la reserva.
	public float Reserva { get; private set; }

	// Mayor que 0 un ratito despues de querer prenderla sin bateria.
	public float Rechazo { get; private set; }

	private Light luz;

	private float intensidad;
	private float cuidado = 1f;
	private float apagadaHace;
	private float titila = 1f;
	private float proximoTitileo;
	private bool yaAviso;

	private AnimacionProfesor profesor;
	private CharacterController jugador;
	private bool guardada;
	private bool estabaPrendida;
	private Vector3 lugarModelo;
	private Quaternion giroModelo;
	private float paso;
	private Vector2 atraso;

	// Adentro de un armario se apaga sola, y al salir vuelve como estaba.
	public void Guardar(bool guardar)
	{
		if (guardar)
		{
			estabaPrendida = Prendida;
			Light.SetActive(false);
		}
		else if (estabaPrendida && PuedePrender())
		{
			Light.SetActive(true);
		}
		guardada = guardar;
		if (modelo != null)
		{
			modelo.gameObject.SetActive(!guardar);
		}
	}

	private void Start()
	{
		luz = Light.GetComponentInChildren<Light>(true);
		intensidad = luz.intensity;
		profesor = FindFirstObjectByType<AnimacionProfesor>();
		jugador = GetComponentInParent<CharacterController>();
		if (modelo != null)
		{
			lugarModelo = modelo.localPosition;
			giroModelo = modelo.localRotation;
		}
	}

	public void Cargar(float porcentaje)
	{
		Battery = Mathf.Min(100f, Battery + porcentaje);
	}

	private bool PuedePrender()
	{
		return !Agotada || Reserva > 0f;
	}

	// De cerca la luz quemaba todo de blanco: la baja segun a que distancia ilumina.
	private void CuidarBrillo()
	{
		float distancia = 100f;
		RaycastHit golpe;
		if (Physics.Raycast(luz.transform.position, luz.transform.forward, out golpe, 100f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
		{
			distancia = golpe.distance;
		}
		if (profesor != null)
		{
			Vector3 hacia = profesor.transform.position + Vector3.up * 18f - luz.transform.position;
			if (Vector3.Angle(luz.transform.forward, hacia) < 35f)
			{
				distancia = Mathf.Min(distancia, hacia.magnitude);
			}
		}
		float quiere = Mathf.Lerp(0.16f, 1f, Mathf.InverseLerp(15f, 90f, distancia));
		cuidado = Mathf.Lerp(cuidado, quiere, 1f - Mathf.Exp(-10f * Time.deltaTime));
	}

	// Con poca bateria la luz baja y falla.
	private void Titilar()
	{
		if (Battery >= bateriaBaja)
		{
			titila = 1f;
			return;
		}
		if (Time.time >= proximoTitileo)
		{
			float debil = Agotada ? luzDeReserva : Mathf.Lerp(0.5f, 0.9f, Battery / bateriaBaja);
			bool falla = Random.value < 0.3f;
			titila = falla ? debil * 0.25f : debil;
			proximoTitileo = Time.time + (falla ? Random.Range(0.03f, 0.1f) : Random.Range(0.1f, 0.9f));
		}
	}

	private void Update()
	{
		if (Pausa.GameIsPaused)
		{
			return;
		}
		Rechazo = Mathf.Max(0f, Rechazo - Time.deltaTime);
		if (!guardada && Input.GetKeyDown(KeyCode.F))
		{
			Alternar();
		}
		if (Prendida)
		{
			Gastar();
		}
		else
		{
			apagadaHace += Time.deltaTime;
			if (Agotada && apagadaHace >= descanso)
			{
				Reserva = segundosDeReserva;
			}
		}
		CuidarBrillo();
		Titilar();
		luz.intensity = intensidad * cuidado * titila;
		if (lente != null)
		{
			lente.sharedMaterial = Prendida ? lentePrendida : lenteApagada;
		}
		Mecer();
	}

	private void Gastar()
	{
		apagadaHace = 0f;
		bool conPilas = !Agotada;
		if (conPilas)
		{
			Battery = Mathf.Max(0f, Battery - gasto * Time.deltaTime);
		}
		else
		{
			Reserva = Mathf.Max(0f, Reserva - Time.deltaTime);
		}
		if (PuedePrender())
		{
			return;
		}
		Light.SetActive(false);
		Sonar(false);
		Voces.Decir("sin-pilas", 40f);
		if (!yaAviso)
		{
			yaAviso = true;
			HudJuego.Mensaje("Se agotó la linterna. Buscá pilas, o dejala descansar para unos segundos más",
				"The flashlight is dead. Look for batteries, or let it rest for a few more seconds", 6f);
		}
	}

	// La mano se mueve un poco al caminar y se atrasa al girar.
	private void Mecer()
	{
		if (modelo == null)
		{
			return;
		}
		Vector3 v = jugador.enabled ? jugador.velocity : Vector3.zero;
		v.y = 0f;
		float fuerza = Mathf.Clamp01(v.magnitude / 90f);
		paso += v.magnitude * Time.deltaTime / 34f * Mathf.PI;
		Vector2 mouse = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
		atraso = Vector2.Lerp(atraso, Vector2.ClampMagnitude(mouse, 3f), 1f - Mathf.Exp(-9f * Time.deltaTime));
		modelo.localPosition = lugarModelo + new Vector3(Mathf.Sin(paso) * 0.006f * fuerza - atraso.x * 0.004f, Mathf.Abs(Mathf.Cos(paso)) * -0.008f * fuerza - atraso.y * 0.003f, 0f);
		modelo.localRotation = giroModelo * Quaternion.Euler(atraso.y * 1.2f, -atraso.x * 1.5f, 0f);
	}

	public void Alternar()
	{
		if (!Prendida && !PuedePrender())
		{
			Rechazo = 0.6f;
			Sonar(false);
			return;
		}
		Light.SetActive(!Prendida);
		apagadaHace = 0f;
		Sonar(true);
	}

	private void Sonar(bool funciona)
	{
		SonidosJuego s = SonidosJuego.Actual;
		if (s != null)
		{
			SonidosJuego.Tocar(funciona ? s.prenderLinterna : s.sinBateria, 0.6f);
		}
	}
}
