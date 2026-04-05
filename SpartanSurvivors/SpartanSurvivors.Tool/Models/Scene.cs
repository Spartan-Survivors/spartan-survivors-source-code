using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool.Models
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class WaveEnemy : CustomViewModel, ICloneable
    {
        [DataMember(Order = 0)]
        public string EnemyStringId { get; set; }

        [DataMember(Name = "Name", Order = 1)]
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                SetPropertyValue(ref _name, value, nameof(Name));
            }
        }

        [DataMember(Order = 2)]
        public int Weight { get; set; } = 1;

        public WaveEnemy Clone()
        {
            return (WaveEnemy)MemberwiseClone();
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Wave : CustomViewModel, ICloneable, IStringId
    {
        [DataMember(Order = 10)]
        public string StringId { get; set; }

        [DataMember(Name = "Name", Order = 9)]
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                SetPropertyValue(ref _name, value, nameof(Name));
            }
        }

        [DataMember(Name = "Duration", Order = 3)]
        private float _duration;
        public float Duration
        {
            get => _duration;
            set
            {
                SetPropertyValue(ref _duration, value, nameof(Duration));
            }
        }

        [DataMember(Order = 6)]
        public float Frequency { get; set; }

        [DataMember(Order = 8)]
        public int MinimumEntities { get; set; }

        [DataMember(Order = 7)]
        public int MaximumEntities { get; set; }

        [DataMember(Order = 0)]
        public int Curve { get; set; } = 0;

        [DataMember(Order = 12)]
        public int Zone { get; set; } = 0;

        [DataMember(Name = "Enemies", Order = 5)]
        public ObservableCollection<WaveEnemy> Enemies { get; set; }

        [DataMember(Name = "EnableDrop", Order = 4)]
        private bool _enableDrop = false;
        public bool EnableDrop
        {
            get => _enableDrop;
            set
            {
                _enableDrop = value;
                RaisePropertyChanged(nameof(EnableDrop));
            }
        }

        [DataMember(Name = "DropSpawnPercentage", Order = 2)]
        private int _dropSpawnPercentage = 0;
        public int DropSpawnPercentage
        {
            get => _dropSpawnPercentage;
            set
            {
                _dropSpawnPercentage = value;
                RaisePropertyChanged(nameof(DropSpawnPercentage));
            }
        }

        [DataMember(Order = 13)]
        public bool MinMaxNotAffectedModificator { get; set; } = false;

        [DataMember(Order = 1)]
        public ObservableCollection<int> DropIds { get; set; }

        public bool DropHealth { get; set; } = false;
        public bool DropLevelUp { get; set; } = false;
        public bool DropFallout { get; set; } = false;
        public bool DropTeleport { get; set; } = false;
        public bool DropMagnet { get; set; } = false;
        public bool DropDamageBoost { get; set; } = false;
        public bool DropSpeedBoost { get; set; } = false;
        public bool DropOvershield { get; set; } = false;

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (string.IsNullOrEmpty(StringId))
                StringId = Guid.NewGuid().ToString();

            if (Enemies == null)
                Enemies = new ObservableCollection<WaveEnemy>();
            RaisePropertyChanged(nameof(Enemies));

            if (DropIds == null)
                DropIds = new ObservableCollection<int>();
            else
            {
                if (DropIds.Contains(0))
                    DropHealth = true;
                if (DropIds.Contains(1))
                    DropLevelUp = true;
                if (DropIds.Contains(2))
                    DropFallout = true;
                if (DropIds.Contains(3))
                    DropTeleport = true;
                if (DropIds.Contains(4))
                    DropMagnet = true;
                if (DropIds.Contains(5))
                    DropDamageBoost = true;
                if (DropIds.Contains(6))
                    DropSpeedBoost = true;
                if (DropIds.Contains(7))
                    DropOvershield = true;
            }
            RaisePropertyChanged(nameof(DropIds));
        }

        [OnSerialized]
        private void OnSerialized(StreamingContext context)
        {
            DropIds.Clear();
            if (DropHealth == true)
                DropIds.Add(0);
            if (DropLevelUp == true)
                DropIds.Add(1);
            if (DropFallout == true)
                DropIds.Add(2);
            if (DropTeleport == true)
                DropIds.Add(3);
            if (DropMagnet == true)
                DropIds.Add(4);
            if (DropDamageBoost == true)
                DropIds.Add(5);
            if (DropSpeedBoost == true)
                DropIds.Add(6);
            if (DropOvershield == true)
                DropIds.Add(7);
        }

        public Wave()
        {
            StringId = Guid.NewGuid().ToString();
            OnDeserialized(new StreamingContext());
            Enemies = new ObservableCollection<WaveEnemy>();
            DropIds = new ObservableCollection<int>();
        }

        public Wave Clone()
        {
            var clone = (Wave)MemberwiseClone();
            clone.Enemies = [.. Enemies];
            clone.DropIds = [.. DropIds];

            return clone;
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Scene : CustomViewModel, ICloneable, IStringId
    {
        [DataMember(Order = 5)]
        public string StringId { get; set; }

        [DataMember(Name = "Name", Order = 4)]
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                SetPropertyValue(ref _name, value, nameof(Name));
            }
        }

        [DataMember(Order = 0)]
        public string Description { get; set; }

        [DataMember(Order = 1)]
        public string Image { get; set; }

        [DataMember(Order = 2)]
        public string Map { get; set; }

        [DataMember(Order = 3)]
        public string Music { get; set; }

        [DataMember(Name = "Waves", Order = 6)]
        public ObservableCollection<Wave> Waves { get; set; }

        [DataMember(Order = 7)]
        public bool Draft { get; set; } = false;

        [DataMember(Name = "Weather", Order = 8)]
        private bool _weather;
        public bool Weather
        {
            get => _weather;
            set
            {
                SetPropertyValue(ref _weather, value, nameof(Weather));
            }
        }

        [DataMember(Name = "WeatherMinSpawnDelay", Order = 9)]
        private float? _weatherMinSpawnDelay;
        public float? WeatherMinSpawnDelay
        {
            get => _weatherMinSpawnDelay;
            set
            {
                SetPropertyValue(ref _weatherMinSpawnDelay, value, nameof(WeatherMinSpawnDelay));
            }
        }

        [DataMember(Name = "WeatherMaxSpawnDelay", Order = 10)]
        private float? _weatherMaxSpawnDelay;
        public float? WeatherMaxSpawnDelay
        {
            get => _weatherMaxSpawnDelay;
            set
            {
                SetPropertyValue(ref _weatherMaxSpawnDelay, value, nameof(WeatherMaxSpawnDelay));
            }
        }

        [DataMember(Name = "WeatherSpawnCount", Order = 11)]
        private int? _weatherSpawnCount;
        public int? WeatherSpawnCount
        {
            get => _weatherSpawnCount;
            set
            {
                SetPropertyValue(ref _weatherSpawnCount, value, nameof(WeatherSpawnCount));
            }
        }

        [DataMember(Name = "WeatherFallVelocity", Order = 12)]
        private float? _weatherFallVelocity;
        public float? WeatherFallVelocity
        {
            get => _weatherFallVelocity;
            set
            {
                SetPropertyValue(ref _weatherFallVelocity, value, nameof(WeatherFallVelocity));
            }
        }

        [DataMember(Name = "WeatherSizeX", Order = 13)]
        private float? _weatherSizeX;
        public float? WeatherSizeX
        {
            get => _weatherSizeX;
            set
            {
                SetPropertyValue(ref _weatherSizeX, value, nameof(WeatherSizeX));
            }
        }

        [DataMember(Name = "WeatherSizeY", Order = 14)]
        private float? _weatherSizeY;
        public float? WeatherSizeY
        {
            get => _weatherSizeY;
            set
            {
                SetPropertyValue(ref _weatherSizeY, value, nameof(WeatherSizeY));
            }
        }

        [DataMember(Name = "WeatherWindX", Order = 15)]
        private float? _weatherWindX;
        public float? WeatherWindX
        {
            get => _weatherWindX;
            set
            {
                SetPropertyValue(ref _weatherWindX, value, nameof(WeatherWindX));
            }
        }

        [DataMember(Name = "WeatherWindY", Order = 16)]
        private float? _weatherWindY;
        public float? WeatherWindY
        {
            get => _weatherWindY;
            set
            {
                SetPropertyValue(ref _weatherWindY, value, nameof(WeatherWindY));
            }
        }

        [DataMember(Name = "WeatherColorR", Order = 17)]
        private int? _weatherColorR;
        public int? WeatherColorR
        {
            get => _weatherColorR;
            set
            {
                SetPropertyValue(ref _weatherColorR, value, nameof(WeatherColorR));
            }
        }

        [DataMember(Name = "WeatherColorG", Order = 18)]
        private int? _weatherColorG;
        public int? WeatherColorG
        {
            get => _weatherColorG;
            set
            {
                SetPropertyValue(ref _weatherColorG, value, nameof(WeatherColorG));
            }
        }

        [DataMember(Name = "WeatherColorB", Order = 19)]
        private int? _weatherColorB;
        public int? WeatherColorB
        {
            get => _weatherColorB;
            set
            {
                SetPropertyValue(ref _weatherColorB, value, nameof(WeatherColorB));
            }
        }

        [DataMember(Name = "WeatherColorA", Order = 20)]
        private int? _weatherColorA;
        public int? WeatherColorA
        {
            get => _weatherColorA;
            set
            {
                SetPropertyValue(ref _weatherColorA, value, nameof(WeatherColorA));
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (Waves == null)
                Waves = new ObservableCollection<Wave>();
            RaisePropertyChanged(nameof(Waves));
            Waves.CollectionChanged += (_, _) => RaisePropertyChanged(nameof(Waves));
        }

        public Scene()
        {
            StringId = Guid.NewGuid().ToString();
            Waves = new ObservableCollection<Wave>();
        }

        public Scene Clone()
        {
            var clone = (Scene)MemberwiseClone();
            clone.Waves = [.. Waves];

            return clone;
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }
}
