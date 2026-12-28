using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
	public Transform CameraPlayer;

	public Lintern linterna;

	public Juego juego;

	public CharacterController Player;

	[Header("Opciones de personaje")]
	public float walkSpeed = 6f;

	public float runSpeed = 10f;

	public float jumpSpeed = 8f;

	public float gravity = 20f;

	[Header("Aire para correr")]
	[Tooltip("Segundos que puede correr sin parar")]
	public float segundosCorriendo = 6f;

	[Tooltip("Segundos que tarda en recuperar todo el aire")]
	public float segundosRecuperando = 8f;

	[Tooltip("Si se queda sin aire, no puede correr hasta juntar esta parte (0 a 1)")]
	public float aireMinimo = 0.25f;

	[Header("Opciones de camara")]
	public Camera cam;

	public float mouseHorizontal = 3f;

	public float mouseVertical = 2f;

	public float minRotation = -65f;

	public float maxRotation = 60f;

	[Header("Libros y puertas")]
	public float alcance = 40f;

	public float horasPorLibro = 100f;

	[Tooltip("Texto del centro de la pantalla que avisa que se puede usar")]
	public Text aviso;

	// Lo usa el profesor para escuchar los pasos.
	public bool Corriendo { get; private set; }

	// Aire que queda para correr, de 0 a 1.
	public float Aire { get; private set; }

	// Se quedo sin aire: tiene que caminar un rato.
	public bool Agotado { get; private set; }

	// Esta adentro de un armario.
	public bool Escondido
	{
		get { return armario != null; }
	}

	// En ese armario justo.
	public bool EstaEn(Escondite cual)
	{
		return armario != null && armario == cual;
	}

	private Escondite armario;

	private IAVidaSeguir profesor;

	private Vector3 lugarCamara;

	private float giroAdentro;

	private float sinCorrer;

	private float sacudida;

	private float h_mouse;

	private float v_mouse;

	private Vector3 move = Vector3.zero;

	private float caminado;

	private void Start()
	{
		Player = GetComponent<CharacterController>();
		profesor = FindFirstObjectByType<IAVidaSeguir>();
		lugarCamara = cam.transform.localPosition;
		Aire = 1f;
		Ajustes.AtraparMouse();
	}

	private void Update()
	{
		if (Pausa.GameIsPaused)
		{
			return;
		}
		if (PantallaAcertijo.Abierta)
		{
			// Resolviendo un acertijo: se queda quieto, pero el juego sigue.
			Corriendo = false;
			Respirar();
			if (Player.enabled)
			{
				Avanzar(new Vector3(0f, move.y, 0f), false);
			}
			Avisar("", "");
			return;
		}
		Mirar();
		if (Escondido)
		{
			Corriendo = false;
		}
		else if (!juego.Termino)
		{
			Mover();
		}
		Respirar();
		Usar();
	}

	private void Mirar()
	{
		h_mouse = mouseHorizontal * Input.GetAxis("Mouse X");
		v_mouse += mouseVertical * Input.GetAxis("Mouse Y");
		v_mouse = Mathf.Clamp(v_mouse, minRotation, maxRotation);
		sacudida = Mathf.MoveTowards(sacudida, 0f, Time.deltaTime * 1.4f);
		float temblor = sacudida * sacudida * Mathf.Sin(Time.time * 38f) * 9f;
		if (Escondido)
		{
			// Adentro del armario solo gira un poco la cabeza.
			giroAdentro = Mathf.Clamp(giroAdentro + h_mouse, -armario.giro, armario.giro);
			cam.transform.localEulerAngles = new Vector3(Mathf.Clamp(0f - v_mouse, -20f, 25f), giroAdentro, 0f);
			return;
		}
		cam.transform.localEulerAngles = new Vector3(0f - v_mouse + temblor * 0.6f, 0f, temblor);
		transform.Rotate(0f, h_mouse, 0f);
	}

	// Gasta aire al correr y lo recupera caminando o quieto.
	private void Respirar()
	{
		if (Corriendo)
		{
			sinCorrer = 0f;
			Aire = Mathf.Max(0f, Aire - Time.deltaTime / segundosCorriendo);
			if (Aire <= 0f)
			{
				Agotado = true;
				Corriendo = false;
				if (Voces.Decir("sin-aire") <= 0f)
				{
					SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.jadeo : null, 0.7f);
				}
			}
			return;
		}
		sinCorrer += Time.deltaTime;
		if (sinCorrer > 0.8f)
		{
			Aire = Mathf.Min(1f, Aire + Time.deltaTime / segundosRecuperando);
		}
		if (Agotado && Aire >= aireMinimo)
		{
			Agotado = false;
		}
	}

	// Lo llama el profesor cuando te pega: te saca del armario y te da aire para escapar.
	public void RecibirGolpe()
	{
		if (Escondido)
		{
			SalirDelArmario();
		}
		if (PantallaAcertijo.Abierta)
		{
			PantallaAcertijo.Actual.Cerrar();
		}
		sacudida = 1f;
		Aire = Mathf.Max(Aire, 0.7f);
		Agotado = false;
	}

	private void Esconderse(Escondite cual)
	{
		profesor.SeEsconde();
		armario = cual;
		Corriendo = false;
		linterna.Guardar(true);
		Player.enabled = false;
		float alto = transform.position.y - (cam.transform.position.y - cual.ojos.position.y);
		transform.SetPositionAndRotation(new Vector3(cual.ojos.position.x, alto, cual.ojos.position.z), cual.ojos.rotation);
		cam.transform.position = cual.ojos.position;
		giroAdentro = 0f;
		v_mouse = 0f;
		move = Vector3.zero;
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.armario : null, 0.8f);
	}

	private void SalirDelArmario()
	{
		Vector3 lugar = armario.salida.position;
		RaycastHit piso;
		if (Physics.Raycast(lugar + Vector3.up * 12f, Vector3.down, out piso, 40f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
		{
			lugar.y = piso.point.y + Player.height * transform.lossyScale.y / 2f + 0.3f;
		}
		transform.SetPositionAndRotation(lugar, Quaternion.Euler(0f, armario.ojos.eulerAngles.y + giroAdentro, 0f));
		cam.transform.localPosition = lugarCamara;
		armario = null;
		Player.enabled = true;
		linterna.Guardar(false);
		SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.armario : null, 0.8f);
	}

	private void Mover()
	{
		if (Player.isGrounded)
		{
			Vector3 direccion = Vector3.ClampMagnitude(new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")), 1f);
			bool shift = !Agotado && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
			Corriendo = shift && direccion.sqrMagnitude > 0.01f;
			move = transform.TransformDirection(direccion) * (shift ? runSpeed : walkSpeed);
		}
		Avanzar(move, Player.isGrounded && Input.GetKey(KeyCode.Space));
		Pasos();
	}

	private void Avanzar(Vector3 velocidad, bool salta)
	{
		Vector3 plano = new Vector3(velocidad.x, 0f, velocidad.z);
		float subida = 0f;
		if (salta)
		{
			velocidad.y = jumpSpeed;
		}
		else if (Player.isGrounded)
		{
			subida = Subida(plano);
			// Lo mantiene pegado al piso, asi no va a los saltitos al bajar escaleras.
			velocidad.y = subida > 0f ? -2f : -plano.magnitude * 0.85f - 2f;
		}
		velocidad.y -= gravity * Time.deltaTime;
		if (subida > 0f)
		{
			// Al subir una escalera primero se levanta, despues avanza y despues apoya:
			// si no, se traba cuando roza una pared.
			float alto = subida * Time.deltaTime + 0.3f;
			Player.Move(Vector3.up * alto);
			Player.Move(plano * Time.deltaTime);
			Player.Move(Vector3.down * (alto + 0.3f));
		}
		else
		{
			Player.Move(velocidad * Time.deltaTime);
		}
		move = velocidad;
	}

	// Cuanto tiene que subir por segundo para seguir la inclinacion del piso (0 si es plano o baja).
	private float Subida(Vector3 plano)
	{
		float mayor = 0f;
		for (int i = 0; i < 2; i++)
		{
			// Mira abajo del cuerpo y tambien un poco mas adelante.
			Vector3 desde = transform.position + plano.normalized * (i * 7.5f);
			RaycastHit piso;
			if (Physics.Raycast(desde, Vector3.down, out piso, 20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
				&& piso.normal.y > 0.7f && piso.normal.y < 0.999f)
			{
				mayor = Mathf.Max(mayor, -(piso.normal.x * plano.x + piso.normal.z * plano.z) / piso.normal.y);
			}
		}
		return mayor;
	}

	private void Usar()
	{
		if (juego.Termino)
		{
			Avisar("", "");
			return;
		}
		bool toca = Input.GetKeyDown(KeyCode.E);
		if (Escondido)
		{
			Avisar("E: salir", "E: get out");
			if (toca)
			{
				SalirDelArmario();
			}
			return;
		}
		GameObject objeto = BuscarObjeto();
		Escondite cual = objeto != null ? objeto.GetComponent<Escondite>() : null;
		Puerta puerta = Mira(Puerta.Cercana) ? Puerta.Cercana : null;
		if (cual != null)
		{
			Avisar("E: esconderse", "E: hide");
			if (toca)
			{
				Esconderse(cual);
			}
		}
		else if (objeto != null && objeto.GetComponent<IUsable>() != null)
		{
			IUsable usable = objeto.GetComponent<IUsable>();
			Avisar(usable.Aviso(false), usable.Aviso(true));
			if (toca)
			{
				usable.Usar(this);
			}
		}
		else if (objeto != null && objeto.GetComponent<Termica>() != null)
		{
			Termica termica = objeto.GetComponent<Termica>();
			Avisar(termica.Subida ? "·" : "E: levantar la térmica", termica.Subida ? "·" : "E: turn the power on");
			if (toca)
			{
				termica.Subir();
			}
		}
		else if (objeto != null)
		{
			bool pila = objeto.GetComponent<Pila>() != null;
			Avisar(pila ? "E: agarrar pila" : "E: agarrar libro", pila ? "E: take battery" : "E: take book");
			if (toca)
			{
				Agarrar(objeto);
			}
		}
		else if (puerta != null && puerta.trabada && puerta.llave != TipoDeLlave.Ninguna)
		{
			bool tengo = Llavero.Tiene(puerta.llave);
			Llavero.Actual.Descubrir(puerta.llave);
			Avisar(tengo ? "E: abrir con la " + Llavero.Nombre(puerta.llave, false) : "Cerrada con llave", tengo ? "E: use the " + Llavero.Nombre(puerta.llave, true) : "Locked");
			if (toca)
			{
				ProbarLlave(puerta, tengo);
			}
		}
		else if (puerta != null && puerta.trabada)
		{
			Avisar("Cerrada con llave", "Locked");
			if (toca)
			{
				SonidosJuego.Tocar(SonidosJuego.Actual != null ? SonidosJuego.Actual.trabada : null, 0.8f);
				HudJuego.Mensaje("Te faltan " + juego.Faltan + " horas para poder salir", "You need " + juego.Faltan + " more hours to get out", 3f);
			}
		}
		else if (puerta != null)
		{
			Avisar(puerta.abrir ? "E: cerrar" : "E: abrir", puerta.abrir ? "E: close" : "E: open");
			if (toca)
			{
				puerta.Alternar();
			}
		}
		else
		{
			Avisar("·", "·");
		}
	}

	private void ProbarLlave(Puerta puerta, bool tengo)
	{
		SonidosJuego s = SonidosJuego.Actual;
		if (tengo)
		{
			SonidosJuego.Tocar(s != null ? s.candado : null, 0.9f);
			Llavero.Actual.AbrirZona(puerta.llave);
			puerta.Abrir();
			HudJuego.Mensaje("Se abrió: " + Llavero.Zona(puerta.llave, false), "Unlocked: " + Llavero.Zona(puerta.llave, true), 4f);
			return;
		}
		SonidosJuego.Tocar(s != null ? s.trabada : null, 0.8f);
		Voces.Decir("cerrada", 12f);
		HudJuego.Mensaje("Necesitás la " + Llavero.Nombre(puerta.llave, false), "You need the " + Llavero.Nombre(puerta.llave, true), 4f);
	}

	// La puerta se usa solo si esta para el lado que mira el jugador, no a su espalda.
	private bool Mira(Puerta puerta)
	{
		if (puerta == null)
		{
			return false;
		}
		Vector3 hacia = puerta.transform.position - transform.position;
		hacia.y = 0f;
		return hacia.magnitude < 9f || Vector3.Angle(transform.forward, hacia) < 75f;
	}

	private void Avisar(string espanol, string ingles)
	{
		if (aviso != null)
		{
			aviso.text = Ajustes.Ingles ? ingles : espanol;
		}
	}

	private void Agarrar(GameObject objeto)
	{
		SonidosJuego s = SonidosJuego.Actual;
		Pila pila = objeto.GetComponent<Pila>();
		if (pila != null)
		{
			linterna.Cargar(pila.carga);
			SonidosJuego.Tocar(s != null ? s.pila : null, 0.8f);
			Voces.Decir("pila");
		}
		else
		{
			juego.SumarHoras(horasPorLibro);
			Reparto.Actual.SeAgarro(objeto);
			SonidosJuego.Tocar(s != null ? s.libro : null, 0.9f);
			Voces.Decir("libro", 1f);
		}
		objeto.SetActive(false);
		Destroy(objeto);
	}

	// Suena un paso cada tantos metros recorridos; corriendo es mas fuerte.
	private void Pasos()
	{
		Vector3 v = Player.velocity;
		v.y = 0f;
		if (!Player.isGrounded || v.magnitude < 15f)
		{
			caminado = 20f;
			return;
		}
		caminado += v.magnitude * Time.deltaTime;
		if (caminado >= 34f)
		{
			caminado = 0f;
			SonidosJuego s = SonidosJuego.Actual;
			SonidosJuego.Tocar(s != null ? s.pasosJugador : null, Corriendo ? 0.6f : 0.25f);
		}
	}

	// Busca un libro, una pila, un armario o una termica adelante. Las paredes tapan, pero las zonas invisibles de las puertas no.
	private GameObject BuscarObjeto()
	{
		// Los vidrios estan en la capa 2 (el profesor ve a traves de ellos), pero no se puede agarrar nada del otro lado.
		RaycastHit[] golpes = Physics.RaycastAll(CameraPlayer.position, CameraPlayer.forward, alcance, Physics.DefaultRaycastLayers | (1 << 2));
		System.Array.Sort(golpes, (a, b) => a.distance.CompareTo(b.distance));
		foreach (RaycastHit golpe in golpes)
		{
			if (golpe.collider.CompareTag("horas") || golpe.collider.GetComponent<Pila>() != null || golpe.collider.GetComponent<Escondite>() != null || golpe.collider.GetComponent<Termica>() != null || golpe.collider.GetComponent<IUsable>() != null)
			{
				return golpe.collider.gameObject;
			}
			if (!golpe.collider.isTrigger && !golpe.collider.transform.IsChildOf(transform))
			{
				return null;
			}
		}
		return null;
	}
}
