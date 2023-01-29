using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Lobby_Unity_Sdk.Samples.LobbyRoom.Scripts
{
    public class LobbyController : MonoBehaviour
    {
        [SerializeField] private Button play;
        [SerializeField] private Button rewind;
        [SerializeField] private VideoPlayer videoPlayer;
        
        void Start()
        {
            play.onClick.AddListener(() =>
            {
                if (videoPlayer.isPlaying)
                    videoPlayer.Pause();
                else
                    videoPlayer.Play();
            });
            rewind.onClick.AddListener(() =>
            {
                videoPlayer.frame = 0;
                videoPlayer.Play();
            });
        }

        public void PauseIntroVideo()
        {
            videoPlayer.Pause();
        }
    }
}