using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace MechWarrior5.SaveEditor.Presentation.ViewModels;

/// <summary>
/// The rows of a list that pass a filter, in the list's order, for a page to show. It doesn't watch the list or
/// the filter's inputs: call <see cref="Refresh"/> after either changes. Each refresh is one change notification.
/// </summary>
public sealed class FilteredList<T> : ReadOnlyObservableCollection<T>
{
    private readonly IReadOnlyList<T> _source;
    private readonly Func<T, bool> _filter;

    public FilteredList(IReadOnlyList<T> source, Func<T, bool> filter)
        : base(new Rows())
    {
        _source = source;
        _filter = filter;
        Refresh();
    }

    public void Refresh() => ((Rows)Items).Replace(_source.Where(_filter));

    private sealed class Rows : ObservableCollection<T>
    {
        public void Replace(IEnumerable<T> rows)
        {
            CheckReentrancy();
            Items.Clear();
            foreach (var row in rows)
            {
                Items.Add(row);
            }

            OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
            OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
    }
}
