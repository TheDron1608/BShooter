using UnityEngine;

namespace Global
{
    public static class TransformUtility
    {
        public static void SetTagForAllChildren(this Transform t, int layer)
        {
            t.gameObject.layer = layer;
            foreach (Transform child in t)
            {
                SetTagForAllChildren(child, layer);
            }
        }
    }
}
