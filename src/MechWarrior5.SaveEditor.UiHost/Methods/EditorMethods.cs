namespace MechWarrior5.SaveEditor.UiHost.Methods;

/// <summary>
/// Every host method of the contract. It implements the generated interface and never names a method or parameter itself,
/// so the host can't differ from the contract without failing the build (M5SE-T294).
/// </summary>
/// <remarks>
/// Take parameters apart with a <c>switch</c> that names each field, as in <c>(Index: var index, On: var on) => ...</c>.
/// The compiler refuses it when the contract renames, moves, adds or drops a field, an optional one included; reading
/// <c>parameters.Index</c> would miss an added one.
/// </remarks>
public sealed partial class EditorMethods(EditorHost editor) : IMw5SaveEditorMethods;
