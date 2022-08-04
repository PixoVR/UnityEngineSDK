using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Video;

namespace PixoVR.Login
{
    [RequireComponent(typeof(VideoPlayer))]

    public class VideoLoader : MonoBehaviour
    {

        [SerializeField] private VideoPlayer videoPlayer;
        public UnityEvent OnFinish = new UnityEvent();
        Transform canvas;
        // Start is called before the first frame update
        IEnumerator Start()
        {
            yield return new WaitForSeconds(2f);
            canvas = transform.GetChild(0);

            Vector3 pos = Camera.main.transform.forward * 5 + Camera.main.transform.position + Camera.main.transform.up * 1.5f;
            pos.y = 1.5f;
            this.transform.position = pos;
            //this.transform.LookAt(Camera.main.transform);
            transform.LookAt(Camera.main.transform);// new Vector3(Camera.main.transform.position.x, this.transform.position.y+2, Camera.main.transform.position.z));
            Quaternion rot = this.transform.rotation;
            rot.eulerAngles = new Vector3(0, rot.eulerAngles.y, 0);
            this.transform.rotation = rot;

            canvas.gameObject.SetActive(true);
            if (!videoPlayer)
            {
                videoPlayer = GetComponent<VideoPlayer>();
            }
            StartCoroutine(VideoDelay(() => { OnFinish.Invoke(); }));
        }
        private IEnumerator VideoDelay(Action onPromoEnded)
        {
            videoPlayer.Prepare();
            while (!videoPlayer.isPrepared)
            {
                yield return null;
            }
            videoPlayer.Play();
            while (videoPlayer.isPlaying)
            {
                yield return null;
            }
            onPromoEnded?.Invoke();
            canvas.gameObject.SetActive(false);
            Destroy(this.gameObject, 2);
        }

    }
}