using Game.Pooling;
using Game.Worlds;
using System;
using UnityEngine;

namespace Game.PlayerCharacter
{
    [DefaultExecutionOrder(ExecutionOrders.PLAYERS_MANAGER_INITIALIZATION_ORDER)]
    public class PlayersManager : MonoBehaviour
    {
        public static PlayersManager Instance;

        public PoolObject MainPlayerCharacter { get; private set; }

        private void Awake()
        {
            if (Instance != null) throw new UnityException("PlayersManager instance already exists");
            Instance = this;
        }

        public void InitMainPlayer(World world)
        {
            if (MainPlayerCharacter != null) throw new InvalidOperationException("failed initialize main player");

            MainPlayerCharacter = world.WorldGen.InitPlayer();
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
