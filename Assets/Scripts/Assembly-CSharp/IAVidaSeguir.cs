using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// El profesor: patrulla la escuela, persigue si ve o escucha al jugador, lo busca un rato
// donde lo vio por ultima vez y, si te pega, se queda pensando unos segundos.
// Despues de perderte o de pegarte se va lejos un rato, para que puedas seguir buscando.
// Cuando suena el timbre deja de patrullar: corre siempre detras tuyo.
// Aprende durante la partida: descansa menos a medida que juntas libros y, si abusas de los armarios, los revisa.
public class IAVidaSeguir : MonoBehaviour
{
	private enum Estado { Patrulla, Persigue, Busca, Revisa, Piensa, Caza }

	public GameObject Target;

	public NavMeshAgent Agent;

	public Juego horasScript;

	[Header("Velocidades (el jugador camina a 72 y corre a 105)")]
	public float velocidadPatrulla = 42f;

	public float velocidadPersecucion = 86f;

	[Tooltip("Cuando ya sono el timbre")]
	public float velocidadEscape = 94f;

	[Header("Sentidos")]
	[Tooltip("Hasta donde te ve con la linterna prendida (12.8 = un metro)")]
	public float distanciaVision = 240f;

	public float anguloVision = 120f;

	[Tooltip("Parte de esa distancia si estas con la linterna apagada, pero en un piso con luz")]
	public float vistaConLuz = 0.8f;

	[Tooltip("Lo mismo, a oscuras")]
	public float vistaAOscuras = 0.45f;

	public float distanciaCerca = 40f;

	public float distanciaEscucha = 130f;

	[Header("Patrulla")]
	[Tooltip("Altura de cada piso, para que patrulle todos")]
	public float[] pisos = { 0f, 47.2f };

	[Tooltip("Cada cuanto cambia de piso al ir de un cuarto a otro (0 = nunca, 1 = siempre)")]
	public float cambiarDePiso = 0.25f;

	[Tooltip("Despues de perderte o de pegarte, durante estos segundos patrulla lejos tuyo")]
	public float tregua = 45f;

	[Tooltip("Mientras el patio esta cerrado hay menos lugar para escapar: la tregua dura esto")]
	public float treguaEncerrado = 80f;

	[Tooltip("Segundos que se queda revisando cada cuarto durante la tregua")]
	public float revisaEnTregua = 14f;

	[Tooltip("A que distancia tuya se va durante la tregua")]
	public float alejarse = 650f;

	[Tooltip("Si pasan estos segundos sin encontrarte, empieza a patrullar mas cerca")]
	public float paciencia = 110f;

	public float tiempoBusqueda = 5f;

	[Header("Lo que aprende")]
	[Tooltip("Cada cuantos libros se pone mas insistente")]
	public int librosPorPaso = 3;

	[Tooltip("Parte de la tregua, de la paciencia y de la distancia que pierde en cada paso")]
	public float masInsistente = 0.18f;

	[Tooltip("Cuanto mas rapido patrulla en cada paso (persiguiendo va siempre igual)")]
	public float masRapido = 0.07f;

	[Tooltip("Despues de que te escondiste estas veces empieza a revisar armarios (0 = nunca). Lo decide la dificultad")]
	public int escondidasParaAprender = 3;

	[Tooltip("Revisa armarios hasta esta distancia de donde te perdio")]
	public float armarioCerca = 190f;

	[Tooltip("Segundos parado frente al armario antes de abrirlo")]
	public float frenteAlArmario = 1.5f;

	[Header("Golpes")]
	[Tooltip("A esta distancia levanta la mano")]
	public float distanciaAtaque = 27f;

	[Tooltip("Segundos entre que levanta la mano y pega: es lo que tenes para esquivarlo")]
	public float preparacionGolpe = 0.45f;

	[Tooltip("Si al bajar la mano estas mas lejos que esto, le erra")]
	public float alcanceGolpe = 32f;

	[Tooltip("Segundos que se queda pensando despues de pegarte, para que puedas escapar")]
	public float pausaTrasGolpe = 5f;

	[Tooltip("Se frena a esta distancia, para quedar frente al jugador")]
	public float distanciaFrenado = 18f;

	private Estado estado = Estado.Patrulla;
	private PlayerController jugador;
	private Vector3 ultimoLugar;
	private Vector3 pedido;
	private float espera;
	private float proximoVistazo;
	private float proximoGolpe;
	private float golpeEn;
	private float proximaPista;
	private bool loDetecta;
	private bool vioEsconderse;
	private NavMeshPath camino;
	private LugarEscondido[] cuartos;
	private readonly Queue<string> visitados = new Queue<string>();
	private float treguaHasta;
	private float ultimaVez;
	private float mirando;
	private Escondite[] armarios;
	private readonly Queue<Escondite> porRevisar = new Queue<Escondite>();
	private Escondite revisando;
	private bool abriendo;
	private float proximaEscondida;
	private bool sigueAtento;

	// Cuantas veces se escondio el jugador en esta partida.
	public int Escondidas { get; private set; }

	private void Start()
	{
		jugador = Target.GetComponentInParent<PlayerController>();
		camino = new NavMeshPath();
		cuartos = FindObjectsByType<LugarEscondido>(FindObjectsSortMode.None);
		armarios = FindObjectsByType<Escondite>(FindObjectsSortMode.None);
		ultimaVez = Time.time;
		treguaHasta = Time.time + Tregua() * 0.5f;
		// Alta para que doble cerrado: con menos se pasa de largo en las puertas.
		Agent.acceleration = 1400f;
		Agent.angularSpeed = 480f;
		Agent.stoppingDistance = 12f;
		// Es el unico que camina: sin esto se frena raspando contra los muebles.
		Agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
		NavMesh.pathfindingIterationsPerFrame = 1000;
	}

	private void Update()
	{
		if (Pausa.GameIsPaused || !Agent.isOnNavMesh)
		{
			return;
		}
		if (estado == Estado.Piensa)
		{
			Pensar();
			return;
		}
		if (Time.time >= proximoVistazo)
		{
			proximoVistazo = Time.time + 0.15f;
			loDetecta = Detecta();
			AbrirPuertas();
		}
		if (loDetecta)
		{
			estado = Estado.Persigue;
			ultimaVez = Time.time;
			sigueAtento = false;
			// A la altura de los pies: si se sube a un escritorio, que no lo busque en el piso de arriba.
			ultimoLugar = Target.transform.position + Vector3.down * 14f;
		}
		else if (horasScript.Escapando && estado != Estado.Caza)
		{
			estado = Estado.Caza;
			proximaPista = 0f;
		}

		switch (estado)
		{
			case Estado.Persigue:
				Agent.speed = horasScript.Escapando ? velocidadEscape : velocidadPersecucion;
				IrA(ultimoLugar);
				if (loDetecta)
				{
					FrenarAdelante();
				}
				else
				{
					estado = Estado.Busca;
					espera = tiempoBusqueda;
				}
				break;
			case Estado.Busca:
				if (Llego())
				{
					transform.Rotate(0f, 120f * Time.deltaTime, 0f);
					espera -= Time.deltaTime;
					if (espera <= 0f && !BuscarArmarios(ultimoLugar))
					{
						Relajarse();
					}
				}
				break;
			case Estado.Revisa:
				RevisarArmarios();
				break;
			case Estado.Caza:
				Cazar();
				break;
			default:
				Agent.speed = Paso();
				if (Llego())
				{
					// Antes de seguir le da una mirada al cuarto.
					mirando -= Time.deltaTime;
					transform.Rotate(0f, Mathf.Sin(Time.time * 0.9f) * 60f * Time.deltaTime, 0f);
					if (mirando <= 0f && Time.time >= treguaHasta && Random.value < 0.3f && BuscarArmarios(transform.position))
					{
						// Si ya conoce el truco, a veces abre el armario del cuarto por las dudas.
						break;
					}
					if (mirando <= 0f)
					{
						// En la tregua se queda mas en cada cuarto: te deja respirar.
						mirando = Time.time < treguaHasta ? Random.Range(revisaEnTregua * 0.6f, revisaEnTregua) : Random.Range(0.6f, 2.2f);
						ElegirDestino();
					}
				}
				break;
		}
		Pegar();
	}

	// Ya sono el timbre: corre siempre hacia donde anda el jugador, aunque no lo vea.
	private void Cazar()
	{
		Agent.speed = velocidadEscape;
		if (Time.time < proximaPista && !Llego())
		{
			return;
		}
		proximaPista = Time.time + 2.5f;
		Vector2 azar = Random.insideUnitCircle * 90f;
		NavMeshHit lugar;
		if (NavMesh.SamplePosition(Target.transform.position + new Vector3(azar.x, -14f, azar.y), out lugar, 30f, NavMesh.AllAreas))
		{
			ultimoLugar = lugar.position;
		}
		IrA(ultimoLugar);
	}

	private float Tregua()
	{
		return (Llavero.Abierta(TipoDeLlave.Patio) ? tregua : treguaEncerrado) * Paciencia();
	}

	// Cuantas veces se puso mas insistente: una cada tantos libros.
	private int Pasos()
	{
		Reparto r = Reparto.Actual;
		return r == null ? 0 : (r.Total - r.Quedan) / Mathf.Max(1, librosPorPaso);
	}

	// 1 al empezar, y baja a medida que el jugador junta libros.
	private float Paciencia()
	{
		return Mathf.Max(0.4f, 1f - masInsistente * Pasos());
	}

	private float Paso()
	{
		return velocidadPatrulla * (1f + masRapido * Pasos());
	}

	private void Relajarse()
	{
		estado = Estado.Patrulla;
		// Si solo vino por una baldosa y no te encontro, no se va lejos: sigue dando vueltas por ahi.
		treguaHasta = sigueAtento ? Time.time : Time.time + Tregua();
		sigueAtento = false;
		mirando = 0f;
	}

	// ---------- los armarios

	private bool ConoceElTruco
	{
		get { return escondidasParaAprender > 0 && Escondidas >= escondidasParaAprender; }
	}

	// Elige los armarios mas cercanos a un lugar: uno, o dos si el jugador se escondio muchisimo.
	private bool BuscarArmarios(Vector3 lugar)
	{
		porRevisar.Clear();
		revisando = null;
		if (!ConoceElTruco)
		{
			return false;
		}
		List<Escondite> cerca = new List<Escondite>();
		foreach (Escondite e in armarios)
		{
			if (Mathf.Abs(Piso(e.transform.position.y) - Piso(lugar.y)) < 1f && LejosEnPlano(e.transform.position, lugar) < armarioCerca && LlegaAl(e))
			{
				cerca.Add(e);
			}
		}
		cerca.Sort((a, b) => LejosEnPlano(a.transform.position, lugar).CompareTo(LejosEnPlano(b.transform.position, lugar)));
		int cuantos = Escondidas >= escondidasParaAprender * 2 ? 2 : 1;
		for (int i = 0; i < cerca.Count && i < cuantos; i++)
		{
			porRevisar.Enqueue(cerca[i]);
		}
		if (porRevisar.Count == 0)
		{
			return false;
		}
		estado = Estado.Revisa;
		return true;
	}

	private static float LejosEnPlano(Vector3 a, Vector3 b)
	{
		return new Vector2(a.x - b.x, a.z - b.z).magnitude;
	}

	private bool Frente(Escondite e, out Vector3 lugar)
	{
		NavMeshHit piso;
		bool hay = NavMesh.SamplePosition(e.salida.position + Vector3.down * 12f, out piso, 20f, NavMesh.AllAreas);
		lugar = piso.position;
		return hay;
	}

	// Puede ir caminando y no esta del otro lado de una puerta con llave ni a la vuelta de la escuela.
	private bool LlegaAl(Escondite e)
	{
		Vector3 lugar;
		if (!Frente(e, out lugar) || !Agent.CalculatePath(lugar, camino) || camino.status != NavMeshPathStatus.PathComplete)
		{
			return false;
		}
		float largo = 0f;
		Vector3[] c = camino.corners;
		for (int i = 1; i < c.Length; i++)
		{
			largo += Vector3.Distance(c[i - 1], c[i]);
		}
		return largo < armarioCerca * 2f;
	}

	// Camina hasta el armario, se para adelante un momento y lo abre.
	private void RevisarArmarios()
	{
		Agent.speed = Paso() * 1.35f;
		if (revisando == null)
		{
			if (porRevisar.Count == 0)
			{
				Relajarse();
				return;
			}
			revisando = porRevisar.Dequeue();
			abriendo = false;
			Vector3 lugar;
			Frente(revisando, out lugar);
			pedido = lugar;
			Agent.SetDestination(lugar);
			return;
		}
		if (!abriendo)
		{
			if (Llego())
			{
				abriendo = true;
				espera = frenteAlArmario;
			}
			return;
		}
		Vector3 hacia = revisando.transform.position - transform.position;
		hacia.y = 0f;
		if (hacia.sqrMagnitude > 1f)
		{
			transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(hacia), 300f * Time.deltaTime);
		}
		espera -= Time.deltaTime;
		if (espera > 0f)
		{
			return;
		}
		SonidosJuego.TocarEn(SonidosJuego.Actual != null ? SonidosJuego.Actual.armario : null, revisando.transform.position + Vector3.up * 14f, 1f, 420f);
		if (jugador.EstaEn(revisando))
		{
			// Te encontro: es como si te hubiera visto entrar.
			vioEsconderse = true;
			loDetecta = true;
			ultimaVez = Time.time;
			ultimoLugar = Target.transform.position + Vector3.down * 14f;
			estado = Estado.Persigue;
		}
		revisando = null;
	}

	// Escucho un ruido fuerte (por ejemplo, la termica): va a ver que paso.
	public void Escuchar(Vector3 lugar)
	{
		if (estado != Estado.Patrulla && estado != Estado.Busca && estado != Estado.Revisa)
		{
			return;
		}
		NavMeshHit piso;
		if (NavMesh.SamplePosition(lugar + Vector3.down * 12f, out piso, 30f, NavMesh.AllAreas))
		{
			estado = Estado.Busca;
			espera = tiempoBusqueda;
			ultimoLugar = pedido = piso.position;
			Agent.speed = velocidadPatrulla * 1.6f;
			Agent.SetDestination(piso.position);
		}
	}

	// Un ruido que solo se escucha de cerca y en el mismo piso (una baldosa floja).
	public void Escuchar(Vector3 lugar, float alcance)
	{
		if (Mathf.Abs(lugar.y - Piso(transform.position.y)) < 25f && Vector3.Distance(lugar, transform.position) <= alcance)
		{
			sigueAtento = estado == Estado.Patrulla || sigueAtento;
			Escuchar(lugar);
		}
	}

	// Primero levanta la mano y recien despues pega: si saliste corriendo, le erra.
	private void Pegar()
	{
		if (golpeEn > 0f)
		{
			if (Time.time < golpeEn)
			{
				return;
			}
			golpeEn = 0f;
			proximoGolpe = Time.time + 0.7f;
			if (loDetecta && Distancia() <= alcanceGolpe)
			{
				Golpear();
			}
		}
		else if (loDetecta && Time.time >= proximoGolpe && Distancia() <= distanciaAtaque)
		{
			golpeEn = Time.time + preparacionGolpe;
			SonidosJuego.TocarEn(SonidosJuego.Actual != null ? SonidosJuego.Actual.manotazo : null, transform.position, 0.8f, 200f);
		}
	}

	private void Golpear()
	{
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.golpe : null, 1f);
		horasScript.RecibirGolpe();
		jugador.RecibirGolpe();
		vioEsconderse = false;
		loDetecta = false;
		estado = Estado.Piensa;
		espera = pausaTrasGolpe;
		ultimaVez = Time.time;
		Agent.ResetPath();
		Agent.velocity = Vector3.zero;
	}

	// Se queda en el lugar mirando para los costados. En ese rato no te ve ni te escucha.
	private void Pensar()
	{
		espera -= Time.deltaTime;
		float pasado = pausaTrasGolpe - espera;
		if (pasado > 1.2f)
		{
			transform.Rotate(0f, Mathf.Sin((pasado - 1.2f) * 1.7f) * 55f * Time.deltaTime, 0f);
		}
		if (espera <= 0f)
		{
			ultimoLugar = transform.position;
			espera = tiempoBusqueda * 0.5f;
			estado = Estado.Busca;
		}
	}

	private void FrenarAdelante()
	{
		Vector3 hacia = Target.transform.position - transform.position;
		if (Mathf.Abs(hacia.y) > 25f)
		{
			// Esta en el otro piso: que siga buscando la escalera.
			return;
		}
		hacia.y = 0f;
		float falta = hacia.magnitude - distanciaFrenado;
		// Va aflojando el paso: nunca avanza mas de lo que falta para llegar.
		if (falta <= 0f)
		{
			Agent.velocity = Vector3.zero;
			Agent.ResetPath();
		}
		else if (falta < 30f)
		{
			Agent.speed = Mathf.Clamp(falta * 6f, 20f, Agent.speed);
		}
		if (falta < 10f && hacia.sqrMagnitude > 1f)
		{
			transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(hacia), 360f * Time.deltaTime);
		}
	}

	// Pide un camino nuevo solo si el lugar cambio. Si lo pide en cada cuadro,
	// nunca termina de calcularlo y se queda clavado.
	private void IrA(Vector3 lugar)
	{
		if (Agent.pathPending || (Agent.hasPath && (lugar - pedido).sqrMagnitude < 9f))
		{
			return;
		}
		pedido = lugar;
		Agent.SetDestination(lugar);
	}

	private bool Llego()
	{
		return !Agent.pathPending && (!Agent.hasPath || Agent.remainingDistance <= Agent.stoppingDistance + 3f);
	}

	// Subirte a una mesa no te salva, pero a traves del piso no te escucha ni te pega.
	public float Distancia()
	{
		Vector3 hasta = Target.transform.position - transform.position;
		hasta.y = Mathf.Max(0f, Mathf.Abs(hasta.y) - 14f) * 5f;
		return hasta.magnitude;
	}

	private bool Detecta()
	{
		// Escondido en un armario solo te encuentra si te vio entrar.
		if (jugador.Escondido)
		{
			return vioEsconderse;
		}
		float distancia = Distancia();
		if (jugador.Corriendo && distancia <= distanciaEscucha)
		{
			return true;
		}
		if (distancia > distanciaVision * Claridad())
		{
			return false;
		}
		Vector3 hacia = Target.transform.position - transform.position;
		hacia.y = 0f;
		// Si ya lo persigue o lo tiene pegado, lo nota aunque este de espaldas.
		bool atento = estado == Estado.Persigue || distancia <= distanciaCerca;
		if (!atento && Vector3.Angle(transform.forward, hacia) > anguloVision / 2f)
		{
			return false;
		}
		return VeAlJugador();
	}

	// Que tan facil es verte: con la linterna prendida, con la luz del piso o a oscuras.
	private float Claridad()
	{
		if (jugador.linterna.Prendida)
		{
			return 1f;
		}
		return Energia.HayLuz(Target.transform.position) ? vistaConLuz : vistaAOscuras;
	}

	// Verdadero si no hay ninguna pared en el medio.
	private bool VeAlJugador()
	{
		Vector3 ojos = transform.position + Vector3.up * 12f;
		Vector3 hacia = Target.transform.position + Vector3.up * 5f - ojos;
		foreach (RaycastHit golpe in Physics.RaycastAll(ojos, hacia.normalized, hacia.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
		{
			Transform t = golpe.collider.transform;
			if (!t.IsChildOf(transform) && !t.IsChildOf(jugador.transform))
			{
				return false;
			}
		}
		return true;
	}

	// Lo avisa el jugador justo antes de meterse en un armario.
	public void SeEsconde()
	{
		vioEsconderse = estado != Estado.Piensa && (loDetecta || estado == Estado.Persigue) && VeAlJugador();
		if (Time.time < proximaEscondida)
		{
			// Entrar y salir varias veces seguidas cuenta como una sola.
			return;
		}
		proximaEscondida = Time.time + 8f;
		Escondidas++;
		if (Escondidas == escondidasParaAprender)
		{
			HudJuego.Mensaje("Me parece que ya sospecha de los armarios", "I think he's getting suspicious of the lockers", 5f);
		}
	}

	// Altura del piso que corresponde a un lugar.
	private float Piso(float altura)
	{
		float mejor = pisos[0];
		foreach (float p in pisos)
		{
			if (p <= altura + 3f && p > mejor)
			{
				mejor = p;
			}
		}
		return mejor;
	}

	// Va de cuarto en cuarto. Elige uno al azar que no haya visitado hace poco: lejos del jugador
	// durante la tregua, y mas cerca si hace mucho que no lo encuentra.
	private void ElegirDestino()
	{
		float yo = Piso(transform.position.y);
		bool lejos = Time.time < treguaHasta;
		// Si ni acercandose te encuentra, afloja y vuelve a patrullar por cualquier lado.
		float harto = paciencia * Paciencia();
		if (Time.time - ultimaVez > harto + 45f)
		{
			ultimaVez = Time.time;
		}
		bool cerca = !lejos && Time.time - ultimaVez > harto;
		float distancia = alejarse * Paciencia();
		bool cambia = Random.value < cambiarDePiso;
		List<KeyValuePair<float, LugarEscondido>> opciones = new List<KeyValuePair<float, LugarEscondido>>();
		for (int i = 0; i < 30 && cuartos.Length > 0; i++)
		{
			LugarEscondido l = cuartos[Random.Range(0, cuartos.Length)];
			if (!Llavero.Abierta(l.zona))
			{
				// Esa parte de la escuela todavia esta cerrada con llave.
				continue;
			}
			Vector3 lugar = l.transform.position;
			bool otroPiso = Mathf.Abs(Piso(lugar.y) - yo) > 1f;
			Vector3 hacia = lugar - Target.transform.position;
			float alJugador = new Vector2(hacia.x, hacia.z).magnitude + (Mathf.Abs(hacia.y) > 30f ? 400f : 0f);
			float puntos = Random.value;
			puntos -= visitados.Contains(l.cuarto) ? 1.5f : 0f;
			puntos -= otroPiso != cambia ? 1f : 0f;
			puntos -= lejos && alJugador < distancia ? 3f - alJugador / distancia : 0f;
			puntos += cerca ? 1.5f * (1f - Mathf.Clamp01(alJugador / 1200f)) : 0f;
			opciones.Add(new KeyValuePair<float, LugarEscondido>(-puntos, l));
		}
		opciones.Sort((a, b) => a.Key.CompareTo(b.Key));
		foreach (KeyValuePair<float, LugarEscondido> o in opciones)
		{
			Vector3 punto = o.Value.transform.position;
			punto.y = Piso(punto.y);
			NavMeshHit lugar;
			if (NavMesh.SamplePosition(punto, out lugar, 25f, NavMesh.AllAreas)
				&& Agent.CalculatePath(lugar.position, camino)
				&& camino.status == NavMeshPathStatus.PathComplete)
			{
				Agent.SetPath(camino);
				pedido = lugar.position;
				camino = new NavMeshPath();
				visitados.Enqueue(o.Value.cuarto);
				if (visitados.Count > 8)
				{
					visitados.Dequeue();
				}
				return;
			}
		}
	}

	private void AbrirPuertas()
	{
		foreach (Collider c in Physics.OverlapSphere(transform.position + Vector3.up * 8f, 15f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
		{
			Puerta puerta = c.GetComponentInParent<Puerta>();
			if (puerta != null)
			{
				puerta.Abrir();
			}
		}
	}

	// Las usa AnimacionProfesor para mover el cuerpo.
	public bool Persiguiendo
	{
		get { return estado == Estado.Persigue; }
	}

	public bool Atacando
	{
		get { return golpeEn > 0f; }
	}

	public bool Pensando
	{
		get { return estado == Estado.Piensa; }
	}

	public string EstadoActual
	{
		get { return estado.ToString(); }
	}
}
