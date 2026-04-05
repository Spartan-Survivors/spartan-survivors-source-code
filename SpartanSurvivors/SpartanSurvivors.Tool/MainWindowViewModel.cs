using AvalonDock.Layout;
using AvalonDock.Layout.Serialization;
using BathrobeCore;
using Catel.IoC;
using Catel.MVVM;
using Catel.Services;
using MRULib;
using MRULib.MRU.Enums;
using MRULib.MRU.Interfaces;
using MRULib.MRU.Models.Persist;
using MRULib.MRU.ViewModels.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SpartanSurvivors.Tool.Documents;
using SpartanSurvivors.Tool.Utilities;
using SpartanSurvivors.Tool.Views;
using SpartanSurvivors.Tool.Views.UI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SpartanSurvivors.Tool
{
    public class MainWindowViewModel : ViewModel
    {
        public IMRUListViewModel MRUFileList { get; }

        public List<LayoutAnchorable> _tools = new List<LayoutAnchorable>();
        public List<LayoutAnchorable> Tools
        {
            get => _tools;
            set => SetPropertyValue(ref _tools, value, nameof(Tools));
        }

        public ObservableCollection<MenuItem> _layouts = new ObservableCollection<MenuItem>();
        public ObservableCollection<MenuItem> Layouts
        {
            get => _layouts;
            set => SetPropertyValue(ref _layouts, value, nameof(Layouts));
        }

        private ICommand _RemoveItemCommand;
        private ICommand _PinItemCommand;
        private ICommand _UnPinItemCommand;
        private ICommand _RemoveItemsOlderThanThisCommand;
        private ICommand _MovePinnedMruItemUPCommand;
        private ICommand _MovePinnedMruItemDownCommand;

        private Process _gameProcess = null;
        public int SelectedGameMode { get; set; } = 0; // 0 - Mobile | 1 - Desktop

        public MainWindowViewModel()
        {
            // MRU
            try
            {
                MRUFileList = MRUEntrySerializer.Load("most_recently_used.xml");
            }
            catch
            {
                MRUFileList = MRU_Service.Create_List();
            }

            // Commands
            NewCommand = new TaskCommand(New);
            OpenCommand = new Command(Open);
            SaveCommand = new Command(Save);
            SaveAsCommand = new Command(SaveAs);
            RunCommand = new Command(Run);
            OpenAssetsFolderCommand = new Command(OpenAssetsFolder);
            SpriteFactoryCommand = new Command(OpenSpriteFactory);
            TiledCommand = new Command(OpenTiled);
            SaveFolderCommand = new Command(OpenSaveFolder);
            ManageLayoutCommand = new Command(ManageLayout);
            SaveLayoutCommand = new Command(SaveLayout);
            ResetSaveCommand = new Command(ResetSave);
            ResetViewLayoutCommand = new Command(ResetViewLayout);
            OpenUIWindowCommand = new Command(OpenUIWindow);
            OpenGameSettingsCommand = new Command(OpenGameSettings);
            BuildCommand = new Command(Build);

            Title = App.Name;

            SpartanSurvivorsTool = new SpartanSurvivorsToolViewModel();
            SpartanSurvivorsTool.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName == "LogOutput")
                    return;

                if (Document != null)
                {
                    Document.IsSaved = false;
                    UpdateTitle();
                }
            };

            SpartanSurvivorsTool.SaveEvent += SpartanSurvivorsToolOnSaveEvent;
            SpartanSurvivorsTool.SaveWeakEvent += SpartanSurvivorsToolOnSaveWeakEvent;
            SpartanSurvivorsTool.RunAction = RunAction;

            IResourceManager.CacheEnabled = false;
            SelectedGameMode = Properties.Settings.Default.SelectedGameMode;

            OnArgumentsProvided();
            LoadLayouts();
        }

        private void OnArgumentsProvided()
        {
            string[] commandLineArgs = Environment.GetCommandLineArgs();
            if (commandLineArgs.Length > 1)
            {
                Load(commandLineArgs[1]);
            }
        }

        private void SpartanSurvivorsToolOnSaveEvent(object sender, EventArgs e)
        {
            Save();
        }

        private void SpartanSurvivorsToolOnSaveWeakEvent(object sender, EventArgs e)
        {
            SaveWeak();
        }

        private Document<SpartanSurvivorsFile> _document;
        public Document<SpartanSurvivorsFile> Document
        {
            get => _document;
            private set
            {
                if (SetPropertyValue(ref _document, value, nameof(Document)))
                    UpdateTitle();
            }
        }

        private SpartanSurvivorsToolViewModel _spartanSurvivorsTool;
        public SpartanSurvivorsToolViewModel SpartanSurvivorsTool
        {
            get => _spartanSurvivorsTool;
            private set => SetPropertyValue(ref _spartanSurvivorsTool, value, nameof(SpartanSurvivorsTool));
        }

        private void UpdateTitle()
        {
            var fileName = Document.IsNew ? "(untitled)" : Path.GetFileName(Document.FullPath);
            var savedIndicator = !Document.IsSaved ? "*" : string.Empty;
            Title = $"{App.Name} - {fileName}{savedIndicator}";
        }

        private void LoadLayouts()
        {
            if (Directory.Exists("layouts"))
            {
                Layouts.Clear();
                var layouts = new ObservableCollection<string>(Directory.GetFiles("layouts"));
                foreach (var file in layouts)
                {
                    var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file);
                    var menuItem = new MenuItem { Header = fileNameWithoutExtension, Tag = file };
                    menuItem.Click += Layout_Click;
                    Layouts.Add(menuItem);
                }
            }
        }

        private void Layout_Click(object sender, RoutedEventArgs e)
        {
            if (SpartanSurvivorsToolView.DockingManager == null)
                return;

            if (sender is MenuItem menuItem)
            {
                var filePath = menuItem.Tag as string;

                // Load
                if (File.Exists(filePath))
                {
                    var serializer = new XmlLayoutSerializer(SpartanSurvivorsToolView.DockingManager);
                    using (var reader = new StreamReader(filePath))
                    {
                        serializer.Deserialize(reader);
                    }
                    Properties.Settings.Default.CurrentLayout = filePath;
                }
            }
        }

        public ICommand NewCommand { get; }

        public async Task New()
        {
            if (await ConfirmSave())
            {
                Document = Document<SpartanSurvivorsFile>.New();
                SpartanSurvivorsTool.SetDocumentContent(Document);
                Document.IsSaved = true;
                UpdateTitle();
            }
        }

        public ICommand OpenCommand { get; }
        public async void Open()
        {
            if (await ConfirmSave())
            {
                var openFileService = DependencyResolver.Resolve<IOpenFileService>();

                DetermineOpenFileContext determineFileContext = new DetermineOpenFileContext();
                determineFileContext.Filter = $"{App.Name} (*{App.FileExtension})|*{App.FileExtension}";

                var result = await openFileService.DetermineFileAsync(determineFileContext);
                if (result.Result)
                {
                    var filePath = result.FileName;
                    Load(filePath);
                }
            }
        }

        public ICommand OpenPathCommand { get { return new RelayCommand<object>(OpenPath); } }
        public async void OpenPath(object p)
        {
            if (p is string == false)
                return;

            var param = p as string;

            if (param == null)
                return;

            if (await ConfirmSave())
                Load(param);
        }

        public ICommand BuildCommand { get; }
        public async void Build()
        {
            var progressDialog = new Progress();
            progressDialog.Show();

            // Disable all other windows
            foreach (Window window in Application.Current.Windows)
            {
                if (window != progressDialog)
                {
                    window.IsEnabled = false;
                }
            }

            await Task.Run(() =>
            {
                // Path
                string exeFile = new Uri(Assembly.GetEntryAssembly().Location).AbsolutePath;
                string dir = Path.GetDirectoryName(exeFile);
                string assetsPath = Path.GetFullPath(Path.Combine(dir, @"..\..\Assets"));
                string workingPath = Path.GetFullPath(Path.Combine(dir, @"..\..\Assets\Content"));
                string outputPath = Path.GetFullPath(Path.Combine(dir, @"..\..\Assets\Build"));

                // Build
                try
                {
                    // Copy to game folder
                    DirectoryInfo outputPathInfo = new DirectoryInfo(workingPath);
                    DirectoryInfo gameOutputPathInfo = new DirectoryInfo(outputPath);
                    ToolUtilities.CopyAll(outputPathInfo, gameOutputPathInfo, []);

                    // Fix .sf texture path
                    UpdateSFTexturePath(outputPath);

                    // Save the Game.xml
                    Document.Save(Path.Combine(outputPath, "Game.xml"), SpartanSurvivorsTool.GetDocumentContent, true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            });

            // Enable all other windows
            foreach (Window window in Application.Current.Windows)
            {
                if (window != progressDialog)
                {
                    window.IsEnabled = true;
                }
            }

            progressDialog.Shutdown();
        }

        private static void UpdateSFTexturePath(string outputPath)
        {
            foreach (var file in Directory.EnumerateFiles(outputPath, "*.sf", SearchOption.AllDirectories))
            {
                var json = File.ReadAllText(file);
                var jsonObject = JObject.Parse(json);

                var texturePath = jsonObject["textureAtlas"]["texture"].ToString();
                var relativePath = Path.GetRelativePath(outputPath, Path.GetDirectoryName(file));
                jsonObject["textureAtlas"]["texture"] = Path.Combine(relativePath, texturePath);

                File.WriteAllText(file, jsonObject.ToString(Formatting.None));
            }
        }


        public void Load(string filePath)
        {
            // Add to MRU
            try
            {
                MRUFileList.UpdateEntry(filePath);
                MRUEntrySerializer.Save("most_recently_used.xml", MRUFileList);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            // Open
            Document = Document<SpartanSurvivorsFile>.Load(filePath);
            SpartanSurvivorsTool.SetDocumentContent(Document);
            Document.IsSaved = true;
            UpdateTitle();
        }

        public ICommand SaveCommand { get; }
        public async void Save()
        {
            Properties.Settings.Default.SelectedGameMode = (sbyte)SelectedGameMode;
            if (Document == null || Document.FullPath.Length < 0)
            {
                try
                {
                    MRUEntrySerializer.Save("most_recently_used.xml", MRUFileList);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                return;
            }

            if (Document.IsNew)
            {
                SaveAs();
            }
            else
            {
                try
                {
                    Document.Save(SpartanSurvivorsTool.GetDocumentContent);
                    UpdateTitle();
                }
                catch (Exception e)
                {
                    var messageService = DependencyResolver.Resolve<IMessageService>();
                    await messageService.ShowAsync("Can't save, please create a back-up document.", "Can't save", MessageButton.OK, MessageImage.Warning);
                    SaveAs();
                }
            }
        }

        public void SaveWeak()
        {
            if (Document != null && Document.FullPath != null && Document.FullPath.Length > 0)
            {
                Document.Save(SpartanSurvivorsTool.GetDocumentContent);
                UpdateTitle();
            }
        }

        public ICommand SaveAsCommand { get; }

        public async void SaveAs()
        {
            var saveFileService = DependencyResolver.Resolve<ISaveFileService>();

            DetermineSaveFileContext determineFileContext = new DetermineSaveFileContext();
            determineFileContext.Filter = $"{App.Name} (*{App.FileExtension})|*{App.FileExtension}";
            determineFileContext.FileName = Path.ChangeExtension("Game", App.FileExtension);

            var result = await saveFileService.DetermineFileAsync(determineFileContext);
            if (result.Result)
            {
                var filePath = result.FileName;
                Document.Save(filePath, SpartanSurvivorsTool.GetDocumentContent);

                // Add to MRU
                try
                {
                    MRUFileList.UpdateEntry(filePath);
                    MRUEntrySerializer.Save("most_recently_used.xml", MRUFileList);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

                UpdateTitle();
            }
        }

        public ICommand RunCommand { get; }
        public void Run()
        {
            RunAction();
        }

        public void RunAction(string levelId = "", bool? mobile = null)
        {
            if (Document == null) return;

            // Save project
            Save();

            if (_gameProcess != null && !_gameProcess.HasExited)
                ProcessHelper.SetFocusToExternalApp(_gameProcess.ProcessName);
            else
            {
                // Run process
                _gameProcess = new Process();
                _gameProcess.StartInfo.FileName = "../../Game/SpartanSurvivors.ToolGame.exe";
                _gameProcess.StartInfo.UseShellExecute = false;
                _gameProcess.StartInfo.RedirectStandardOutput = true;
                _gameProcess.StartInfo.RedirectStandardError = true;
                _gameProcess.StartInfo.WorkingDirectory = "../../Assets";

                // Arguments
                string relativePath = Path.GetRelativePath(_gameProcess.StartInfo.FileName, Document.FullPath).Replace("\\", "/");
                _gameProcess.StartInfo.ArgumentList.Add(Path.GetFullPath(relativePath));
                _gameProcess.StartInfo.ArgumentList.Add(Path.GetFullPath("../../Assets/Content/"));
                _gameProcess.StartInfo.ArgumentList.Add(levelId);

                bool isMobile = SelectedGameMode == 0 ? true : false;
                if (mobile != null)
                    isMobile = (bool)mobile;
                _gameProcess.StartInfo.ArgumentList.Add(isMobile ? "true" : "false");

                // Set your output and error (asynchronous) handlers
                SpartanSurvivorsTool.LogOutput = string.Empty;
                _gameProcess.OutputDataReceived += (s, e) => SpartanSurvivorsTool.LogOutput += (e.Data + "\n");
                _gameProcess.ErrorDataReceived += (s, e) => SpartanSurvivorsTool.LogOutput += (e.Data + "\n");

                // Start process and handlers
                _gameProcess.Start();
                _gameProcess.BeginOutputReadLine();
                _gameProcess.BeginErrorReadLine();

                ProcessHelper.SetFocusToExternalApp(_gameProcess.ProcessName);
            }
        }

        public ICommand OpenAssetsFolderCommand { get; }

        public void OpenAssetsFolder()
        {
            string exeFile = new Uri(Assembly.GetEntryAssembly().Location).AbsolutePath;
            string dir = Path.GetDirectoryName(exeFile);
            string path = Path.GetFullPath(Path.Combine(dir, @"..\..\Assets\Content"));

            Process.Start(Environment.GetEnvironmentVariable("WINDIR") + @"\explorer.exe", path);
        }

        public ICommand SpriteFactoryCommand { get; }

        public void OpenSpriteFactory()
        {
            Process.Start("../SpriteFactory/SpriteFactory.exe");
        }

        public ICommand TiledCommand { get; }

        public void OpenTiled()
        {
            Process.Start("../Tiled/tiled.exe");
        }

        public ICommand SaveFolderCommand { get; }

        public void OpenSaveFolder()
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "explorer.exe";
            startInfo.Arguments = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\..\\" + "LocalLow";
            Process.Start(startInfo);
        }

        public ICommand ManageLayoutCommand { get; }
        public void ManageLayout()
        {
            var layoutManage = new LayoutManage();
            layoutManage.ShowDialog();
            LoadLayouts();
        }

        public ICommand SaveLayoutCommand { get; }
        public void SaveLayout()
        {
            var saveEditLayout = new LayoutEditSave();
            saveEditLayout.ShowDialog();
            LoadLayouts();
        }

        public ICommand ResetSaveCommand { get; }
        public void ResetSave()
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "..", "LocalLow", "Bathrobe", "Spartan Survivors", "save.ss");
            if (File.Exists(path))
                File.Delete(path);
        }

        public ICommand ResetViewLayoutCommand { get; }
        public async void ResetViewLayout()
        {
            Properties.Settings.Default.CurrentLayout = string.Empty;

            var messageService = DependencyResolver.Resolve<IMessageService>();
            await messageService.ShowAsync("Save your data and restart the app to reset the layout.", "Restart", MessageButton.OK, MessageImage.Information);
        }

        public ICommand OpenUIWindowCommand { get; }
        public void OpenUIWindow()
        {
            UIWindow UIWindow = new UIWindow();
            UIWindow.Show();
        }

        public ICommand OpenGameSettingsCommand { get; }
        public void OpenGameSettings()
        {
            if (Document == null) return;

            var gameSettings = new GameSettingsView(SpartanSurvivorsTool);
            SpartanSurvivorsToolViewModel.OpenWindowPanel(gameSettings.Guid, "Game Settings", gameSettings);
        }

        public static void OpenSpriteFactory(string filePath)
        {
            var path = Path.GetFullPath(@$"..\..\Assets\Content\{filePath}");

            var p = new Process();
            p.StartInfo.FileName = "../SpriteFactory/SpriteFactory.exe";
            p.StartInfo.Arguments = $"\"{path}\"";
            p.StartInfo.RedirectStandardOutput = false;
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.CreateNoWindow = false;
            p.Start();
        }

        public static void OpenTiled(string filePath)
        {
            var path = Path.GetFullPath(@$"..\..\Assets\Content\{filePath}");

            var p = new Process();
            p.StartInfo.FileName = "../Tiled/tiled.exe";
            p.StartInfo.Arguments = $"\"{path}\"";
            p.StartInfo.RedirectStandardOutput = false;
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.CreateNoWindow = false;
            p.Start();
        }

        public async Task<bool> ConfirmSave()
        {
            if (Document != null && !Document.IsSaved)
            {
                var messageService = DependencyResolver.Resolve<IMessageService>();
                var result = await messageService.ShowAsync("Save changes?", "Save", MessageButton.YesNoCancel, MessageImage.Question);

                switch (result)
                {
                    case MessageResult.Yes:
                        Save();
                        return true;
                    case MessageResult.Cancel:
                        return false;
                    default:
                        return true;
                }
            }
            return true;
        }

        // MRU specific
        /// <summary>
        /// Gets a command to remove the MRU item indicated via bound CommandParameter.
        /// </summary>
        public ICommand RemoveItemCommand
        {
            get
            {
                if (_RemoveItemCommand == null)
                {
                    _RemoveItemCommand = new RelayCommand<object>((p) =>
                    {
                        MRUFileList.RemoveEntry(p as IMRUEntryViewModel);
                    });
                }

                return _RemoveItemCommand;
            }
        }

        /// <summary>
        /// Gets a command to remove the pin from an MRU item indicated
        /// via bound CommandParameter.
        /// </summary>
        public ICommand PinItemCommand
        {
            get
            {
                if (_PinItemCommand == null)
                {
                    _PinItemCommand = new RelayCommand<object>((p) =>
                    {
                        MRUFileList.PinUnpinEntry(true, p as IMRUEntryViewModel);
                    }
                    , (p) =>
                    {
                        var param = (p as IMRUEntryViewModel);

                        if (param != null)
                        {
                            if (param.IsPinned == 0)
                                return true;
                        }

                        return false;
                    });
                }

                return _PinItemCommand;
            }
        }

        /// <summary>
        /// Gets a command to remove the pin from an MRU item indicated
        /// via bound CommandParameter.
        /// </summary>
        public ICommand UnPinItemCommand
        {
            get
            {
                if (_UnPinItemCommand == null)
                {
                    _UnPinItemCommand = new RelayCommand<object>((p) =>
                    {
                        MRUFileList.PinUnpinEntry(false, p as IMRUEntryViewModel);
                    }, (p) =>
                    {
                        var param = (p as IMRUEntryViewModel);

                        if (param != null)
                        {
                            if (param.IsPinned != 0)
                                return true;
                        }

                        return false;
                    });
                }

                return _UnPinItemCommand;
            }
        }

        /// <summary>
        /// Gets a command that removes all items that are older
        /// than a given <see cref="GroupType"/>.
        /// </summary>
        public ICommand RemoveItemsOlderThanThisCommand
        {
            get
            {
                if (_RemoveItemsOlderThanThisCommand == null)
                {
                    _RemoveItemsOlderThanThisCommand = new RelayCommand<object>((p) =>
                    {
                        if (p is GroupType == false)
                            return;

                        var param = (GroupType)p;

                        MRUFileList.RemoveEntryOlderThanThis(param);
                    });
                }

                return _RemoveItemsOlderThanThisCommand;
            }
        }

        public ICommand MovePinnedMruItemUPCommand
        {
            get
            {
                if (_MovePinnedMruItemUPCommand == null)
                {
                    _MovePinnedMruItemUPCommand = new RelayCommand<object>((p) =>
                    {
                        if (p is IMRUEntryViewModel == false)
                            return;

                        var param = p as IMRUEntryViewModel;

                        this.MRUFileList.MovePinnedEntry(MoveMRUItem.Up, param);
                    }, (p) =>
                    {
                        if (p is IMRUEntryViewModel == false)
                            return false;

                        if ((p as IMRUEntryViewModel).IsPinned == 0)  //Make sure it is pinned
                            return false;

                        return true;
                    });
                }

                return _MovePinnedMruItemUPCommand;
            }
        }

        public ICommand MovePinnedMruItemDownCommand
        {
            get
            {
                if (_MovePinnedMruItemDownCommand == null)
                {
                    _MovePinnedMruItemDownCommand = new RelayCommand<object>((p) =>
                    {
                        if (p is IMRUEntryViewModel == false)
                            return;

                        var param = p as IMRUEntryViewModel;

                        this.MRUFileList.MovePinnedEntry(MoveMRUItem.Down, param);
                    }, (p) =>
                    {
                        if (p is IMRUEntryViewModel == false)
                            return false;

                        if ((p as IMRUEntryViewModel).IsPinned == 0)  //Make sure it is pinned
                            return false;

                        return true;
                    });
                }

                return _MovePinnedMruItemDownCommand;
            }
        }
    }
}