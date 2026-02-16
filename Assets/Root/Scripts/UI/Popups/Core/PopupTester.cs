namespace MiddleUnityDeveloperTest.UI
{
    using System.Collections.Generic;
    using NaughtyAttributes;
    using UnityEngine;
    using Zenject;

    public class PopupTester : MonoBehaviour
    {
        [Inject]
        private PopupService PopupService { get; set; }

        [Button]
        public void SwitchToSettingsPopup()
        {
            PopupService.SwitchPopupTo<UISettingsPopup>();
        }

        [Button]
        public void SwitchToConfirmationPopup()
        {
            PopupService.SwitchPopupTo<UIConfirmationPopup>();
        }

        [Button]
        public void SwitchToSimplePopup()
        {
            var popupButtonData = new List<PopupButtonData>()
            {
                new PopupButtonData("First button", FirstCall),
                new PopupButtonData("Second button", SecondCall),
                new PopupButtonData("Third button", ThirdCall)
            };
            var popupData = new PopupData()
            {
                Title = "Test title",
                Body = "Test body",
                Buttons = popupButtonData
            };
            var simplePopup = PopupService.SwitchPopupTo<UISimplePopup>();
            simplePopup.Setup(popupData);
        }

        private void FirstCall()
        {
            Debug.Log("First call");
        }
        
        private void SecondCall()
        {
            Debug.Log("Second call");
        }

        private void ThirdCall()
        {
            Debug.Log("Third call");
        }
    }
}