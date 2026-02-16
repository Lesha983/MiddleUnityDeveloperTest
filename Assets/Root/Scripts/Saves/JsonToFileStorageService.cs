namespace MiddleUnityDeveloperTest.Saves
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using UnityEngine;
    using Zenject;

    [Serializable]
    public class SaveEntry
    {
        public string Key;
        public string Json;
    }
    
    [Serializable]
    public class SaveFile
    {
        public List<SaveEntry> Entries = new();
    }

    public class JsonToFileStorageService : IInitializable, IStorageService
    {
        [Inject]
        private ISaveableRegistry SaveableRegistry { get; set; }
        
        private SaveFile _saveFile;
        private Dictionary<Type, ISaveComponent> _loaded;
        private Dictionary<string, ISaveable> _saveablesById;
        
        private readonly string FileName = Path.Combine(Application.persistentDataPath, "save.json");
        
        public void Initialize()
        {
            // BuildSaveableMap();
            // Load();
            // Apply();
        }
        
        public void Setup()
        {
            BuildSaveableMap();
            Load();
            Apply();
        }

        public void SaveAll()
        {
            var file = new SaveFile();
            var saveables = SaveableRegistry.Saveables;
            foreach (var saveable in saveables)
            {
                file.Entries.Add(new SaveEntry
                {
                    Key = GetKey(saveable), // SaveId
                    Json = JsonUtility.ToJson(
                        saveable.SerializeInternal(), true)
                });
            }

            File.WriteAllText(
                FileName,
                JsonUtility.ToJson(file, true));
        }


        private void Apply()
        {
            var saveables = SaveableRegistry.Saveables;
            foreach (var saveable in saveables)
            {
                if (_loaded.TryGetValue(saveable.DataType, out var data))
                    saveable.DeserializeInternal(data);
                else
                    saveable.PrepareInitial();
            }
        }

        private void Load()
        {
            _loaded = new();

            if (!File.Exists(FileName))
                return;

            var file = JsonUtility.FromJson<SaveFile>(
                File.ReadAllText(FileName));

            foreach (var entry in file.Entries)
            {
                if (!_saveablesById.TryGetValue(entry.Key, out var saveable))
                    continue;

                var data = (ISaveComponent)
                    JsonUtility.FromJson(entry.Json, saveable.DataType);

                _loaded[saveable.DataType] = data;
            }
        }


        private void BuildSaveableMap()
        {
            _saveablesById = new Dictionary<string, ISaveable>();
            var saveables = SaveableRegistry.Saveables;
            foreach (var saveable in saveables)
            {
                var id = GetKey(saveable);

                if (_saveablesById.ContainsKey(id))
                    throw new Exception($"Duplicate SaveId: {id}");

                _saveablesById[id] = saveable;
            }
        }
        
        private string GetKey(ISaveable component)
        {
            var type = component.GetType();
            var attr = Attribute.GetCustomAttribute(type, typeof(SaveIdAttribute)) as SaveIdAttribute;

            if (attr == null)
                throw new Exception($"{type.Name} has no SaveId attribute");

            return attr.Id;
        }
    }
}