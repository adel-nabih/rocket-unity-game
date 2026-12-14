using UnityEngine;
using UnityEngine.SceneManagement;

// Based on the lecture's CollisionHandler.
// Launch pad (tag "Friendly")  -> safe
// Landing pad (tag "Finish")   -> success particles, then the next level (after the last one, back to the first)
// Anything else                -> explosion, then the level restarts
public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip successSFX;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;

    AudioSource audioSource;
    bool isControllable = true;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable) { return; }

        switch (other.gameObject.tag)
        {
            case "Friendly":
                break;
            case "Finish":
                StartSequence(successSFX, successParticles, nameof(LoadNextLevel));
                break;
            default:
                StartSequence(crashSFX, crashParticles, nameof(ReloadLevel));
                break;
        }
    }

    void StartSequence(AudioClip clip, ParticleSystem particles, string nextStep)
    {
        isControllable = false;
        GetComponent<Movement>().enabled = false;
        if (audioSource != null)
        {
            audioSource.Stop();
            if (clip != null) audioSource.PlayOneShot(clip);
        }
        if (particles != null) particles.Play();
        Invoke(nextStep, levelLoadDelay);
    }

    void LoadNextLevel()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0;
        }
        SceneManager.LoadScene(nextScene);
    }

    void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
