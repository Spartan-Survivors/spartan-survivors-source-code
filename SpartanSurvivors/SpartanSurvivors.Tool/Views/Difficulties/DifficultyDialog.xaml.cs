using SpartanSurvivors.Tool.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SpartanSurvivors.Tool.Views
{
    /// <summary>
    /// Interaction logic for DifficultyDialog.xaml
    /// </summary>
    public partial class DifficultyDialog : UserControl, INotifyPropertyChanged, IAssetEditor
    {
        public SpartanSurvivorsToolViewModel ProjectContext { get; private set; }
        public Difficulty Difficulty { get; private set; }
        public List<Perk> Perks { get; private set; }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        // IAssetEditor
        public string Guid { get => Difficulty.StringId; }

        public DifficultyDialog(SpartanSurvivorsToolViewModel project, Difficulty difficulty)
        {
            ProjectContext = project;

            Perks = ProjectContext.Perks.ToList();
            ProjectContext.Perks.CollectionChanged += Perks_CollectionChanged;

            // Add null choice
            var nullPerk = new Perk();
            nullPerk.Name = "None";
            nullPerk.StringId = "";
            Perks.Insert(0, nullPerk);

            InitializeComponent();

            Difficulty = difficulty;
            DataContext = this;
        }

        private void Perks_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Perks = ProjectContext.Perks.ToList();

            // Add null choice
            var nullPerk = new Perk();
            nullPerk.Name = "None";
            nullPerk.StringId = "";
            Perks.Insert(0, nullPerk);

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Perks)));
        }

        public void Dispose()
        {
            ProjectContext.Perks.CollectionChanged -= Perks_CollectionChanged;
        }

        private void UpdateOrCreate()
        {
            IsEnabled = false;

            var item = ProjectContext.Difficulties.FirstOrDefault(x => x.StringId == Difficulty.StringId);
            if (item != null) // Update
                ProjectContext.UpdateItem(ProjectContext.Difficulties, Difficulty);
            else // Create
                ProjectContext.Difficulties.Add(Difficulty);

            // Save to file
            ProjectContext.SaveCommand.Execute(null);
            IsEnabled = true;
        }

        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void OnSaveAndContinue_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }
    }
}
