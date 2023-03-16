using TMPro;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TestHorizont : MonoBehaviour
    {
        [SerializeField] private TMP_Text playerPositionRotation;
        [SerializeField] private TMP_Text handPositionRotation;
        [SerializeField] private TMP_Text cameraPositionRotation;
        [SerializeField] private GameObject player;
        [SerializeField] private GameObject autohand;
        [SerializeField] private GameObject camera;
        

        private void UpdateInformation()
        {
            var playerPos = player.transform.position;
            var playerRot = player.transform.eulerAngles;  
            
            var autohandPos = autohand.transform.position;
            var autohandRot = autohand.transform.eulerAngles;   
            
            var cameraPos = camera.transform.position;
            var cameraRot = camera.transform.eulerAngles;
            
            playerPositionRotation.text = "Pos: X: " + playerPos.x + " Y: " + playerPos.y + " Z: " + playerPos.z;
            playerPositionRotation.text += "\nRot: X: " + playerRot.x + " Y: " + playerRot.y + " Z: " + playerRot.z;
            
            handPositionRotation.text = "Pos: X: " + autohandPos.x + " Y: " + autohandPos.y + " Z: " + autohandPos.z;
            handPositionRotation.text += "\nRot: X: " + autohandRot.x + " Y: " + autohandRot.y + " Z: " + autohandRot.z;
            
            cameraPositionRotation.text = "Pos: X: " + cameraPos.x + " Y: " + cameraPos.y + " Z: " + cameraPos.z;
            cameraPositionRotation.text += "\nRot: X: " + cameraRot.x + " Y: " + cameraRot.y + " Z: " + cameraRot.z;
        }
    }
}
