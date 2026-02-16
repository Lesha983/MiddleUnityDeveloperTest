namespace MiddleUnityDeveloperTest.Saves
{
    using System.Collections.Generic;
    using UnityEngine;

    public interface ISaveableRegistry
    {
        IReadOnlyList<ISaveable> Saveables { get; }
        void Register(ISaveable saveable);
    }
    
    public class SaveableRegistry : ISaveableRegistry
    {
        public IReadOnlyList<ISaveable> Saveables => _saveables;
        
        private readonly List<ISaveable> _saveables = new();
        
        public void Register(ISaveable saveable)
        {
            _saveables.Add(saveable);
        }
    }
}