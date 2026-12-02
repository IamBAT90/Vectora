using System.Collections;
using UnityEngine;

public class GestionMortJoueur : MonoBehaviour
{
    [Header("Paramètres de mort")]
    public float tempsAvantReapparition = 1f;
    public GameObject prefabParticulesMort; // Optionnel : un effet visuel d'explosion

    private Vector2 pointDeReapparition;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private MouvementJoueur mouvementScript;
    
    private TrailRenderer trail;

    private bool estMort = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        mouvementScript = GetComponent<MouvementJoueur>();
        trail = GetComponent<TrailRenderer>();
        
        // Le premier checkpoint est simplement l'endroit où le joueur commence le niveau
        pointDeReapparition = transform.position;
    }

    public void DefinirCheckpoint(Vector2 nouveauPoint)
    {
        pointDeReapparition = nouveauPoint;
    }

    public void Mourir()
    {
        if (estMort) return; // Sécurité pour éviter de mourir 50 fois par seconde dans un laser
        StartCoroutine(SequenceMort());
    }

    IEnumerator SequenceMort()
    {
        estMort = true;

        AudioManager.Instance?.JouerSFX(AudioManager.Instance.sonMort);
        
        // 1. Gros tremblement d'écran pour l'impact visuel !
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Secouer(0.2f, 0.6f);
        }

        // 2. Effet visuel (si tu crées un petit Prefab d'explosion plus tard)
        if (prefabParticulesMort != null)
        {
            Instantiate(prefabParticulesMort, transform.position, Quaternion.identity);
        }

        // 3. L'illusion : on désactive le joueur
        spriteRenderer.enabled = false;
        rb.simulated = false;
        mouvementScript.enabled = false;
        if (trail != null) trail.emitting = false; // Coupe la traînée à la mort

        // 4. Attente en temps réel (insensible au ralenti)
        yield return new WaitForSecondsRealtime(tempsAvantReapparition);

        // 5. Téléportation au dernier Checkpoint
        transform.position = pointDeReapparition;
        rb.position = pointDeReapparition;
        if (trail != null) trail.Clear(); // Efface l'ancienne traînée

        // 6. On réactive tout
        spriteRenderer.enabled = true;
        rb.simulated = true;
        mouvementScript.enabled = true;
        if (trail != null) trail.emitting = true;
        
        estMort = false;
    }
}