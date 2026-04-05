using SpartanSurvivors.Shared.Helpers.SaveData;
using System;
using System.Collections.Generic;
using System.IO;

namespace SpartanSurvivors.Shared.Helpers.SaveData
{
    public class Data
    {
        public int Rank = 0;
        public int RankXP = 0;
        public uint SpartanPoint = 0;
        public uint SpartanPointTotal = 0;
        public List<string> UnlockedWeaponsId = new List<string>();
        public List<string> UnlockedPerksId = new List<string>();
        public List<string> UnlockedUpgradePerksId = new List<string>();
        public int CurrentLevel = 0;
        public string Difficulty = "8840c3bf-5989-49c8-8157-aeed8274da81";
        public string Player = "6aca34a2-5e92-4fc9-a43f-cbe839a85007";
        public Dictionary<string, List<string>> LevelsDifficulties = new Dictionary<string, List<string>>();
        public bool CustomGameEnabled = false;
        public int CustomGameWeapon = 7;
        public int CustomGamePerk = 7;
        public int CustomGameShield = 100;
        public int CustomGameSpeed = 100;
        public bool CustomGameLevelUpAuto = false;
        public bool CustomGameEndless = false;
        public int CustomGameEndlessPowerCycle = 30;
        public bool CongratulationsModal = false;
        public string PlayerName = "";
        public bool MythicIsUnlocked = false;
        public Dictionary<string, Dictionary<string, List<string>>> PlayerLevelsDifficulties = new Dictionary<string, Dictionary<string, List<string>>>();
    }

    public struct CustomGameUIData
    {
        public bool CustomGameEnabled { get; set; }
        public int CustomGameWeapon { get; set; }
        public int CustomGamePerk { get; set; }
        public int CustomGameShield { get; set; }
        public int CustomGameSpeed { get; set; }
        public bool CustomGameLevelUpAuto { get; set; }
        public bool CustomGameEndless { get; set; }
        public int CustomGameEndlessPowerCycle { get; set; }

        public CustomGameUIData(bool customGameEnabled, int customGameWeapon, int customGamePerk, int customGameShield, int customGameSpeed, bool customGameLevelUpAuto, bool customGameEndless, int customGameEndlessPowerCycle)
        {
            CustomGameEnabled = customGameEnabled;
            CustomGameWeapon = customGameWeapon;
            CustomGamePerk = customGamePerk;
            CustomGameShield = customGameShield;
            CustomGameSpeed = customGameSpeed;
            CustomGameLevelUpAuto = customGameLevelUpAuto;
            CustomGameEndless = customGameEndless;
            CustomGameEndlessPowerCycle = customGameEndlessPowerCycle;
        }
    }
}

namespace SpartanSurvivors.Shared.Helpers
{
    public class Save
    {
#if ANDROID || IOS
        public static string SaveFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "save.ss");
#else
        public static string SaveFilePath
            = $"{Path.GetFullPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "..", "LocalLow"))}/Bathrobe/Spartan Survivors/save.ss";
#endif

        public static void SaveToBinary(Data data)
        {
#if !(ANDROID || IOS)
            // Create the directory if it doesn't exist
            string directoryPath = Path.GetDirectoryName(SaveFilePath);
            Directory.CreateDirectory(directoryPath);
#endif

            // Save the data to the file
            using (var bw = new BinaryWriter(File.Open(SaveFilePath, FileMode.Create, FileAccess.Write)))
            {
                bw.Write(data.Rank);
                bw.Write(0); // Old PlayerColor
                bw.Write(data.RankXP);
                bw.Write(data.SpartanPoint);
                bw.Write(data.SpartanPointTotal);
                bw.Write(data.UnlockedWeaponsId.Count);
                foreach (string str in data.UnlockedWeaponsId)
                {
                    bw.Write(str);
                }
                bw.Write(data.UnlockedPerksId.Count);
                foreach (string str in data.UnlockedPerksId)
                {
                    bw.Write(str);
                }
                bw.Write(data.UnlockedUpgradePerksId.Count);
                foreach (string str in data.UnlockedUpgradePerksId)
                {
                    bw.Write(str);
                }
                bw.Write(data.CurrentLevel);
                bw.Write(data.Difficulty);
                bw.Write(data.Player);
                bw.Write(data.LevelsDifficulties.Count);
                foreach (var pair in data.LevelsDifficulties)
                {
                    bw.Write(pair.Key); // Write difficulty id
                    bw.Write(pair.Value.Count);

                    foreach (var level in pair.Value)
                        bw.Write(level); // Write each level id
                }
                bw.Write(data.CustomGameEnabled);
                bw.Write(data.CustomGameWeapon);
                bw.Write(data.CustomGamePerk);
                bw.Write(data.CustomGameShield);
                bw.Write(data.CustomGameSpeed);
                bw.Write(data.CustomGameLevelUpAuto);
                bw.Write(data.CustomGameEndless);
                bw.Write(data.CustomGameEndlessPowerCycle);
                bw.Write(data.CongratulationsModal);
                bw.Write(data.PlayerName);
                bw.Write(data.MythicIsUnlocked);
                bw.Write(data.PlayerLevelsDifficulties.Count);
                foreach (var playerPair in data.PlayerLevelsDifficulties)
                {
                    bw.Write(playerPair.Key); // Write Player Id
                    bw.Write(playerPair.Value.Count);
                    foreach (var levelPair in playerPair.Value)
                    {
                        bw.Write(levelPair.Key); // Write Level Id
                        bw.Write(levelPair.Value.Count);
                        foreach (var diff in levelPair.Value)
                            bw.Write(diff); // Write Difficulty Id
                    }
                }
            }
        }

        public static Data ReadToBinary()
        {
            Data data = new Data();
            try
            {
                using (var br = new BinaryReader(File.Open(SaveFilePath, FileMode.Open, FileAccess.Read)))
                {
                    data.Rank = br.ReadInt32();
                    br.ReadInt32(); // Old PlayerColor
                    data.RankXP = br.ReadInt32();
                    data.SpartanPoint = br.ReadUInt32();
                    data.SpartanPointTotal = br.ReadUInt32();
                    int count = br.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string str = br.ReadString();
                        data.UnlockedWeaponsId.Add(str);
                    }
                    count = br.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string str = br.ReadString();
                        data.UnlockedPerksId.Add(str);
                    }
                    count = br.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string str = br.ReadString();
                        data.UnlockedUpgradePerksId.Add(str);
                    }
                    data.CurrentLevel = br.ReadInt32();
                    data.Difficulty = br.ReadString();
                    data.Player = br.ReadString();
                    count = br.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string key = br.ReadString();
                        int listCount = br.ReadInt32();
                        List<string> values = new List<string>();

                        for (int j = 0; j < listCount; j++)
                            values.Add(br.ReadString());

                        data.LevelsDifficulties[key] = values;
                    }
                    data.CustomGameEnabled = br.ReadBoolean();
                    data.CustomGameWeapon = br.ReadInt32();
                    data.CustomGamePerk = br.ReadInt32();
                    data.CustomGameShield = br.ReadInt32();
                    data.CustomGameSpeed = br.ReadInt32();
                    data.CustomGameLevelUpAuto = br.ReadBoolean();
                    data.CustomGameEndless = br.ReadBoolean();
                    data.CustomGameEndlessPowerCycle = br.ReadInt32();
                    data.CongratulationsModal = br.ReadBoolean();
                    data.PlayerName = br.ReadString();
                    data.MythicIsUnlocked = br.ReadBoolean();

                    int playerCount = br.ReadInt32();
                    for (int i = 0; i < playerCount; i++)
                    {
                        string playerId = br.ReadString();
                        int levelCount = br.ReadInt32();
                        var levelDict = new Dictionary<string, List<string>>();

                        for (int j = 0; j < levelCount; j++)
                        {
                            string levelId = br.ReadString();
                            int diffCount = br.ReadInt32();
                            var diffList = new List<string>();

                            for (int k = 0; k < diffCount; k++)
                                diffList.Add(br.ReadString());

                            levelDict[levelId] = diffList;
                        }
                        data.PlayerLevelsDifficulties[playerId] = levelDict;
                    }
                }
            }
            catch (Exception) { }
            return data;
        }
    }
}
