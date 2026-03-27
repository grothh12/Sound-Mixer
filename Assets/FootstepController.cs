using UnityEngine;
using UnityEngine.Audio;

public class FootstepController : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip passoGrama;
    public AudioClip passoPedra;

    public AudioMixer mixer;

    bool inCave = false;

    void Start()
    {
        audioSource.loop = true;
        audioSource.volume = 1f;

        SetGrassSound();
    }

    void Update()
    {
        float move = Mathf.Abs(Input.GetAxis("Horizontal"));

        if (move > 0)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();

            // Variação de pitch
            if (inCave)
                audioSource.pitch = Random.Range(2.15f, 2.3f); // pedra
            else
                audioSource.pitch = Random.Range(1.4f, 1.6f); // grama
        }
        else
        {
            audioSource.Stop();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Caverna"))
        {
            inCave = true;
            SetCaveSound();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Caverna"))
        {
            inCave = false;
            SetGrassSound();
        }
    }

    // FLORESTA (GRAMA)
    void SetGrassSound()
    {
        audioSource.Stop();
        audioSource.clip = passoGrama;
        audioSource.pitch = 1.5f;

        if (mixer != null)
        {
            mixer.SetFloat("FootstepVolume", 0f);        // volume normal
            mixer.SetFloat("Highpass", 10f);             // mantém grave natural
            mixer.SetFloat("CaveLowpass", 22000f);       // som aberto
            mixer.SetFloat("ReverbAmount", -1500f);      // quase sem eco
        }
    }

    // CAVERNA (PEDRA)
    void SetCaveSound()
    {
        audioSource.Stop();
        audioSource.clip = passoPedra;
        audioSource.pitch = 2.2f;

        if (mixer != null)
        {
            mixer.SetFloat("FootstepVolume", -2f);       // levemente mais forte
            mixer.SetFloat("Highpass", 800f);            // remove excesso de grave
            mixer.SetFloat("CaveLowpass", 6000f);        // leve abafado
            mixer.SetFloat("ReverbAmount", -500f);       // eco perceptível
        }
    }
}