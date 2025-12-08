using System.Collections.Generic;
using UnityEngine;

namespace RV_Modules.Stats.Runtime
{
    [CreateAssetMenu(fileName = "StatDatabase", menuName = "StatSystem/StatDatabase", order = 0)]
    public class StatDatabase : ScriptableObject
    {
        public List<StatDefinition> Stats;
        public List<StatDefinition> Attributes;
        public List<StatDefinition> PrimaryStats;
    }
}