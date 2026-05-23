using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Setup")]
    [SerializeField] private AudioClip interactionSound; // Glisse ton fichier audio ici

    [Header("Volume Control")]
    [Range(0f, 1f)][SerializeField] private float volumeMultiplier = 0.5f;

    private AudioSource globalSfxSource;

    private void Awake()
    {
        GameObject sfxObject = GameObject.Find("GlobalSFX");

        if (sfxObject != null)
        {
            globalSfxSource = sfxObject.GetComponent<AudioSource>();
        }
        else
        {
            globalSfxSource = Object.FindFirstObjectByType<AudioSource>();
        }
    }

    public void PlaySound()
    {
        if (globalSfxSource != null && interactionSound != null)
        {
            globalSfxSource.PlayOneShot(interactionSound, volumeMultiplier);
        }
        else if (interactionSound == null)
        {
            Debug.LogWarning($"Il manque le fichier audio (Clip) sur le bouton : {gameObject.name}");
        }
        else
        {
            Debug.LogError("Aucune AudioSource globale trouvée dans la scène !");
        }
    }
}
