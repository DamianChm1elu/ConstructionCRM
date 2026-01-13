using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ConstructionCRM.Desktop.Views
{
    public partial class TeamEditorView : UserControl
    {
        public TeamEditorView()
        {
            InitializeComponent();
        }

        private void Control_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (!e.Handled)
            {
                e.Handled = true;
                var eventArg = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
                eventArg.RoutedEvent = UIElement.MouseWheelEvent;
                eventArg.Source = sender;
                var parent = VisualTreeHelper.GetParent((DependencyObject)sender) as UIElement;
                parent?.RaiseEvent(eventArg);
            }
        }
    }
}
