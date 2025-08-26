using UnityEngine.Video;
using UnityEngine;
using UnityEngine.Playables;

public class StartButtonHandler : MonoBehaviour
{
    // public VideoPlayer videoPlayer;
    public GameObject TimeWriterUI;
    public GameObject homeUI;
    // public GameObject renderImage;
    [SerializeField] PlayableDirector TimeLineTest;
//     void Start(){
//     videoPlayer.loopPointReached += OnVideoFinished;
// }
// void OnVideoFinished(VideoPlayer vp){
//     renderImage.SetActive(false);
//     TimeLineTest.Play();

// }
    public void OnstartButtonClicked(){
        homeUI.SetActive(false);
        TimeWriterUI.SetActive(true);
        // renderImage.SetActive(true);
        // videoPlayer.Play();
        
    }
}
