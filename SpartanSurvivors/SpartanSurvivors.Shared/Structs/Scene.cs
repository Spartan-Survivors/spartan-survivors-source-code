using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    public enum WaveCurve
    {
        Linear = 0,
        EaseIn = 1,
        EaseOut = 2,
        EaseInOut = 3,
    }

    public enum WaveZone
    {
        Full = 0,
        Rotative = 1,
    }

    public enum SceneWeather
    {
        None = 0,
        Rainy = 1,
        Snowy = 2,
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class WaveEnemy
    {
        [DataMember(Order = 0)]
        public string EnemyStringId { get; set; }

        [DataMember(Order = 1)]
        public string Name { get; set; }

        [DataMember(Order = 2)]
        public int Weight { get; set; }
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Wave
    {
        [DataMember(Order = 10)]
        public string StringId { get; set; }

        [DataMember(Order = 9)]
        public string Name { get; set; }

        [DataMember(Name = "Duration", Order = 3)]
        public float Duration { get; set; }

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
        public List<WaveEnemy> Enemies { get; set; }

        [DataMember(Name = "EnableDrop", Order = 4)]
        public bool EnableDrop { get; set; } = false;

        [DataMember(Name = "DropSpawnPercentage", Order = 2)]
        public int DropSpawnPercentage { get; set; }

        [DataMember(Order = 13)]
        public bool MinMaxNotAffectedModificator { get; set; } = false;

        [DataMember(Order = 1)]
        public List<int> DropIds { get; set; }
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Scene
    {
        [DataMember(Order = 5)]
        public string StringId { get; set; }

        [DataMember(Name = "Name", Order = 4)]
        public string Name { get; set; }

        [DataMember(Order = 0)]
        public string Description { get; set; }

        [DataMember(Order = 1)]
        public string Image { get; set; }

        [DataMember(Order = 2)]
        public string Map { get; set; }

        [DataMember(Order = 3)]
        public string Music { get; set; }

        [DataMember(Name = "Waves", Order = 6)]
        public List<Wave> Waves { get; set; }

        [DataMember(Order = 7)]
        public bool Draft { get; set; } = false;

        [DataMember(Order = 8)]
        public bool Weather { get; set; } = false;

        [DataMember(Order = 9)]
        public float? WeatherMinSpawnDelay { get; set; }

        [DataMember(Order = 10)]
        public float? WeatherMaxSpawnDelay { get; set; }

        [DataMember(Order = 11)]
        public int? WeatherSpawnCount { get; set; }

        [DataMember(Order = 12)]
        public float? WeatherFallVelocity { get; set; }

        [DataMember(Order = 13)]
        public float? WeatherSizeX { get; set; }

        [DataMember(Order = 14)]
        public float? WeatherSizeY { get; set; }

        [DataMember(Order = 15)]
        public float? WeatherWindX { get; set; }

        [DataMember(Order = 16)]
        public float? WeatherWindY { get; set; }

        [DataMember(Order = 17)]
        public int? WeatherColorR { get; set; }

        [DataMember(Order = 18)]
        public int? WeatherColorG { get; set; }

        [DataMember(Order = 19)]
        public int? WeatherColorB { get; set; }

        [DataMember(Order = 20)]
        public int? WeatherColorA { get; set; }
    }
}
