using UnityEngine;
using UnityEngine.Video;

public class PlayVideoOnTriggere : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject videoUI;
    public GameObject homeUI;
    private bool hasPlayed = false;

void Start(){
    videoPlayer.loopPointReached += OnVideoFinished;
}
void OnVideoFinished(VideoPlayer vp){
    homeUI.SetActive(true);
}
    private void OnTriggerEnter(Collider other) {
        if(other.CompareTag("Player") && !hasPlayed){
            hasPlayed = true;
            videoUI.SetActive(true); 
            videoPlayer.Play();      // 再生開始
        }
    }    
}
