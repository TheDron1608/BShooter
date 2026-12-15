using Game.Worlds;

namespace Game.Pooling
{
    public interface IWorldPoolObj
    {
        public void OnPoolObjectInitialized(World world);
        public void OnPoolObjectStashed();
    }
}
