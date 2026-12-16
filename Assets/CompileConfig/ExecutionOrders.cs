namespace Game
{
    public static class ExecutionOrders
    {
        //awake on boot
        public const int WORLD_MANAGER_INITALIZATION_ORDER = 0;
        public const int GLOBAL_RENDER_MANAGER_INITIALIZATION_ORDER = 0;
        public const int MATERIAL_MANAGER_INITIALIZATION_ORDER = 0;
        public const int POOL_OBJECTS_INITIALIZATION_ORDER = 1;
        public const int UI_MANAGER_INITIALIZATION_ORDER = 1;
        public const int PLAYERS_MANAGER_INITIALIZATION_ORDER = 2;
        public const int GAMEPLAY_INITIALIZATION_ORDER = 10;


        //awake on create world
        public const int WORLD_INITIALIZATION_ORDER = 0;
        public const int WORLD_GENERATION_MANAGER_INITIALIZATION_ORDER = 1;
        public const int WORLD_RENDER_MANAGER_INITIALIZATION_ORDER = 1;
    }
}
