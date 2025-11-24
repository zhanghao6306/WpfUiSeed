using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Input;
using WpfUiSeed.Commands;
using WpfUiSeed.Models;

namespace WpfUiSeed.ViewModels
{
    public enum TaskFilter { All, Active, Completed }

    public class TaskListViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TaskItem> Items { get; } = new();

        private readonly CollectionViewSource _viewSource;
        public ICollectionView View => _viewSource.View;

        private TaskFilter _filter = TaskFilter.All;
        public TaskFilter Filter
        {
            get => _filter;
            set { if (_filter != value) { _filter = value; OnPropertyChanged(); _viewSource.View.Refresh(); OnPropertyChanged(nameof(Stats)); } }
        }

        private string _newTitle = string.Empty;
        public string NewTitle
        {
            get => _newTitle;
            set { _newTitle = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ToggleFilterCommand { get; }

        public string Stats => $"共 {Items.Count} 条，已完成 {Items.Count(i => i.IsCompleted)} 条";

        public TaskListViewModel()
        {
            // 初始数据
            Items.Add(new TaskItem { Title = "示例：学习 MVVM" });
            Items.Add(new TaskItem { Title = "示例：完成一个小功能" });

            _viewSource = new CollectionViewSource { Source = Items };
            _viewSource.Filter += (_, e) =>
            {
                if (e.Item is not TaskItem t) { e.Accepted = false; return; }
                e.Accepted = Filter switch
                {
                    TaskFilter.Active => !t.IsCompleted,
                    TaskFilter.Completed => t.IsCompleted,
                    _ => true
                };
            };
            _viewSource.View.CurrentChanged += (_, __) => OnPropertyChanged(nameof(Stats));

            // 订阅任务属性改变事件，以便更新统计信息
            Items.CollectionChanged += (_, e) =>
            {
                if (e.NewItems != null)
                {
                    foreach (TaskItem item in e.NewItems)
                    {
                        item.PropertyChanged += TaskItem_PropertyChanged;
                    }
                }
                if (e.OldItems != null)
                {
                    foreach (TaskItem item in e.OldItems)
                    {
                        item.PropertyChanged -= TaskItem_PropertyChanged;
                    }
                }
                OnPropertyChanged(nameof(Stats));
            };

            AddCommand = new RelayCommand(_ =>
            {
                var title = (NewTitle ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(title)) return;
                Items.Add(new TaskItem { Title = title, IsCompleted = false });
                NewTitle = string.Empty;
                _viewSource.View.Refresh();
                OnPropertyChanged(nameof(Stats));
            });

            DeleteCommand = new RelayCommand(param =>
            {
                if (param is TaskItem t && Items.Contains(t))
                {
                    Items.Remove(t);
                    _viewSource.View.Refresh();
                    OnPropertyChanged(nameof(Stats));
                }
            });

            ToggleFilterCommand = new RelayCommand(param =>
            {
                if (param is string s && System.Enum.TryParse<TaskFilter>(s, out var f))
                {
                    Filter = f;
                }
            });
        }

        private void TaskItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsCompleted))
            {
                OnPropertyChanged(nameof(Stats));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
