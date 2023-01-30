using UnityEngine;

namespace PixoVR.Vrinput.VrInput_Unity_Sdk.RunTime.SDK.Scripts.Interactable
{
    public class TruckCabRespawn : Respawn
    {
        [SerializeField] private BoxCollider _bottomCabCollider;

        private const float SEATING_TO_STANDING_RATIO = 0.67f;

        protected override void Teleport()
        {
            var playerY = transform.position.y - teleportService.PlayerHeight * (1 - SEATING_TO_STANDING_RATIO);
            
            var colliderHeight = playerY - _bottomCabCollider.gameObject.transform.position.y - float.Epsilon;
            
            _bottomCabCollider.size = _bottomCabCollider.size.SetCoordinates(y: colliderHeight);
            _bottomCabCollider.center = _bottomCabCollider.center.SetCoordinates(y: colliderHeight / 2);
            
            teleportService.Teleport(transform.position.SetCoordinates(y: playerY), transform.rotation);
        }
    }
}