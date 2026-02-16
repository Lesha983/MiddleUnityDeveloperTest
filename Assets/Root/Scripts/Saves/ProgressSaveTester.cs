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
        
        [SerializeField]
        private Button increaseProgressButton;
        [SerializeField]
        private Button showProgressButton;

        private void OnEnable()
        {
            increaseProgressButton.onClick.AddListener(IncreaseProgress);
            showProgressButton.onClick.AddListener(ShowProgress);
        }
        
        private void OnDisable()
        {
            increaseProgressButton.onClick.RemoveListener(IncreaseProgress);
            showProgressButton.onClick.RemoveListener(ShowProgress);
        }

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