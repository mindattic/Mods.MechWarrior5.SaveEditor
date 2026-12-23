namespace MechWarrior5.SaveEditor.Presentation.Services;

public enum ClansArtStatus
{
    NotStarted,
    Searching,
    Ready,
    ClansNotFound,
    OodleNotFound,
}

/// <summary>Where Clans 'Mech pictures come from, as the Clans Settings page shows and changes it.</summary>
public interface IClansArtSource
{
    /// <summary>Raised (on a worker thread) when the Clans picture search finishes.</summary>
    event EventHandler? ClansChanged;

    ClansArtStatus ClansStatus { get; }

    /// <summary>The Oodle DLL in use for Clans pictures, when one was found.</summary>
    string? OodlePath { get; }

    /// <summary>Looks for the Clans install and an Oodle DLL in the background, trying <paramref name="preferredOodle"/> first.</summary>
    Task StartClans(string? preferredOodle);
}
