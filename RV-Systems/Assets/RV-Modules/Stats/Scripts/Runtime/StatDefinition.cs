using UnityEngine;

namespace RV_Modules.Stats.Runtime
{
    [CreateAssetMenu(fileName = "StatDefinition", menuName = "RVPackages/StatsSystem/StatDefinition", order = 0)]
    public class StatDefinition : ScriptableObject
    {
        [field: SerializeField] public int BaseValue { get; set; }
        [field: SerializeField] public int Cap { get; set; }
    }
}