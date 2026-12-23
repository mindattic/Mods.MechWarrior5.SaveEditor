using System.Windows.Data;
using System.Windows.Markup;

namespace MechWarrior5.SaveEditor.App.Localization;

/// <summary><c>{l:T key}</c>: a live-updating binding to a UI string.</summary>
[MarkupExtensionReturnType(typeof(object))]
public sealed class TExtension(string key) : MarkupExtension
{
    public string Key { get; set; } = key;

    public override object ProvideValue(IServiceProvider serviceProvider) =>
        new Binding($"[{Key}]") { Source = Loc.Instance, Mode = BindingMode.OneWay }.ProvideValue(serviceProvider);
}
