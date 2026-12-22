// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Keybinding.Core.Helpers;

using System.Reflection;

/// <summary>
/// Works out where keybinding data is stored when the caller does not name a directory.
/// </summary>
/// <remarks>
/// The default used to be <c>ApplicationData/Keybinding</c> for every app, so two apps on one machine overwrote
/// each other's <c>"default"</c> profile and mixed their commands (ktsu-dev/Keybinding#249). It is now scoped by
/// the entry assembly's name: <c>ApplicationData/&lt;app&gt;/Keybinding</c>.
/// </remarks>
internal static class DefaultDataDirectory
{
	/// <summary>
	/// The folder name under the app's own folder, and the name of the folder every app shared before.
	/// </summary>
	internal const string FolderName = "Keybinding";

	/// <summary>
	/// Gets the default data directory for the running app.
	/// </summary>
	internal static string Path => Resolve(AppDataRoot, Assembly.GetEntryAssembly()?.GetName().Name);

	/// <summary>
	/// Gets the directory every app shared before the default was scoped by app.
	/// </summary>
	internal static string LegacyPath => System.IO.Path.Join(AppDataRoot, FolderName);

	private static string AppDataRoot => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

	/// <summary>
	/// Gets the default data directory for the app called <paramref name="appName"/>.
	/// </summary>
	/// <param name="appDataRoot">The per-user application data folder.</param>
	/// <param name="appName">The app's name, or <see langword="null"/> when it cannot be determined.</param>
	/// <returns><c>appDataRoot/appName/Keybinding</c>, with <see cref="FolderName"/> standing in for a missing name.</returns>
	internal static string Resolve(string appDataRoot, string? appName)
	{
		string folder = string.IsNullOrWhiteSpace(appName) ? FolderName : appName.Trim();
		foreach (char invalid in System.IO.Path.GetInvalidFileNameChars())
		{
			folder = folder.Replace(invalid, '_');
		}

		return System.IO.Path.Join(appDataRoot, folder, FolderName);
	}

	/// <summary>
	/// Gets the default data directory for the running app, first copying the files from the shared legacy
	/// directory into it if the app has no directory of its own yet, so an app that used the old default keeps
	/// its bindings.
	/// </summary>
	/// <returns>The default data directory.</returns>
	internal static string GetAndMigrate()
	{
		string directory = Path;
		MigrateLegacy(LegacyPath, directory);
		return directory;
	}

	/// <summary>
	/// Copies the keybinding files from <paramref name="legacyDirectory"/> into <paramref name="directory"/> when
	/// <paramref name="directory"/> does not exist yet. Files are copied, not moved, because other apps may still
	/// read the legacy directory. A copy that fails leaves the app starting empty, as it would have with no
	/// legacy data.
	/// </summary>
	/// <param name="legacyDirectory">The directory every app shared before.</param>
	/// <param name="directory">The app's own directory.</param>
	internal static void MigrateLegacy(string legacyDirectory, string directory)
	{
		if (Directory.Exists(directory) || !Directory.Exists(legacyDirectory))
		{
			return;
		}

		string[] fileNames = [Constants.Files.ProfilesFileName, Constants.Files.CommandsFileName, Constants.Files.ActiveProfileFileName];
		try
		{
			string[] existing = [.. fileNames.Where(name => File.Exists(System.IO.Path.Join(legacyDirectory, name)))];
			if (existing.Length == 0)
			{
				return;
			}

			Directory.CreateDirectory(directory);
			foreach (string name in existing)
			{
				File.Copy(System.IO.Path.Join(legacyDirectory, name), System.IO.Path.Join(directory, name), overwrite: false);
			}
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			// Migration is best effort: without it the app starts with no bindings, as it would with no legacy data.
			System.Diagnostics.Trace.TraceWarning($"Keybinding: could not copy legacy data from '{legacyDirectory}' to '{directory}': {ex.Message}");
		}
	}
}
