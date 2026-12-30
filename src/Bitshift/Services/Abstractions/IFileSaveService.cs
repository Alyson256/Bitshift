namespace Bitshift.Services.Abstractions
{
    public interface IFileSaveService
    {
        /// <summary>
        /// Prompts the user for a destination file path using a Save File dialog.
        /// Returns null if cancelled; never writes without explicit user selection.
        /// </summary>
        string? PickSavePath(string defaultFileName, string filter, string title);
    }
}
