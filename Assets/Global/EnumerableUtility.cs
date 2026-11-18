using System.Collections.Generic;
using System.Linq;

namespace Global
{
    public static class EnumerableUtility
    {
        public static T PickRandomItem<T>(this IEnumerable<T> arr)
        {
            if (arr.Count() == 0) return default;
            return arr.ElementAt(UnityEngine.Random.Range(0, arr.Count()));
        }
    }
}
