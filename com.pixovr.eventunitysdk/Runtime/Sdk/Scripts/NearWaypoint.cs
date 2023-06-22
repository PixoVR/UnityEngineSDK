using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class WaypointRespawnEvent
    {
        public Transform RespawnTransform { get; set; }
    }

    public class NearWaypoint : MonoBehaviour
    {
        [SerializeField] private GameObject[] waypoints;
        private Transform _cameraTransform;

        private void Awake()
        {
            _cameraTransform = Camera.main.transform;
        }

        private void OnEnable()
        {
            // CheckNearestPoint();
        }

        public void CheckNearestPoint()
        {
            float min = 9999;
            int index = 0;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (Vector3.Distance(_cameraTransform.position, waypoints[i].transform.position) < min
                    && waypoints[i].activeSelf)
                {
                    index = i;
                    min = Vector3.Distance(_cameraTransform.position, waypoints[i].transform.position);
                }
            }
            RespawntoWaypoint(index);
        }

        private void RespawntoWaypoint(int index)
        {
            transform.SetPositionAndRotation(waypoints[index].transform.position,
                waypoints[index].transform.rotation);
            
            EventBetter.Raise(new WaypointRespawnEvent()
            {
                RespawnTransform = transform
            });
        }
    }
}