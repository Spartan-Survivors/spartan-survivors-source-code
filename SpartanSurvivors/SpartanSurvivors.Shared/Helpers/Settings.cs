using BathrobeCore.Helpers;
using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace SpartanSurvivors.Shared.Helpers
{
    public enum KeyboardLayout
    {
        QWERTY = 0,
        AZERTY = 1
    }

    [DataContract(Name = "Settings", Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors")]
    public class SettingsData
    {
        [DataMember(Name = "KeyboardLayout")]
        private int KeyboardLayoutValue
        {
            get => (int)KeyboardLayout;
            set => KeyboardLayout = (KeyboardLayout)value;
        }
        public KeyboardLayout KeyboardLayout { get; set; } = KeyboardLayout.QWERTY;

        private float _timeScale = 1.2f;

        [DataMember]
        public float TimeScale
        {
            get => _timeScale;
            set => _timeScale = Math.Max(1.2f, value); // Enforce minimum of 1.0
        }

        [DataMember]
        public int Volume { get; set; } = 100;

        [DataMember]
        public int SoundVolume { get; set; } = 100;

        [DataMember]
        public int MusicVolume { get; set; } = 75;

        [DataMember]
        public bool Fullscreen { get; set; } = false;

        [DataMember]
        public bool IsCustomCursorEnabled { get; set; } = true;

        public SettingsData()
        {
            var detectedLayout = KeyboardLayoutDetector.GetLayout();
            Console.WriteLine($"Detected keyboard layout: {detectedLayout}");
            if (detectedLayout == KeyboardLayoutDetector.KeyboardLayoutType.Azerty)
                KeyboardLayout = KeyboardLayout.AZERTY;
        }
    }

    public struct SaveUIData
    {
        public int Volume { get; set; }
        public int SoundVolume { get; set; }
        public int MusicVolume { get; set; }
        public float TimeScale { get; set; }
        public int KeyboardLayout { get; set; }
        public bool Fullscreen { get; set; }
        public bool IsCustomCursorEnabled { get; set; }

        public SaveUIData(int volume, int soundVolume, int musicVolume, float timeScale, int keyboardLayout, bool fullscreen, bool isCustomCursorEnabled)
        {
            Volume = volume;
            SoundVolume = soundVolume;
            MusicVolume = musicVolume;
            TimeScale = timeScale;
            KeyboardLayout = keyboardLayout;
            Fullscreen = fullscreen;
            IsCustomCursorEnabled = isCustomCursorEnabled;
        }
    }

    public class SettingsManager : Singleton<SettingsManager>
    {
        private SettingsData _currentSettings = new SettingsData();
        public static string SaveFilePath =
            $"{Path.GetFullPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "..", "LocalLow"))}/Bathrobe/Spartan Survivors/settings.xml";

        public void SaveSettings()
        {
            try
            {
                var directory = Path.GetDirectoryName(SaveFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var serializer = new DataContractSerializer(typeof(SettingsData), new DataContractSerializerSettings
                {
                    PreserveObjectReferences = false,
                    KnownTypes = new[] { typeof(int) }
                });
                using (var writer = XmlWriter.Create(SaveFilePath, new XmlWriterSettings { Indent = true }))
                {
                    serializer.WriteObject(writer, _currentSettings);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        public void LoadSettings()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    bool isCustomCursorEnabledPresent = false;

                    // Check if the property exists in the XML
                    using (var fileStream = File.OpenRead(SaveFilePath))
                    using (var xmlReader = XmlReader.Create(fileStream))
                    {
                        while (xmlReader.Read())
                        {
                            if (xmlReader.NodeType == XmlNodeType.Element &&
                                xmlReader.Name == nameof(SettingsData.IsCustomCursorEnabled))
                            {
                                isCustomCursorEnabledPresent = true;
                                break;
                            }
                        }
                    }

                    var serializer = new DataContractSerializer(typeof(SettingsData), new DataContractSerializerSettings
                    {
                        PreserveObjectReferences = false,
                        KnownTypes = new[] { typeof(int) }
                    });
                    using (var reader = XmlReader.Create(SaveFilePath))
                    {
                        _currentSettings = (SettingsData)serializer.ReadObject(reader);
                    }

                    // Ensure TimeScale is valid
                    _currentSettings.TimeScale = _currentSettings.TimeScale; // Triggers setter logic

                    // Only set to true if property was missing in the file (first run after update)
                    if (!isCustomCursorEnabledPresent)
                    {
                        _currentSettings.IsCustomCursorEnabled = true;
                        SaveSettings(); // Persist the change
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading settings: {ex.Message}");
            }
        }

        public SettingsData GetSettings()
        {
            return _currentSettings;
        }
    }
}
