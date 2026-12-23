namespace MechWarrior5.SaveEditor.Presentation.Services;

/// <summary>What the Mechs page needs from the shell that shows it.</summary>
public interface IMechsHost
{
    /// <summary>The remembered "Owned DLC only" filter; setting it saves the settings.</summary>
    bool OwnedDlcOnly { get; set; }

    void ShowToast(string message);
}
