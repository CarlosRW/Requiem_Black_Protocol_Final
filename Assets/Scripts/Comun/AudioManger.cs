using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia;

    [Header("Fuentes de Audio")]
    public AudioSource fuenteMusica;
    public AudioSource fuenteSFX;

    [Header("Musica de Fondo")]
    public AudioClip musicaGeneral;
    public AudioClip musicaVictoria;
    public AudioClip musicaGameOver;

    [Header("Efectos Especiales (Victory / Game Over)")]
    public AudioClip sfxVictoria;
    public AudioClip sfxGameOver;

    [Header("Efectos Generales (Opcionales)")]
    public AudioClip sfxDisparo;
    public AudioClip sfxDanoJugador;
    public AudioClip sfxMuerteEnemigo;
    public AudioClip sfxPowerUp;

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        ConfigurarFuentes();
    }

    void ConfigurarFuentes()
    {
        if (fuenteMusica == null)
        {
            fuenteMusica = gameObject.AddComponent<AudioSource>();
        }
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;
        fuenteMusica.ignoreListenerPause = true;

        if (fuenteSFX == null)
        {
            fuenteSFX = gameObject.AddComponent<AudioSource>();
        }
        fuenteSFX.loop = false;
        fuenteSFX.playOnAwake = false;
        fuenteSFX.ignoreListenerPause = true;
    }

    void Start()
    {
        ReproducirMusicaGeneral();
    }

    public void ReproducirMusicaGeneral()
    {
        if (fuenteMusica == null || musicaGeneral == null) return;

        if (fuenteMusica.clip != musicaGeneral || !fuenteMusica.isPlaying)
        {
            fuenteMusica.clip = musicaGeneral;
            fuenteMusica.loop = true;
            fuenteMusica.Play();
        }
    }

    public void ReproducirVictoria()
    {
        if (fuenteSFX != null && sfxVictoria != null)
        {
            fuenteSFX.PlayOneShot(sfxVictoria);
        }

        if (fuenteMusica != null && musicaVictoria != null)
        {
            fuenteMusica.clip = musicaVictoria;
            fuenteMusica.loop = false;
            fuenteMusica.Play();
        }
    }

    public void ReproducirGameOver()
    {
        if (fuenteSFX != null && sfxGameOver != null)
        {
            fuenteSFX.PlayOneShot(sfxGameOver);
        }

        if (fuenteMusica != null && musicaGameOver != null)
        {
            fuenteMusica.clip = musicaGameOver;
            fuenteMusica.loop = false;
            fuenteMusica.Play();
        }
    }

    public void ReproducirSFX(AudioClip clip)
    {
        if (clip != null && fuenteSFX != null)
        {
            fuenteSFX.PlayOneShot(clip);
        }
    }

    public void ReproducirDisparo() => ReproducirSFX(sfxDisparo);
    public void ReproducirDanoJugador() => ReproducirSFX(sfxDanoJugador);
    public void ReproducirMuerteEnemigo() => ReproducirSFX(sfxMuerteEnemigo);
    public void ReproducirPowerUp() => ReproducirSFX(sfxPowerUp);
}

