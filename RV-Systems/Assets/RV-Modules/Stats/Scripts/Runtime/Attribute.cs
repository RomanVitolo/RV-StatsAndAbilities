using System;
using UnityEngine;

namespace RV_Modules.Stats.Runtime
{
    public class Attribute : Stat
    {
        public event Action CurrentValueChanged;
        public event Action<StatModifier> AppliedModifier;
        
        protected int _currentValue;
        public int CurrentValue => _currentValue;
        
        public Attribute(StatDefinition definition) : base(definition)
        {
            _currentValue = Value;
        }

        public virtual void ApplyModifier(StatModifier modifier)
        {
            var newValue = _currentValue;
            switch (modifier.ModifierOperationType)
            {
                case ModifierOperationType.Override:
                    newValue = modifier.Magnitude;
                    break;
                case ModifierOperationType.Additive:
                    newValue += modifier.Magnitude;
                    break;
                case ModifierOperationType.Multiplicative:
                    newValue *= modifier.Magnitude;
                    break;
            }
            newValue = Mathf.Clamp(newValue, 0, _currentValue);

            if (_currentValue != newValue)
            {
                _currentValue = newValue;
                CurrentValueChanged?.Invoke();
                AppliedModifier?.Invoke(modifier);
            }
            
            
        }
    }
}