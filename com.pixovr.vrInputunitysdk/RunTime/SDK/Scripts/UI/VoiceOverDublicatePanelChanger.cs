using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

public class VoiceOverDublicatePanelChanger : MonoBehaviour
{
    [SerializeField] private VoiceOverDublicatePanelTrigger[] voiceOverDublicatePanelTriggers;

    private bool _playerInCabine;

    private void OnEnable()
    {
        var scenarioState = StatesService.GetState<ScenarioState>();
        if (scenarioState.CurrentScenario == Scenario.EVALUATIONMODE) return;
        
        foreach (var voiceOverDublicatePanelTrigger in voiceOverDublicatePanelTriggers)
        {
            voiceOverDublicatePanelTrigger.PanelTriggered += OnDublicatePanelTriggered;
        }

        EventBetter.Listen(this, (PlayerInsideCabinEvent playerInsideCabin) =>
        {
            _playerInCabine = true;
        });

        EventBetter.Listen(this, (PlayerOutsideCabinEvent playerOutsideCabin) =>
        {
            _playerInCabine = false;
        });
    }

    private void OnDisable()
    {
        EventBetter.Unlisten<PlayerOutsideCabinEvent>(this);
        EventBetter.Unlisten<PlayerInsideCabinEvent>(this);

        foreach (var voiceOverDublicatePanelTrigger in voiceOverDublicatePanelTriggers)
        {
            voiceOverDublicatePanelTrigger.PanelTriggered -= OnDublicatePanelTriggered;
        }
    }

    private void OnDublicatePanelTriggered(object sender, bool isPanelAvailable)
    {
        var guidedModeState = StatesService.GetState<GuideModeState>();
        if (_playerInCabine || !guidedModeState.IsModeActive) return;

        EventBetter.Raise(new VoiceOverDublicatePanelTriggeredEvent());
    }

    public VoiceOverDublicatePanel GetAvailableDublicatePanel()
    {
        foreach (var voiceOverDublicatePanelTrigger in voiceOverDublicatePanelTriggers)
        {
            if (voiceOverDublicatePanelTrigger.IsAvailable)
            {
                return voiceOverDublicatePanelTrigger.GetComponent<VoiceOverDublicatePanel>();
            }
        }

        return null;
    }
}

public class VoiceOverDublicatePanelTriggeredEvent
{
}