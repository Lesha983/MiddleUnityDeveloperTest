namespace MiddleUnityDeveloperTest.Gameplay
{
    using UnityEngine;
    using Zenject;

    public class GameplayEntity : MonoBehaviour, IGameplayEntity
    {
        [Inject]
        private GameplayEntityRegistry Registry { get; set; }
        
        public bool IsActive => isActiveAndEnabled;
        
        private void OnEnable() => Registry.Register(this);
        private void OnDisable() => Registry.Unregister(this);
        private void OnDestroy() => Registry.Unregister(this);
    }
}