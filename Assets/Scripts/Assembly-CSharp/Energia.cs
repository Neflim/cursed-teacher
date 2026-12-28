using System.Collections.Generic;
using UnityEngine;

// Las tres partes de la instalacion electrica. Cada una tiene su propia termica.
public enum Circuito { PlantaBaja, PrimerPiso, Talleres }

// La luz de la escuela. Cada parte arranca a oscuras hasta que el jugador encuentra y levanta su termica.
// En cada partida la termica de cada parte aparece en un tablero distinto, y el tablero puede estar en otro lado:
// el de la planta baja esta en alguna zona cerrada con llave.
public class Energia : MonoBehaviour
{
	public static Energia Actual { get; private set; }

	[Tooltip("Partes que arrancan con luz: planta baja, primer piso, talleres. Normalmente ninguna")]
	public bool[] conLuzAlEmpezar = { false, false, false };

	[Tooltip("Cuando suena el timbre se corta la luz y hay que escapar con la linterna")]
	public bool cortarAlSonarTimbre = true;

	[Tooltip("Altura que separa la planta baja del primer piso. Los tubos de abajo cuelgan a 45.5 y el piso de arriba esta a 47.2")]
	public float mitad = 46.6f;

	[Header("Donde empiezan los talleres y los patios")]
	[Tooltip("Todo lo que tiene x menor que esto es de los talleres")]
	public float oeste = 14f;

	[Tooltip("Todo lo que tiene z menor que esto es de los talleres")]
	public float sur = 0f;

	[Tooltip("El patio de atras: x y z menores que estos")]
	public Vector2 patioDeAtras = new Vector2(358f, 549.5f);

	[Tooltip("Las luces no prenden todas juntas: cada una tarda hasta estos segundos")]
	public float demoraMaxima = 1.6f;

	private bool[] hayLuz;
	private Artefacto[] artefactos;
	private Termica[] termicas;

	private void Awake()
	{
		Actual = this;
		hayLuz = (bool[])conLuzAlEmpezar.Clone();
		artefactos = FindObjectsByType<Artefacto>(FindObjectsSortMode.None);
		termicas = FindObjectsByType<Termica>(FindObjectsSortMode.None);
		for (int c = 0; c < hayLuz.Length; c++)
		{
			DejarUna((Circuito)c, Random.Range(0, 1000));
		}
	}

	private void Start()
	{
		foreach (Artefacto a in artefactos)
		{
			a.Conectar(HayLuz(a.transform.position), 0f);
		}
		Juego.Actual.AlSonarTimbre += Cortar;
	}

	private void OnDestroy()
	{
		if (Juego.Actual != null)
		{
			Juego.Actual.AlSonarTimbre -= Cortar;
		}
		if (Actual == this)
		{
			Actual = null;
		}
	}

	// De todos los tableros de un circuito queda uno solo.
	private void DejarUna(Circuito circuito, int sorteo)
	{
		List<Termica> suyas = new List<Termica>();
		foreach (Termica t in termicas)
		{
			if (t.circuito == circuito)
			{
				suyas.Add(t);
			}
		}
		for (int i = 0; i < suyas.Count; i++)
		{
			suyas[i].gameObject.SetActive(i == sorteo % suyas.Count);
		}
	}

	// Que circuito alimenta este lugar.
	public Circuito De(Vector3 lugar)
	{
		if (lugar.y > mitad)
		{
			return Circuito.PrimerPiso;
		}
		bool talleres = lugar.x < oeste || lugar.z < sur || (lugar.x < patioDeAtras.x && lugar.z < patioDeAtras.y);
		return talleres ? Circuito.Talleres : Circuito.PlantaBaja;
	}

	// Hay luz electrica en este lugar?
	public static bool HayLuz(Vector3 lugar)
	{
		return Actual != null && Actual.Prendido(Actual.De(lugar));
	}

	public bool Prendido(Circuito circuito)
	{
		return hayLuz[(int)circuito];
	}

	public void Prender(Circuito circuito)
	{
		Cambiar(circuito, true);
	}

	private void Cortar()
	{
		if (!cortarAlSonarTimbre)
		{
			return;
		}
		for (int c = 0; c < hayLuz.Length; c++)
		{
			Cambiar((Circuito)c, false);
		}
	}

	private void Cambiar(Circuito circuito, bool luz)
	{
		hayLuz[(int)circuito] = luz;
		foreach (Artefacto a in artefactos)
		{
			if (a != null && De(a.transform.position) == circuito)
			{
				a.Conectar(luz, luz ? Random.Range(0.15f, demoraMaxima) : 0f);
			}
		}
		foreach (Termica t in termicas)
		{
			if (t != null && t.gameObject.activeSelf && t.circuito == circuito)
			{
				t.Mostrar(luz);
			}
		}
	}
}
