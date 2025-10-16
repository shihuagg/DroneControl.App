using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace DroneControl.App.Base
{
    public class AutoScrollBehavior:Behavior<System.Windows.Controls.ListBox>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.Loaded += OnLoaded;

            // 获取绑定的 ObservableCollection
            var observableCollection = AssociatedObject.ItemsSource as ObservableCollection<string>;
            if (observableCollection != null)
            {
                observableCollection.CollectionChanged += OnCollectionChanged;
            }
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.Loaded -= OnLoaded;

            // 移除事件监听
            var observableCollection = AssociatedObject.ItemsSource as ObservableCollection<string>;
            if (observableCollection != null)
            {
                observableCollection.CollectionChanged -= OnCollectionChanged;
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // 确保在加载时滚动到最底部
            if (AssociatedObject.Items.Count > 0)
            {
                AssociatedObject.Dispatcher.Invoke(() =>
                {
                    AssociatedObject.ScrollIntoView(AssociatedObject.Items[AssociatedObject.Items.Count - 1]);
                });
            }
        }

        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // 每次集合更新时滚动到最底部
            if (AssociatedObject.Items.Count > 0)
            {
                AssociatedObject.Dispatcher.Invoke(() =>
                {
                    AssociatedObject.ScrollIntoView(AssociatedObject.Items[AssociatedObject.Items.Count - 1]);
                });
            }
        }
    }
}
