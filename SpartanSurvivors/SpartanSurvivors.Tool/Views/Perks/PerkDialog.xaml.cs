using SpartanSurvivors.Tool.Models;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SpartanSurvivors.Tool.Views
{
    public partial class PerkDialog : UserControl, INotifyPropertyChanged, IAssetEditor
    {
        private readonly SpartanSurvivorsToolViewModel ProjectContext;
        public Perk Perk { get; private set; }
        public List<Perk> Perks { get; private set; }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        // IAssetEditor
        public string Guid { get => Perk.StringId; }

        public PerkDialog(SpartanSurvivorsToolViewModel project, Perk perk)
        {
            ProjectContext = project;

            Perk = perk;

            Perks = ProjectContext.Perks.Where(i => i.StringId != Perk.StringId).ToList();
            ProjectContext.Perks.CollectionChanged += Perks_CollectionChanged;

            // Add null choice
            var nullPerk = new Perk();
            nullPerk.Name = "None";
            nullPerk.StringId = "";
            Perks.Insert(0, nullPerk);

            InitializeComponent();
            DataContext = this;
        }

        private void Perks_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Perks = ProjectContext.Perks.Where(i => i.StringId != Perk.StringId).ToList();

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

            // Update or create
            var item = ProjectContext.Perks.FirstOrDefault(x => x.StringId == Perk.StringId);
            if (item != null) // Update
                ProjectContext.UpdateItem(ProjectContext.Perks, Perk);
            else // Create
                ProjectContext.Perks.Add(Perk);

            // Save to file
            ProjectContext.SaveCommand.Execute(null);
            IsEnabled = true;
        }

        private void OnSaveAndContinue_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
        }

        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }
    }
}
