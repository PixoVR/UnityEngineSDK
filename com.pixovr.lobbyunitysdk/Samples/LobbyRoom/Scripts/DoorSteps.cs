using Autohand;
using PixoVR.Event;
using PixoVR.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace PixoVR.Lobby
{
    public class DoorSteps : MonoBehaviour
    {
        [SerializeField] private Grabbable[] grabbable;
        [SerializeField] private HingeJoint joint;
        [SerializeField] private float minAngle;
        [SerializeField] private float maxAngle;

        private bool locktime;
        [SerializeField] private Rigidbody rig;

        [SerializeField]
        private Scene _loadedScene;

        private SceneLoader _sceneLoader;

        private void Start()
        {
            _sceneLoader = ServiceLocator.Resolve<SceneLoader>();
        }

        protected void FixedUpdate()
        {
            if (locktime)
            {
                return;
            }

            if ((Mathf.Abs(joint.angle) >= minAngle) && (Mathf.Abs(joint.angle) <= maxAngle))
            {
                _sceneLoader.LoadScene(_loadedScene);
            }
        }
    }
}