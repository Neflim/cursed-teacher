using System.Collections.Generic;
using UnityEngine;

// La voz del alumno. Usa los audios de la carpeta Assets/Resources/Voces segun el nombre del archivo:
// golpe-1, golpe-2, golpe-3... son todas versiones de "golpe" y elige una distinta cada vez.
// Si de algo no hay ningun audio, no dice nada. La lista de nombres esta en LEEME.txt, en esa carpeta.
public static class Voces
{
	private static Dictionary<string, List<AudioClip>> clips;
	private static readonly Dictionary<string, float> proxima = new Dictionary<string, float>();
	private static readonly Dictionary<string, AudioClip> ultima = new Dictionary<string, AudioClip>();
	private static AudioSource boca;
	private static int importancia;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Cargar()
	{
		clips = new Dictionary<string, List<AudioClip>>();
		proxima.Clear();
		ultima.Clear();
		foreach (AudioClip c in Resources.LoadAll<AudioClip>("Voces"))
		{
			string que = c.name.ToLower().Trim();
			int guion = que.LastIndexOf('-');
			int numero;
			if (guion > 0 && int.TryParse(que.Substring(guion + 1), out numero) && !que.StartsWith("intro"))
			{
				que = que.Substring(0, guion);
			}
			if (!clips.ContainsKey(que))
			{
				clips[que] = new List<AudioClip>();
			}
			clips[que].Add(c);
		}
	}

	public static bool Hay(string que)
	{
		return clips != null && clips.ContainsKey(que);
	}

	// Devuelve cuanto dura lo que dijo (0 si no dijo nada).
	// descanso: segundos hasta poder repetir lo mismo. peso: lo mas importante interrumpe a lo menos importante.
	public static float Decir(string que, float descanso = 6f, int peso = 1)
	{
		float volumen = Ajustes.Efectos ? Ajustes.VolumenEfectos : 0f;
		float cuando;
		if (!Hay(que) || volumen <= 0f || (proxima.TryGetValue(que, out cuando) && Time.unscaledTime < cuando))
		{
			return 0f;
		}
		if (boca == null)
		{
			// Sigue entre escenas, para que la ultima frase no se corte.
			GameObject g = new GameObject("Voz del alumno");
			Object.DontDestroyOnLoad(g);
			boca = g.AddComponent<AudioSource>();
			boca.playOnAwake = false;
		}
		if (boca.isPlaying && peso < importancia)
		{
			return 0f;
		}
		List<AudioClip> l = clips[que];
		AudioClip elegida = l[Random.Range(0, l.Count)];
		AudioClip antes;
		if (l.Count > 1 && ultima.TryGetValue(que, out antes) && antes == elegida)
		{
			elegida = l[(l.IndexOf(elegida) + 1) % l.Count];
		}
		ultima[que] = elegida;
		proxima[que] = Time.unscaledTime + descanso;
		importancia = peso;
		boca.Stop();
		boca.clip = elegida;
		boca.volume = volumen;
		boca.Play();
		return elegida.length;
	}

	public static void Callar()
	{
		if (boca != null)
		{
			boca.Stop();
		}
	}
}
