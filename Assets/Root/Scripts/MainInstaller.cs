namespace MiddleUnityDeveloperTest
{
    using Gameplay;
    using UI;
    using UnityEngine;
    using Zenject;

    public class MainInstaller : MonoInstaller
    {
        [SerializeField] 
        private PopupService popupService;
        
        public override void InstallBindings()
        {
            Bind();
        }
        
        private void Bind()
        {
            Container.Bind<PopupService>().FromInstance(popupService).AsSingle();
            Container.Bind<GameplayEntityRegistry>().AsSingle().NonLazy();
        }
    }
}