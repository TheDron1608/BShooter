namespace Game.Pooling
{
    public interface IPoolableInitializable
    {
        public void OnPoolObjectInitialized();
        public void OnPoolObjectStashed();
    }
}
