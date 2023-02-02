using JJKeller;
using UnityEngine;

public class WheelChockArea : MonoBehaviour
{
    private Outline _outline;

    public bool IsCorrect => _isCorrect;
    public bool IsNearWheel => _nearWheel;

    public bool IsAvailable { get; set; } = true;

    [SerializeField]
    private bool _isCorrect;
    [SerializeField]
    private bool _nearWheel;

    [SerializeField]
    private MeshRenderer _meshRenderer;

    private void Start()
    {
        _outline = GetComponent<Outline>();

        _outline.enabled = false;
    }

    public void SetWheelChock(WheelChock wheelChock)
    {
        wheelChock.SetChock(transform.position, transform.rotation);
    }

    public void ShowOutline()
    {
        _outline.enabled = true;
    }

    public void HideOutline()
    {
        _outline.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        var wheelChock = other.GetComponent<WheelChock>();

        if (wheelChock == null) return;

        wheelChock.SetIntersectWithArea(this);
    }

    private void OnTriggerExit(Collider other)
    {
        var wheelChock = other.GetComponent<WheelChock>();

        if (wheelChock == null) return;

        wheelChock.RemoveIntersectWithArea(this);
    }

    public void Show()
    {
        IsAvailable = true;

        _meshRenderer.enabled = true;
    }

    public void Hide()
    {
        _meshRenderer.enabled = false;

        IsAvailable = false;
    }
}
