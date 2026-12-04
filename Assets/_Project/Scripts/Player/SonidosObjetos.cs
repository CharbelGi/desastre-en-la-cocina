
using UnityEngine;

public class SonidosObjetos : MonoBehaviour
{
    [Header("Sonidos de los objetos")]
    public AudioClip sonidoFruta;
    public AudioClip sonidoMoneda;
    public AudioClip sonidoMonedaEspecial;
    public AudioClip sonidoHerramienta;
    public AudioClip sonidoBomba;

    public void ReproducirSonido(FallingObject.TipoObjeto tipo)
    {
        AudioClip sonido = null;

        switch (tipo)
        {
            case FallingObject.TipoObjeto.Fruta:
                sonido = sonidoFruta;
                break;

            case FallingObject.TipoObjeto.MonedaDorada:
                sonido = sonidoMoneda;
                break;

            case FallingObject.TipoObjeto.MonedaEspecial:
                sonido = sonidoMonedaEspecial;
                break;

            case FallingObject.TipoObjeto.Herramienta:
                sonido = sonidoHerramienta;
                break;

            case FallingObject.TipoObjeto.Bomba:
                sonido = sonidoBomba;
                break;
        }

        if (sonido != null)
        {
            GameObject reproductor = new GameObject("AudioObjeto");
            reproductor.transform.position = transform.position;

            AudioSource fuente = reproductor.AddComponent<AudioSource>();

            fuente.clip = sonido;
            fuente.volume = 1f;
            fuente.spatialBlend = 0f;
            fuente.playOnAwake = false;
            fuente.loop = false;

            fuente.Play();

            Destroy(reproductor, sonido.length + 0.1f);
        }
    }
}
