using System.Globalization;
using System.Runtime.CompilerServices;

namespace MechWarrior5.SaveEditor.UiHost;

/// <summary>
/// Names the rows of a list on the wire. An id belongs to one row object, so one from a list that has since been rebuilt
/// matches nothing instead of the row that took its place.
/// </summary>
public static class RowIds
{
    private static readonly ConditionalWeakTable<object, string> Ids = [];
    private static int _last;

    public static string Of(object row) =>
        Ids.GetValue(row, _ => "r" + Interlocked.Increment(ref _last).ToString(CultureInfo.InvariantCulture));

    public static T Find<T>(IEnumerable<T> rows, string id)
        where T : class =>
        rows.FirstOrDefault(r => Of(r) == id) ?? throw Gone();

    /// <summary>Ticks or unticks rows of <paramref name="shown"/>; none change when any id is unknown.</summary>
    public static void Tick(IEnumerable<SelectableItem> shown, IReadOnlyCollection<string> ids, bool on)
    {
        var wanted = ids.ToHashSet(StringComparer.Ordinal);
        var rows = shown.Where(r => wanted.Contains(Of(r))).ToList();
        if (rows.Count != wanted.Count)
        {
            throw Gone();
        }

        foreach (var row in rows)
        {
            row.IsChecked = on;
        }
    }

    /// <summary>The item at a place in a list that never reorders, such as a pilot's skills.</summary>
    public static T At<T>(IReadOnlyList<T> rows, int index) => index >= 0 && index < rows.Count ? rows[index] : throw Gone();

    /// <summary>The choice or row that <paramref name="match"/> picks, or a "not found" error.</summary>
    public static T Pick<T>(IEnumerable<T> rows, Func<T, bool> match)
        where T : class =>
        rows.FirstOrDefault(match) ?? throw Gone();

    private static HostMethodException Gone() => new(JsonRpcErrorCodes.NotFound, "That row is no longer in the list.");
}
