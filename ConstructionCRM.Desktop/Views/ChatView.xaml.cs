using System.Windows;
using System.Windows.Controls;

namespace ConstructionCRM.Desktop.Views
{
    public partial class ChatView : UserControl
    {
        public ChatView()
        {
            InitializeComponent();
            this.DataContextChanged += ChatView_DataContextChanged;
        }

        private void ChatView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is ConstructionCRM.Desktop.ViewModels.ChatViewModel vm)
            {
                // Subscribe to Messages collection changes
                vm.Messages.CollectionChanged += Messages_CollectionChanged;
            }
            if (e.OldValue is ConstructionCRM.Desktop.ViewModels.ChatViewModel oldVm)
            {
                oldVm.Messages.CollectionChanged -= Messages_CollectionChanged;
            }
        }

        private void Messages_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
           if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
           {
               if (e.NewItems != null && e.NewItems.Count > 0)
               {
                   var newItem = e.NewItems[e.NewItems.Count - 1];
                   MessagesList.ScrollIntoView(newItem);
               }
           }
        }
    }
}
