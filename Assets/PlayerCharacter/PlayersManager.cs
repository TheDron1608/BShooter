using Game.Render;
using Game.Worlds;
using System;
using UnityEngine;

namespace Game.PlayerCharacter
{
    [DefaultExecutionOrder(ExecutionOrders.PLAYERS_MANAGER_INITIALIZATION_ORDER)]
    public class PlayersManager : MonoBehaviour
    {
        public static PlayersManager Instance;

        public PlayerCharacterController MainPlayerCharacter { get; private set; }

        private void Awake()
        {
            if (Instance != null) throw new UnityException("PlayersManager instance already exists");
            Instance = this;
        }

        public void InitMainPlayer(World world)
        {
            if (MainPlayerCharacter != null) throw new InvalidOperationException("main player character already exists");

            MainPlayerCharacter = world.WorldGen.InitPlayer() ?? throw new InvalidOperationException("failed initialize main player");

            GlobalRenderManager.Instance.MainCamera = MainPlayerCharacter.Camera;
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
