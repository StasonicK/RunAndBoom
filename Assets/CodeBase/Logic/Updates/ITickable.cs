namespace CodeBase.Logic.Updates
{
    // Ticked by UpdateManager once per frame, in Update.
    public interface ITickable
    {
        void Tick(float deltaTime);
    }
}
