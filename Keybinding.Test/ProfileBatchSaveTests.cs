// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Keybinding.Test;

using ktsu.Keybinding.Core;
using ktsu.Keybinding.Core.Contracts;
using ktsu.Keybinding.Core.Models;
using ktsu.Keybinding.Core.Services;

/// <summary>
/// A save writes every profile change in one repository operation, rather than one read-parse-write of
/// profiles.json per profile (ktsu-dev/Keybinding#199).
/// </summary>
[TestClass]
public class ProfileBatchSaveTests
{
	private string _testDataDirectory = null!;

	[TestInitialize]
	public void Setup()
	{
		_testDataDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
		Directory.CreateDirectory(_testDataDirectory);
	}

	[TestCleanup]
	public void Cleanup()
	{
		if (Directory.Exists(_testDataDirectory))
		{
			Directory.Delete(_testDataDirectory, recursive: true);
		}
	}

	[TestMethod]
	public async Task SaveAsync_ManyProfilesAndADeletion_WritesProfilesOnce()
	{
		CountingRepository repository = new(_testDataDirectory);
		using KeybindingManager manager = new(new CommandRegistry(), new ProfileManager(), repository);
		await manager.InitializeAsync().ConfigureAwait(false);
		for (int i = 0; i < 10; i++)
		{
			manager.Profiles.CreateProfile(new Profile($"profile.{i}", $"Profile {i}"));
		}

		await manager.SaveAsync().ConfigureAwait(false);
		manager.Profiles.DeleteProfile("profile.3");
		repository.Reset();

		await manager.SaveAsync().ConfigureAwait(false);

		Assert.AreEqual(1, repository.BatchSaves, "one SaveAsync should make one batched profile save");
		Assert.AreEqual(0, repository.SingleSaves, "no profile should be saved on its own");
		Assert.AreEqual(0, repository.SingleDeletes, "no profile should be deleted on its own");

		IReadOnlyCollection<Profile> stored = await new JsonKeybindingRepository(_testDataDirectory).LoadAllProfilesAsync().ConfigureAwait(false);
		Assert.HasCount(9, stored);
		Assert.IsFalse(stored.Any(p => p.Id == "profile.3"));
	}

	[TestMethod]
	public async Task SaveProfilesAsync_UpsertsAndDeletes_InOneWrite()
	{
		JsonKeybindingRepository repository = new(_testDataDirectory);
		await repository.SaveProfilesAsync([new Profile("a", "A"), new Profile("b", "B"), new Profile("c", "C")], []).ConfigureAwait(false);

		Profile renamed = new("b", "Bee");
		renamed.SetChord("file.save", Chord.Parse("Ctrl+S"));
		await repository.SaveProfilesAsync([renamed, new Profile("d", "D")], ["a", " c "]).ConfigureAwait(false);

		IReadOnlyCollection<Profile> stored = await repository.LoadAllProfilesAsync().ConfigureAwait(false);
		Assert.AreEqual("b,d", string.Join(',', stored.Select(p => p.Id).Order(StringComparer.Ordinal)));
		Profile b = stored.Single(p => p.Id == "b");
		Assert.AreEqual("Bee", b.Name);
		Assert.AreEqual(Chord.Parse("Ctrl+S"), b.GetChord("file.save"));
	}

	[TestMethod]
	public async Task SaveProfilesAsync_AProfileBothDeletedAndSaved_IsKept()
	{
		JsonKeybindingRepository repository = new(_testDataDirectory);
		await repository.SaveProfilesAsync([new Profile("a", "A")], []).ConfigureAwait(false);

		// Deletions apply before saves, as in the interface's default implementation
		await repository.SaveProfilesAsync([new Profile("a", "A again")], ["a"]).ConfigureAwait(false);

		IReadOnlyCollection<Profile> stored = await repository.LoadAllProfilesAsync().ConfigureAwait(false);
		Assert.AreEqual("A again", stored.Single().Name);
	}

	[TestMethod]
	public async Task SaveProfilesAsync_DefaultImplementation_DeletesThenSaves()
	{
		IKeybindingRepository repository = new PerProfileRepository(_testDataDirectory);
		await repository.SaveProfilesAsync([new Profile("a", "A"), new Profile("b", "B")], []).ConfigureAwait(false);

		await repository.SaveProfilesAsync([new Profile("c", "C")], ["a"]).ConfigureAwait(false);

		IReadOnlyCollection<Profile> stored = await repository.LoadAllProfilesAsync().ConfigureAwait(false);
		Assert.AreEqual("b,c", string.Join(',', stored.Select(p => p.Id).Order(StringComparer.Ordinal)));
	}

	[TestMethod]
	public async Task SaveProfilesAsync_InvalidArguments_ThrowWithoutWriting()
	{
		JsonKeybindingRepository json = new(_testDataDirectory);
		IKeybindingRepository defaulted = new PerProfileRepository(_testDataDirectory);

		await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => json.SaveProfilesAsync(null!, [])).ConfigureAwait(false);
		await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => json.SaveProfilesAsync([], null!)).ConfigureAwait(false);
		await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => defaulted.SaveProfilesAsync(null!, [])).ConfigureAwait(false);
		await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => defaulted.SaveProfilesAsync([], null!)).ConfigureAwait(false);
		await Assert.ThrowsExactlyAsync<ArgumentException>(() => json.SaveProfilesAsync([new Profile("a", "A")], [" "])).ConfigureAwait(false);
		await Assert.ThrowsExactlyAsync<ArgumentException>(() => json.SaveProfilesAsync([null!], [])).ConfigureAwait(false);

		Assert.IsFalse(File.Exists(Path.Combine(_testDataDirectory, "profiles.json")));
	}

	// Counts the profile writes a manager makes, passing each on to a JSON repository
	private sealed class CountingRepository(string directory) : IKeybindingRepository
	{
		private readonly JsonKeybindingRepository _inner = new(directory);

		public int SingleSaves { get; private set; }
		public int SingleDeletes { get; private set; }
		public int BatchSaves { get; private set; }

		public void Reset()
		{
			SingleSaves = 0;
			SingleDeletes = 0;
			BatchSaves = 0;
		}

		public Task SaveProfileAsync(Profile profile)
		{
			SingleSaves++;
			return _inner.SaveProfileAsync(profile);
		}

		public Task DeleteProfileAsync(string profileId)
		{
			SingleDeletes++;
			return _inner.DeleteProfileAsync(profileId);
		}

		public Task SaveProfilesAsync(IEnumerable<Profile> profiles, IEnumerable<string> deletedProfileIds)
		{
			BatchSaves++;
			return _inner.SaveProfilesAsync(profiles, deletedProfileIds);
		}

		public Task<Profile?> LoadProfileAsync(string profileId) => _inner.LoadProfileAsync(profileId);
		public Task<IReadOnlyCollection<Profile>> LoadAllProfilesAsync() => _inner.LoadAllProfilesAsync();
		public Task SaveCommandsAsync(IEnumerable<Command> commands) => _inner.SaveCommandsAsync(commands);
		public Task<IReadOnlyCollection<Command>> LoadCommandsAsync() => _inner.LoadCommandsAsync();
		public Task<IReadOnlyCollection<Command>> UpdateCommandsAsync(Func<IReadOnlyCollection<Command>, IEnumerable<Command>> update) => _inner.UpdateCommandsAsync(update);
		public Task SaveActiveProfileAsync(string? profileId) => _inner.SaveActiveProfileAsync(profileId);
		public Task<string?> LoadActiveProfileAsync() => _inner.LoadActiveProfileAsync();
		public Task<bool> IsInitializedAsync() => _inner.IsInitializedAsync();
		public Task InitializeAsync() => _inner.InitializeAsync();
	}

	// Leaves SaveProfilesAsync to the interface's default, as a repository written before it existed does
	private sealed class PerProfileRepository(string directory) : IKeybindingRepository
	{
		private readonly JsonKeybindingRepository _inner = new(directory);

		public Task SaveProfileAsync(Profile profile) => _inner.SaveProfileAsync(profile);
		public Task<Profile?> LoadProfileAsync(string profileId) => _inner.LoadProfileAsync(profileId);
		public Task<IReadOnlyCollection<Profile>> LoadAllProfilesAsync() => _inner.LoadAllProfilesAsync();
		public Task DeleteProfileAsync(string profileId) => _inner.DeleteProfileAsync(profileId);
		public Task SaveCommandsAsync(IEnumerable<Command> commands) => _inner.SaveCommandsAsync(commands);
		public Task<IReadOnlyCollection<Command>> LoadCommandsAsync() => _inner.LoadCommandsAsync();
		public Task SaveActiveProfileAsync(string? profileId) => _inner.SaveActiveProfileAsync(profileId);
		public Task<string?> LoadActiveProfileAsync() => _inner.LoadActiveProfileAsync();
		public Task<bool> IsInitializedAsync() => _inner.IsInitializedAsync();
		public Task InitializeAsync() => _inner.InitializeAsync();
	}
}
