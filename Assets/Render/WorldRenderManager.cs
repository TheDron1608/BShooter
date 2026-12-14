using Game.WorldGen;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    public class WorldRenderManager : MonoBehaviour
    {
        public enum MaterialTypes
        {
            Wall,
            Roof,
            Floor,
            Light
        }


        [field: SerializeField] internal MaterialSet CurrentMaterialSet { get; set; }
        [field: SerializeField] internal List<MaterialSet> MaterialSets { get; private set; }
    }
}
