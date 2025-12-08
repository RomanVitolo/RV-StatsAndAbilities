using System;
using System.Collections.Generic;
using UnityEngine;

namespace RV_Modules.Stats.Runtime
{
    public class StatController : MonoBehaviour
    {
        public event Action Initialized;
        public event Action WillUninitialize;
        
        [SerializeField] private StatDatabase statDatabase;
        
        protected Dictionary<string, Stat> stats = new Dictionary<string, Stat>(StringComparer.OrdinalIgnoreCase);

        private bool _isInitialized;
            
        public Dictionary<string, Stat> Stats => stats;

        protected virtual void Awake()
        {
            if (_isInitialized) return;
            
            Initialize();
            _isInitialized = true;
            Initialized?.Invoke();
        }

        private void OnDestroy() => WillUninitialize?.Invoke();

        private void Initialize()
        {
            foreach (StatDefinition definition in statDatabase.Stats)
                stats.Add(definition.name, new Stat(definition));

            foreach (StatDefinition definition in statDatabase.Attributes)
                stats.Add(definition.name, new Attribute(definition));

            foreach (StatDefinition definition in statDatabase.PrimaryStats)
                stats.Add(definition.name, new PrimaryStat(definition));
        }
    }
}