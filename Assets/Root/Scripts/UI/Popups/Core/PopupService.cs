namespace MiddleUnityDeveloperTest.UI
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;
    using Zenject;

    public class PopupService : MonoBehaviour
    {
        [Inject]
        private IInstantiator Instantiator { get; set; }
        
        [SerializeField]
        private List<AUIPopup> popups;
        
        private AUIPopup _activePopup;
        
        public T SwitchPopupTo<T>() where T : AUIPopup
        {
            var popup = GetPopupByType<T>();
            // if(popup.IsShown)
            //     return popup;
        
            if (_activePopup != null)
                _activePopup.Close();
            
            return CreatePopup(popup);
        }

        private T CreatePopup<T>(T popup) where T : AUIPopup
        {
            var instance = Instantiator.InstantiatePrefabForComponent<T>(popup, transform);
            instance.Show();
            _activePopup = instance;
            return instance;
        }
        
        private T GetPopupByType<T>() where T : AUIPopup => 
            (T)popups.FirstOrDefault(x => x.GetType() == typeof(T));
    }
}