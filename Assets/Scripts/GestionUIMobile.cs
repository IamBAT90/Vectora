using UnityEngine;

public class GestionUIMobile : MonoBehaviour
{
    [Tooltip("Coche cette case pour tester les contrôles tactiles sur PC")]
    public bool forcerAffichageTest = true;

    void Start()
    {
        // Affiche l'interface uniquement sur mobile, sauf si le mode test est coché
        bool afficher = Application.isMobilePlatform || forcerAffichageTest;
        gameObject.SetActive(afficher);
    }
}