namespace MiddleUnityDeveloperTest.UI
{
    using System;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class UISimplePopup : AUIPopup
    {
        [SerializeField] 
        private TMP_Text titleText;
        [SerializeField]
        private TMP_Text bodyText;
        [SerializeField] 
        private Transform buttonsRoot;
        [SerializeField] 
        private Button buttonPrefab;

        public void Setup(PopupData data)
        {
            titleText.text = data.Title;
            bodyText.text = data.Body;

            foreach (Transform child in buttonsRoot)
                Destroy(child.gameObject);

            foreach (var buttonData in data.Buttons)
            {
                var button = Instantiate(buttonPrefab, buttonsRoot);
                button.GetComponentInChildren<TMP_Text>().text = buttonData.Label;

                button.onClick.AddListener(() => buttonData.Callback?.Invoke());
            }
        }
    }
}