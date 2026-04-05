using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for Sortable.xaml
    /// </summary>
    public partial class Sortable : UserControl
    {
        public Sortable()
        {
            InitializeComponent();
            ((INotifyCollectionChanged)rightListBox.Items).CollectionChanged += RightListBox_ListView_CollectionChanged;
        }

        private string _leftLabel;
        public string LeftLabel
        {
            get => _leftLabel;
            set
            {
                _leftLabel = value;
                leftLabel.Text = _leftLabel;
            }
        }

        private string _rightLabel;
        public string RightLabel
        {
            get => _rightLabel;
            set
            {
                _rightLabel = value;
                rightLabel.Text = _rightLabel;
            }
        }

        public static DependencyProperty EntryItemsSourceProperty = DependencyProperty.Register("EntryItemsSource", typeof(IEnumerable), typeof(Sortable), new PropertyMetadata(null));

        public static DependencyProperty EntryItemsSourceFilteredProperty = DependencyProperty.Register("EntryItemsSourceFiltered", typeof(IEnumerable), typeof(Sortable), new FrameworkPropertyMetadata
        {
            BindsTwoWayByDefault = true,
            DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });

        public static DependencyProperty OutputItemsSourceProperty = DependencyProperty.Register("OutputItemsSource", typeof(IEnumerable), typeof(Sortable), new PropertyMetadata(null));

        public IEnumerable EntryItemsSource
        {
            get => (IEnumerable)GetValue(EntryItemsSourceProperty);
            set => SetValue(EntryItemsSourceProperty, value);
        }

        private IEnumerable _entryItemsSourceFiltered;
        public IEnumerable EntryItemsSourceFiltered
        {
            get => _entryItemsSourceFiltered;
            set
            {
                _entryItemsSourceFiltered = value;
                SetValue(EntryItemsSourceFilteredProperty, value);
            }
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.Property == EntryItemsSourceProperty)
            {
                RefreshFilter();
            }
        }

        private void RightListBox_ListView_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshFilter();
        }

        private void RefreshFilter()
        {
            if (EntryItemsSource is IList entryIList)
            {
                var entryList = entryIList.Cast<object>().ToList();

                if (OutputItemsSource is IList outputIList)
                {
                    var outputList = outputIList.Cast<object>().ToList();

                    // Update
                    entryList = entryList.Except<object>(outputList).ToList();
                }

                EntryItemsSourceFiltered = entryList;
            }
        }

        public IEnumerable OutputItemsSource
        {
            get => (IEnumerable)GetValue(OutputItemsSourceProperty);
            set => SetValue(OutputItemsSourceProperty, value);
        }

        private object _rightListSelection = null;

        private void RightListBox_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var listBox = (ListBox)sender;
            _rightListSelection = listBox.SelectedItem;
        }

        private void RightListBox_Remove(object sender, RoutedEventArgs e)
        {
            if (_rightListSelection != null)
            {
                if (OutputItemsSource is IList observable)
                {
                    observable.Remove(_rightListSelection);
                }
            }
        }
    }
}
