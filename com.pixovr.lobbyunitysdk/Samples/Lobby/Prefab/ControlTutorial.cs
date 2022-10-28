using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ControlTutorial : MonoBehaviour
{
    [SerializeField] private Button _activateGuide;
    [SerializeField] private Button _teleport;
    [SerializeField] private Button _grabObject;
    [SerializeField] private Button _opendoor;
    [SerializeField] private Button _confirmButton;
    
    [SerializeField] private GameObject controllerTutorial;
    [SerializeField] private GameObject teleportTutorial;
    [SerializeField] private GameObject activateGuideTutorial;
    [SerializeField] private GameObject grabObjectTutorial;
    [SerializeField] private GameObject openDoorTutorial;

    private void Start()
    {
        SubscribeOnButtons();
        BackToControllerTutorial();
    }

    private void OnDisable()
    {
        _activateGuide.onClick.RemoveListener(OpenActivateGuide);
        _teleport.onClick.RemoveListener(OpenTeleportGuide);
        _grabObject.onClick.RemoveListener(OpenGrabGuide);
        _opendoor.onClick.RemoveListener(OpenDoorGuideOpen);
        _confirmButton.onClick.RemoveListener(BackToControllerTutorial);
    }

    private void BackToControllerTutorial()
    {
        controllerTutorial.SetActive(true);
        teleportTutorial.SetActive(false);
        activateGuideTutorial.SetActive(false);
        grabObjectTutorial.SetActive(false);
        openDoorTutorial.SetActive(false);
        
        _confirmButton.gameObject.SetActive(false);
    }

    private void OpenDoorGuideOpen()
    {
        controllerTutorial.SetActive(false);
        teleportTutorial.SetActive(false);
        activateGuideTutorial.SetActive(false);
        grabObjectTutorial.SetActive(false);
        openDoorTutorial.SetActive(true);
        
        _confirmButton.gameObject.SetActive(true);
    }

    private void OpenGrabGuide()
    {
        controllerTutorial.SetActive(false);
        teleportTutorial.SetActive(false);
        activateGuideTutorial.SetActive(false);
        grabObjectTutorial.SetActive(true);
        openDoorTutorial.SetActive(false);
        
        _confirmButton.gameObject.SetActive(true);
    }

    private void OpenTeleportGuide()
    {
        controllerTutorial.SetActive(false);
        teleportTutorial.SetActive(true);
        activateGuideTutorial.SetActive(false);
        grabObjectTutorial.SetActive(false);
        openDoorTutorial.SetActive(false);
        
        _confirmButton.gameObject.SetActive(true);
    }

    private void OpenActivateGuide()
    {
        controllerTutorial.SetActive(false);
        teleportTutorial.SetActive(false);
        activateGuideTutorial.SetActive(true);
        grabObjectTutorial.SetActive(false);
        openDoorTutorial.SetActive(false);
        
        _confirmButton.gameObject.SetActive(true);
    }

    private void SubscribeOnButtons()
    {
        _activateGuide.onClick.AddListener(OpenActivateGuide);
        _teleport.onClick.AddListener(OpenTeleportGuide);
        _grabObject.onClick.AddListener(OpenGrabGuide);
        _opendoor.onClick.AddListener(OpenDoorGuideOpen);
        _confirmButton.onClick.AddListener(BackToControllerTutorial);
    }
}
