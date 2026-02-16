namespace MiddleUnityDeveloperTest.Saves
{
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;
    using NaughtyAttributes;

    public class SettingsSaveTester : MonoBehaviour
    {
        [Inject]
        private SettingsSave SettingsSave { get; set; }

        [Button]
        private void ChangeSettings()
        {
            SettingsSave.IsMusicEnabled = !SettingsSave.IsMusicEnabled;
            SettingsSave.IsSoundEffectsEnabled = !SettingsSave.IsSoundEffectsEnabled;
            SettingsSave.MusicVolume = Random.Range(0f, 1f);
        }
        
        [Button]
        private void ShowProgress()
        {
            Debug.Log($"IsMusicEnabled = {SettingsSave.IsMusicEnabled}; IsSoundEffectsEnabled = {SettingsSave.IsSoundEffectsEnabled}; MusicVolume = {SettingsSave.MusicVolume}");
        }
        
    }
}