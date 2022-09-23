using UnityEngine;

namespace PixoVR.Event
{
    public class NearWaypoint : MonoBehaviour
    {
        [SerializeField] private GameObject[] waypoints;

        // Start is called before the first frame update
        private Transform cam;
        private int debugIndex;

        private void Awake()
        {
            cam = Camera.main.transform;
        }

        private void OnEnable()
        {
            CheckNearestPoint();
        }

        public void CheckNearestPoint()
        {
            float min = 9999;
            int index = 0;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (Vector3.Distance(cam.position, waypoints[i].transform.position) < min)
                {
                    index = i;
                    min = Vector3.Distance(cam.position, waypoints[i].transform.position);
                }
            }
            RespawntoWaypoint(index);
        }

        [ContextMenu("Show next Waypoint")]
        private void ShowNextWaypoint()
        {
            RespawntoWaypoint(debugIndex);
            debugIndex++;
            if (debugIndex >= waypoints.Length)
            {
                debugIndex = 0;
            }
        }

        private void RespawntoWaypoint(int index)
        {
            Debug.Log(index);
            this.transform.SetPositionAndRotation(waypoints[index].transform.position,
                waypoints[index].transform.rotation);
        }
    }
}