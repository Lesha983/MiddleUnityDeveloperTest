namespace MiddleUnityDeveloperTest.Saves
{
    public class ProgressSaveData : ISaveComponent
    {
        public int MaxWave;
    }
    
    [SaveId("Progress")]
    public class ProgressSave : SaveableComponent<ProgressSaveData>
    {
        private int _maxLevel;

        public int MaxLevel
        {
            get => _maxLevel;
            set
            {
                _maxLevel = value;
                Save();
            }
        }
        
        public override ProgressSaveData Serialize()
        {
            return new ProgressSaveData()
            {
                MaxWave = _maxLevel,
            };
        }

        public override void Deserialize(ProgressSaveData data)
        {
            _maxLevel = data.MaxWave;
        }
    }
}