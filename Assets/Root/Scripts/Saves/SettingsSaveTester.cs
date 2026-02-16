namespace MiddleUnityDeveloperTest.Saves
{
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class SettingsSaveTester : MonoBehaviour
    {
        [Inject]
        private SettingsSave SettingsSave { get; set; }
        
        [SerializeField]
        private Button changeButton;
        [SerializeField]
        private Button showButton;
        
        private void OnEnable()
        {
            changeButton.onClick.AddListener(ChangeSettings);
            showButton.onClick.AddListener(ShowProgress);
        }
        
        private void OnDisable()
        {
            changeButton.onClick.RemoveListener(ChangeSettings);
            showButton.onClick.RemoveListener(ShowProgress);
        }

        private void ChangeSettings()
        {
            SettingsSave.IsMusicEnabled = !SettingsSave.IsMusicEnabled;
            SettingsSave.IsSoundEffectsEnabled = !SettingsSave.IsSoundEffectsEnabled;
            SettingsSave.MusicVolume = Random.Range(0f, 1f);
        }
        
        private void ShowProgress()
        {
            Debug.Log($"IsMusicEnabled = {SettingsSave.IsMusicEnabled}; IsSoundEffectsEnabled = {SettingsSave.IsSoundEffectsEnabled}; MusicVolume = {SettingsSave.MusicVolume}");
        }
        
    }
}