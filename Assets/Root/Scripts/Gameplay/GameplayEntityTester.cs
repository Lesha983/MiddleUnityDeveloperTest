namespace MiddleUnityDeveloperTest.Gameplay
{
    using NaughtyAttributes;
    using UnityEngine;
    using Zenject;

    public class GameplayEntityTester : MonoBehaviour
    {
        [Inject] 
        private IInstantiator Instantiator { get; set; }
        [Inject]
        private GameplayEntityRegistry Registry { get; set; }

        [SerializeField] 
        private GameplayEntity prefab;

        [Button]
        public void AddEntity()
        {
            Instantiator.InstantiatePrefabForComponent<GameplayEntity>(prefab);
        }
        
        [Button]
        public void ShowEntities()
        {
            Debug.Log($"entities = {Registry.Entities.Count}");
        }
    }
}