namespace CodeBase.Logic.Updates
{
    // Ticked by UpdateManager once per frame, in LateUpdate, after the camera has moved.
    public interface ILateTickable
    {
        void LateTick(float deltaTime);
    }
}
