using System.Windows;
using System.Diagnostics;
using System.Windows.Data;

namespace WpfUiSeed
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // 打开绑定追踪，帮助定位 XAML 绑定问题
            PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.All;
            PresentationTraceSources.DataBindingSource.Listeners.Add(new ConsoleTraceListener());
        }
    }
}
