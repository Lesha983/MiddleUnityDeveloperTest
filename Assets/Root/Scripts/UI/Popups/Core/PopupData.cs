namespace MiddleUnityDeveloperTest.UI
{
    using System;
    using System.Collections.Generic;

    public class PopupData
    {
        public string Title;
        public string Body;
        public List<PopupButtonData> Buttons;
    }
    
    public class PopupButtonData
    {
        public string Label;
        public Action Callback;

        public PopupButtonData(string label, Action callback)
        {
            Label = label;
            Callback = callback;
        }
    }
}