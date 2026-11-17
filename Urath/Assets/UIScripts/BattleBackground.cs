using UnityEngine;
using UnityEngine.Video;

public class BattleBackground : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    //public VideoClip[] videoClips; //will drag all videos here
    //private int currentClipIndex = 0; //shows which is currently playing
    //public int playVideo; //Will send this variable to call which clip the specific enemy wants to be played

    void Start()
    {
        if(videoPlayer == null){
            videoPlayer = GetComponent<VideoPlayer>();
        }
    }

    //call this method to play a certain video 
    public void PlayVideo(VideoClip newClip)
    {
        videoPlayer.clip = newClip;
        videoPlayer.Play();
    }

    public void StopPlayingVideo()
    {
        videoPlayer.Stop();
    }
}
