namespace OmniControl.Core.Interfaces;

/// Keeps one secret (a password) under a name, outside every OmniControl file.
public interface ICredentialStore
{
    /// Saves the secret; throws <see cref="System.ComponentModel.Win32Exception"/> with Windows' reason when it refuses.
    void Write(string target, string secret);

    /// The saved secret, or null when there is none.
    string? Read(string target);

    /// Removes the secret; a missing one is not a problem.
    void Delete(string target);
}
