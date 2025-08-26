using UnityEngine;

public class FootStepReceiver : MonoBehaviour
{
   [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] footstepSounds;
    
    public void Footsteps()
    {
        if (audioSource != null && footstepSounds.Length > 0)
        {
            AudioClip randomFootstep = footstepSounds[Random.Range(0, footstepSounds.Length)];
            audioSource.PlayOneShot(randomFootstep);
        }
    }
}
