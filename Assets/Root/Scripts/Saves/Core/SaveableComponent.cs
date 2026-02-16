namespace MiddleUnityDeveloperTest.Saves
{
    using System;
    using UnityEngine;
    using Zenject;

    public interface ISaveable
    {
        Type DataType { get; }
        void PrepareInitial();
        void DeserializeInternal(ISaveComponent data);
        ISaveComponent SerializeInternal();
    }
    
    public interface ISaveable<T> : ISaveable where T : ISaveComponent
    {
        T Serialize();
        void Deserialize(T data);
    }

    public abstract class SaveableComponent<T> : IInitializable, ISaveable<T> where T : ISaveComponent, new()
    {
        [Inject]
        private IStorageService StorageService { get; set; }
        [Inject]
        private ISaveableRegistry SaveableRegistry { get; set; }
        
        public Type DataType => typeof(T);

        public void Initialize()
        {
            SaveableRegistry.Register(this);
        }

        public void PrepareInitial()
        {
            Deserialize(PrepareInitialSave());
        }

        public abstract T Serialize();
        public abstract void Deserialize(T data);
        
        protected virtual T PrepareInitialSave()
        {
            return new T();
        }
        
        protected void Save()
        {
            StorageService.SaveAll();
        }
        
        ISaveComponent ISaveable.SerializeInternal()
            => Serialize();

        void ISaveable.DeserializeInternal(ISaveComponent data)
            => Deserialize((T)data);
    }
}