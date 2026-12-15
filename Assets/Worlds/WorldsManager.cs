using System.Collections.Generic;
using UnityEngine;

namespace Game.Worlds
{
    [DefaultExecutionOrder(ExecutionOrders.WORLD_MANAGER_INITALIZATION_ORDER)]
    public class WorldsManager : MonoBehaviour
    {
        public static WorldsManager Instance;

        [SerializeField] private World _worldPrefab;

        public World MainWorld { get; private set; }
        public List<World> Worlds { get; private set; } = new();

        private void Awake()
        {
            if (Instance != null) throw new UnityException("WorldManager instance already exists");
            Instance = this;
        }

        public World InitWorld()
        {
            World newWorld = Instantiate(_worldPrefab.gameObject, transform).GetComponent<World>();
            Worlds.Add(newWorld);
            return newWorld;
        }

        public void SetMainWorld(World world)
        {
            if (world == null) return;
            MainWorld = world;
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
