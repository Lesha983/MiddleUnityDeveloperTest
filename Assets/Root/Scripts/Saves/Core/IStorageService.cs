namespace MiddleUnityDeveloperTest.Saves
{
    using System;
    using System.Collections.Generic;

    public interface IStorageService
    {
        void Setup();
        void SaveAll();
    }
}