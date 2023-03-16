using Autohand.Demo;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

public class TeleportSwitcher : MonoBehaviour
{
    [SerializeField]
    private XRTeleporterLink _teleporterLink;

    private void OnEnable()
    {
        EventBetter.Listen(this, (PlayerInsideCabinEvent playerInsideCabin) =>
        {
            _teleporterLink.DisableTeleport();
        });

        EventBetter.Listen(this, (PlayerOutsideCabinEvent playerOutsideCabin) =>
        {
            _teleporterLink.EnableTeleport();
        });
        
        EventBetter.Listen(this, (FreezePlayerMovementEvent playerInsideCabin) =>
        {
            _teleporterLink.DisableTeleport();
        });
        
        EventBetter.Listen(this, (EnablePlayerMovementEvent playerInsideCabin) =>
        {
            _teleporterLink.EnableTeleport();
        });
    }

    private void OnDisable()
    {
        EventBetter.Unlisten<PlayerOutsideCabinEvent>(this);
        EventBetter.Unlisten<PlayerInsideCabinEvent>(this);
        EventBetter.Unlisten<EnablePlayerMovementEvent>(this);
        EventBetter.Unlisten<FreezePlayerMovementEvent>(this);
    }
}
