using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources Audio")]
    public AudioSource sourceMusique;
    public AudioSource sourceSFX;

    [Header("Clips - Musique")]
    public AudioClip musiqueFond;

    [Header("Effet Ralenti (Musique)")]
    public float pitchRalenti = 0.65f;     // Vitesse/gravité de la musique en ralenti
    public float vitesseTransition = 6f;   // Fluidité du changement
    private float pitchCible = 1f;
    private bool ralentiActif = false;

    [Header("Clips - Joueur & Objets")]
    public AudioClip sonDash;
    public AudioClip sonTeleportation;
    public AudioClip sonChangementTaille;
    public AudioClip sonMort;
    public AudioClip sonCheckpoint;
    public AudioClip sonRecupererPouvoir;

    [Header("Clips - Pièges & Ennemis")]
    public AudioClip sonLaser;
    public AudioClip sonTirTourelle;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (musiqueFond != null && sourceMusique != null)
        {
            sourceMusique.clip = musiqueFond;
            sourceMusique.loop = true;
            sourceMusique.Play();
        }
    }

    void Update()
    {
        // Fait glisser doucement le pitch de la musique vers la valeur cible
        if (sourceMusique != null)
        {
            sourceMusique.pitch = Mathf.Lerp(sourceMusique.pitch, pitchCible, Time.unscaledDeltaTime * vitesseTransition);
        }
    }

    public void DefinirRalentiAudio(bool actif)
    {
        ralentiActif = actif; // <-- Nouveau
        pitchCible = actif ? pitchRalenti : 1f;
    }

    public void JouerSFX(AudioClip clip, float volume = 1f, bool varierPitch = true)
    {
        if (clip == null || sourceSFX == null) return;

        float pitchBase = varierPitch ? Random.Range(0.92f, 1.08f) : 1f;
        
        // Applique le ralenti au bruitage si le pouvoir est actif
        sourceSFX.pitch = ralentiActif ? pitchBase * pitchRalenti : pitchBase;
        sourceSFX.PlayOneShot(clip, volume);
    }
}