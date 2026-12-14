using Game;
using UnityEngine;

namespace Assets
{
    [DefaultExecutionOrder(ExecutionOrders.GAME_INITIALIZATION_ORDER)]
    public class GameplayInitializer : MonoBehaviour
    {
        private void Awake()
        {
            World.Instance.WorldGen.InitWorld();
            World.Instance.WorldGen.InitPlayer();
        }
    }
}
