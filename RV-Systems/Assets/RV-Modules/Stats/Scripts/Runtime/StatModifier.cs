namespace RV_Modules.Stats.Runtime
{
    public enum ModifierOperationType
    {
        Additive,
        Multiplicative,
        Override
    }
    
    public class StatModifier
    {
        public UnityEngine.Object Source { get; set; }
        public int Magnitude { get; set; }
        public ModifierOperationType ModifierOperationType { get; set; }
    }
}