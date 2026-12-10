using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace VisibilityCtrlLib
{
    [ContentProperty(nameof(Items))]
    public class VisibilityControl : ItemsControl
    {
        public static readonly DependencyProperty IsTrueProperty =
            DependencyProperty.Register(
                nameof(IsTrue),
                typeof(bool),
                typeof(VisibilityControl),
                new PropertyMetadata(false, OnIsTrueChanged));

        private static readonly DependencyPropertyKey VisibleContentPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(VisibleContent),
                typeof(object),
                typeof(VisibilityControl),
                new PropertyMetadata(null));

        public static readonly DependencyProperty VisibleContentProperty = VisibleContentPropertyKey.DependencyProperty;

        public bool IsTrue
        {
            get => (bool)GetValue(IsTrueProperty);
            set => SetValue(IsTrueProperty, value);
        }

        public object VisibleContent => GetValue(VisibleContentProperty);

        public VisibilityControl()
        {
            ((INotifyCollectionChanged)Items).CollectionChanged += OnItemsChanged;
        }

        private static void OnIsTrueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is VisibilityControl control)
            {
                control.Evaluate();
            }
        }

        private void OnItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            Evaluate();
        }

        private void Evaluate()
        {
            if (Items.Count >= 2)
            {
                SetValue(VisibleContentPropertyKey, Items[IsTrue ? 1 : 0]);
            }
            else
            {
                SetValue(VisibleContentPropertyKey, null);
            }
        }
    }
}