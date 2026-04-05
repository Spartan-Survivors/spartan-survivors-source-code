using SpartanSurvivors.Tool.Models;
using SpartanSurvivors.Tool.Views.Save;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace SpartanSurvivors.Tool.Views.Save
{
    public enum FrameRate
    {
        ThirtyFPS,
        SixtyFPS,
    }

    public class Data
    {
        public int Rank { get; set; } = 0;
        public RankLevel RankLevel { get; set; }

        public FrameRate FrameRate { get; set; } = FrameRate.SixtyFPS;
        public int RankXP { get; set; } = 0;
        public int Volume { get; set; } = 100;
        public uint SpartanPoint { get; set; } = 0;
        public uint SpartanPointTotal { get; set; } = 0;

        public List<string> UnlockedWeaponsId = new List<string>();
        // public ObservableCollection<Weapon> UnlockedWeapons { get; set; }

        public List<string> UnlockedPerksId = new List<string>();
        public List<string> UnlockedGlobalPerksId = new List<string>();

        public void UpdateData(List<RankLevel> ranks, List<Weapon> weapons, List<Perk> perks)
        {
            RankLevel = ranks[Rank];

            // UnlockedWeapons = new ObservableCollection<Weapon>(weapons.Where(x => UnlockedWeaponsId.Contains(x.StringId)));
        }

        public void UpdateDataBeforeSave(List<RankLevel> ranks, List<Weapon> weapons, List<Perk> perks)
        {
            Rank = ranks.IndexOf(RankLevel);

            // UnlockedWeaponsId = UnlockedWeapons.Select(w => w.StringId).ToList();
        }
    }
}

namespace SpartanSurvivors.Tool.Views
{
    /// <summary>
    /// Interaction logic for SaveDialog.xaml
    /// </summary>
    public partial class SaveDialog : Window
    {
        public List<RankLevel> Ranks { get; private set; }
        public List<Weapon> Weapons { get; private set; }
        public List<Perk> Perks { get; private set; }

        public Data Data { get; set; }

        private static string SaveFilePath
            = $"{Path.GetFullPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "..", "LocalLow"))}/Bathrobe/Spartan Survivors/save.ss";

        public SaveDialog(List<RankLevel> ranks, List<Weapon> weapons, List<Perk> perks)
        {
            Ranks = ranks;
            Weapons = weapons;
            Perks = perks;

            Data = new Data();
            Load();

            InitializeComponent();
            DataContext = this;
        }

        private void Load()
        {
            try
            {
                using (var br = new BinaryReader(File.Open(SaveFilePath, FileMode.Open, FileAccess.Read)))
                {
                    Data.Rank = br.ReadInt32();
                    br.ReadInt32(); // Old PlayerColor
                    br.ReadInt32(); // FrameRate
                    Data.RankXP = br.ReadInt32();
                    Data.Volume = br.ReadInt32();
                    Data.SpartanPoint = br.ReadUInt32();
                    Data.SpartanPointTotal = br.ReadUInt32();
                    int count = br.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string str = br.ReadString();
                        Data.UnlockedWeaponsId.Add(str);
                    }
                    count = br.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string str = br.ReadString();
                        Data.UnlockedPerksId.Add(str);
                    }
                    count = br.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string str = br.ReadString();
                        Data.UnlockedGlobalPerksId.Add(str);
                    }
                }
                Data.UpdateData(Ranks, Weapons, Perks);
            }
            catch (Exception) { }
        }

        private void Save()
        {
            IsEnabled = false;

            // Create the directory if it doesn't exist
            string directoryPath = Path.GetDirectoryName(SaveFilePath);
            Directory.CreateDirectory(directoryPath);

            // Save the data to the file
            Data.UpdateDataBeforeSave(Ranks, Weapons, Perks);
            using (var bw = new BinaryWriter(File.Open(SaveFilePath, FileMode.Create, FileAccess.Write)))
            {
                bw.Write(Data.Rank);
                bw.Write(0); // Old PlayerColor
                bw.Write(1); // Framerate 60 FPS
                bw.Write(Data.RankXP);
                bw.Write(Data.Volume); // Volume 100
                bw.Write(Data.SpartanPoint);
                bw.Write(Data.SpartanPointTotal);
                bw.Write(Data.UnlockedWeaponsId.Count);
                foreach (string str in Data.UnlockedWeaponsId)
                {
                    bw.Write(str);
                }
                bw.Write(Data.UnlockedPerksId.Count);
                foreach (string str in Data.UnlockedPerksId)
                {
                    bw.Write(str);
                }
                bw.Write(Data.UnlockedGlobalPerksId.Count);
                foreach (string str in Data.UnlockedGlobalPerksId)
                {
                    bw.Write(str);
                }
            }
        }

        // Actions
        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            Save();
            Close();
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
