using System;
using System.Collections.Generic;
using System.Linq;
using RV_Modules.Stats.Runtime;
using UnityEngine;

public class Stat
{        
    public event Action ValueChanged;    
    public int Value { get; set; }

    protected StatDefinition statDefinition;
    protected List<StatModifier> Modifiers = new();

    public virtual int BaseValue => statDefinition.BaseValue;

    public Stat(StatDefinition definition)
    {
        statDefinition = definition;
    }

    public void AddModifier(StatModifier modifier)
    {
        Modifiers.Add(modifier);
    }

    public void RemoveModifierFromSource(UnityEngine.Object source)
    {
        Modifiers = Modifiers.Where(x => x.Source.GetInstanceID() != source.GetInstanceID()).ToList();
    }

    protected void CalculateValue()
    {
        var newValue = BaseValue;
        
        Modifiers.Sort((x, y)
            => x.ModifierOperationType.CompareTo(y.ModifierOperationType));

        for (int i = 0; i < Modifiers.Count; i++)
        {
            StatModifier modifier = Modifiers[i];

            if(modifier.ModifierOperationType == ModifierOperationType.Additive)            
                newValue += modifier.Magnitude;            

            else if (modifier.ModifierOperationType == ModifierOperationType.Multiplicative)            
                newValue *= modifier.Magnitude;                  
        }

        if (statDefinition.Cap >= 0)        
            newValue = Mathf.Min(newValue, statDefinition.Cap);
        

        if (Value != newValue)
        {
            Value = newValue;
            ValueChanged?.Invoke();
        }
    }
}
