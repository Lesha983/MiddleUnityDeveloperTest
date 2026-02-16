namespace MiddleUnityDeveloperTest
{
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
        }
    }
}