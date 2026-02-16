namespace MiddleUnityDeveloperTest.Saves
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;
    using NaughtyAttributes;

    public class ProgressSaveTester : MonoBehaviour
    {
        [Inject]
        private ProgressSave ProgressSave { get; set; }

        [Button]
        private void IncreaseProgress()
        {
            ProgressSave.MaxLevel++;
        }
        
        [Button]
        private void ShowProgress()
        {
            Debug.Log(ProgressSave.MaxLevel);
        }
    }
}