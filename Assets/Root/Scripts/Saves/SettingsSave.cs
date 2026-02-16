namespace MiddleUnityDeveloperTest.Saves
{
    public class SettingsSaveData : ISaveComponent
    {
        public bool IsMusicEnabled;
        public bool IsSoundEffectsEnabled;
        public float MusicVolume; 
    }
    
    [SaveId("Settings")]
    public class SettingsSave : SaveableComponent<SettingsSaveData>
    {
        private bool _isMusicEnabled;
        private bool _isSoundEffectsEnabled;
        private float _musicVolume;
        
        public bool IsMusicEnabled
        {
            get => _isMusicEnabled;
            set
            {
                _isMusicEnabled = value;
                Save();
            }
        }

        public bool IsSoundEffectsEnabled
        {
            get => _isSoundEffectsEnabled;
            set
            {
                _isSoundEffectsEnabled = value;
                Save();
            }
        }

        public float MusicVolume
        {
            get => _musicVolume;
            set
            {
                _musicVolume = value;
                Save();
            }
        }

        public override SettingsSaveData Serialize()
        {
            return new SettingsSaveData()
            {
                IsMusicEnabled = _isMusicEnabled,
                IsSoundEffectsEnabled = _isSoundEffectsEnabled,
                MusicVolume = _musicVolume
            };
        }

        public override void Deserialize(SettingsSaveData data)
        {
            _isMusicEnabled = data.IsMusicEnabled;
            _isSoundEffectsEnabled = data.IsSoundEffectsEnabled;
            _musicVolume = data.MusicVolume;
        }
    }
}