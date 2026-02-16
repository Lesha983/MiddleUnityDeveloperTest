namespace MiddleUnityDeveloperTest.Gameplay
{
    using System.Collections.Generic;
    using System.Linq;

    public class GameplayEntityRegistry
    {
        private List<IGameplayEntity> _entities = new();
        
        public List<IGameplayEntity> Entities => _entities.Where(e => e.IsActive).ToList();
        
        public void Register(IGameplayEntity entity)
        {
            if (entity != null)
                _entities.Add(entity);
        }

        public void Unregister(IGameplayEntity entity)
        {
            if (entity != null)
                _entities.Remove(entity);
        }
    }
}