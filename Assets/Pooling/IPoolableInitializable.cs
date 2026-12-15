using Game.Worlds;

namespace Game.Pooling
{
    public interface IPoolableInitializable
    {
        public void OnPoolObjectInitialized(World world);
        public void OnPoolObjectStashed();
    }
}
