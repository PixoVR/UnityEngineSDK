namespace Scripts.UI.UIPositioningSystem
{
    public interface IMovableUIElement
    {
        void ProcessIntersection(IControlPointSignal controlPointSignal);
    }
}