namespace MiddleUnityDeveloperTest.Saves
{
    using System;

    [AttributeUsage(AttributeTargets.Class)]
    public class SaveIdAttribute : Attribute
    {
        public string Id { get; }

        public SaveIdAttribute(string id)
        {
            Id = id;
        }
    }
}