namespace MiddleUnityDeveloperTest.Saves
{
    using UnityEngine;
    using Zenject;

    public class SaveBootstrapper : MonoBehaviour
    {
        [Inject]
        private IStorageService StorageService { get; set; }

        private void Start()
        {
            StorageService.Setup();
        }
    }
}