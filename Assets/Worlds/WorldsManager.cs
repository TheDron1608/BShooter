using Game.Render;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Worlds
{
    [DefaultExecutionOrder(ExecutionOrders.WORLD_MANAGER_INITALIZATION_ORDER)]
    public class WorldsManager : MonoBehaviour
    {
        const int MAX_WORLD_RENDER_LAYERS = 4;

        public static WorldsManager Instance;

        [SerializeField] private World _worldPrefab;

        public World MainWorld { get; private set; }
        public List<World> Worlds { get; private set; } = new();

        private int _lastCreatedWorldIndex = 0;

        private void Awake()
        {
            if (Instance != null) throw new UnityException("WorldManager instance already exists");
            Instance = this;
        }

        public World GetUnusedWorld()
        {
            foreach (World world in Worlds)
            {
                if (MainWorld != world)
                {
                    return world;
                }
            }

            return InitWorld();
        }

        public World InitWorld()
        {
            World newWorld = Instantiate(_worldPrefab.gameObject, transform).GetComponent<World>();
            Worlds.Add(newWorld);
            return newWorld;
        }

        public int PickUniqueWorldIndex()
        {
            _lastCreatedWorldIndex++;
            if (_lastCreatedWorldIndex > MAX_WORLD_RENDER_LAYERS) Debug.LogError($"too many worlds, max amount: ({MAX_WORLD_RENDER_LAYERS})");

            return _lastCreatedWorldIndex;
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
