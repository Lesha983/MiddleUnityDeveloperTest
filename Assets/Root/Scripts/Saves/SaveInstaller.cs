namespace MiddleUnityDeveloperTest.Saves
{
    using Zenject;

    public class SaveInstaller : MonoInstaller
    {
        [Inject]
        private IInstantiator Instantiator { get; set; }

        public override void InstallBindings()
        {
            BindSaveableComponents();
            BindServices();
        }

        private void BindServices()
        {
            Container.Bind<ISaveableRegistry>().To<SaveableRegistry>().AsSingle();
            
            var storageService = Instantiator.Instantiate<JsonToFileStorageService>();
            storageService.Initialize();
            Container.Bind<IStorageService>().FromInstance(storageService).AsSingle();
        }

        private void BindSaveableComponents()
        {
            Container.BindInterfacesAndSelfTo<ProgressSave>().AsSingle();
            Container.BindInterfacesAndSelfTo<SettingsSave>().AsSingle();
        }
    }
}