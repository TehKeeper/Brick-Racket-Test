namespace GameplayLogic
{
    /// <summary>Interface for objects that might be paused </summary>
    public interface IPausable
    {
        /// <summary>Pause object </summary>
        /// <param name="b">True if paused, false if not</param>
        public void Pause(bool b);
    }
}