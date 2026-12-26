// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Keybinding.Core.Contracts;

using ktsu.Keybinding.Core.Models;

/// <summary>
/// Contract for persisting keybinding data
/// </summary>
public interface IKeybindingRepository
{
	/// <summary>
	/// Saves a profile to persistent storage
	/// </summary>
	/// <param name="profile">The profile to save</param>
	/// <returns>Task representing the async operation</returns>
	public Task SaveProfileAsync(Profile profile);

	/// <summary>
	/// Loads a profile from persistent storage
	/// </summary>
	/// <param name="profileId">The profile ID to load</param>
	/// <returns>The loaded profile, or null if not found</returns>
	public Task<Profile?> LoadProfileAsync(string profileId);

	/// <summary>
	/// Loads all profiles from persistent storage
	/// </summary>
	/// <returns>Collection of all loaded profiles</returns>
	public Task<IReadOnlyCollection<Profile>> LoadAllProfilesAsync();

	/// <summary>
	/// Deletes a profile from persistent storage
	/// </summary>
	/// <param name="profileId">The profile ID to delete</param>
	/// <returns>Task representing the async operation</returns>
	public Task DeleteProfileAsync(string profileId);

	/// <summary>
	/// Deletes some stored profiles and saves others, as one operation
	/// </summary>
	/// <param name="profiles">The profiles to save, each replacing a stored profile with the same ID</param>
	/// <param name="deletedProfileIds">The IDs of the stored profiles to delete</param>
	/// <returns>Task representing the async operation</returns>
	/// <remarks>
	/// The default implementation deletes and then saves one profile at a time, so a crash part-way through leaves
	/// some changes applied and others not. A repository that stores every profile together should override it to
	/// apply all of them in one write.
	/// </remarks>
	public async Task SaveProfilesAsync(IEnumerable<Profile> profiles, IEnumerable<string> deletedProfileIds)
	{
		Ensure.NotNull(profiles);
		Ensure.NotNull(deletedProfileIds);

		List<Profile> profilesToSave = [.. profiles];
		foreach (string profileId in deletedProfileIds)
		{
			await DeleteProfileAsync(profileId).ConfigureAwait(false);
		}

		foreach (Profile profile in profilesToSave)
		{
			await SaveProfileAsync(profile).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Saves commands to persistent storage
	/// </summary>
	/// <param name="commands">The commands to save</param>
	/// <returns>Task representing the async operation</returns>
	public Task SaveCommandsAsync(IEnumerable<Command> commands);

	/// <summary>
	/// Loads all commands from persistent storage
	/// </summary>
	/// <returns>Collection of all loaded commands</returns>
	public Task<IReadOnlyCollection<Command>> LoadCommandsAsync();

	/// <summary>
	/// Replaces the stored commands with ones computed from them, as one operation
	/// </summary>
	/// <param name="update">Computes the commands to store from the ones stored now</param>
	/// <returns>The commands that were stored</returns>
	/// <remarks>
	/// The default implementation loads and then saves, so a save by someone else can land between the two and be
	/// overwritten. A repository that can be shared should override it to hold its lock across both.
	/// </remarks>
	public async Task<IReadOnlyCollection<Command>> UpdateCommandsAsync(Func<IReadOnlyCollection<Command>, IEnumerable<Command>> update)
	{
		Ensure.NotNull(update);

		IReadOnlyCollection<Command> storedCommands = await LoadCommandsAsync().ConfigureAwait(false);
		List<Command> commands = [.. update(storedCommands)];
		await SaveCommandsAsync(commands).ConfigureAwait(false);
		return commands.AsReadOnly();
	}

	/// <summary>
	/// Saves the active profile ID to persistent storage
	/// </summary>
	/// <param name="profileId">The active profile ID, or null if no profile is active</param>
	/// <returns>Task representing the async operation</returns>
	public Task SaveActiveProfileAsync(string? profileId);

	/// <summary>
	/// Loads the active profile ID from persistent storage
	/// </summary>
	/// <returns>The active profile ID, or null if no profile is active</returns>
	public Task<string?> LoadActiveProfileAsync();

	/// <summary>
	/// Checks if the repository has been initialized
	/// </summary>
	/// <returns>True if initialized, false otherwise</returns>
	public Task<bool> IsInitializedAsync();

	/// <summary>
	/// Initializes the repository (creates necessary files/directories)
	/// </summary>
	/// <returns>Task representing the async operation</returns>
	public Task InitializeAsync();
}
