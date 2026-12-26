// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Keybinding.Test;

using ktsu.Keybinding.Core.Models;
using ktsu.Keybinding.Core.Services;

/// <summary>
/// Two spellings of one data directory must share one lock, or their saves race and lose profiles
/// (ktsu-dev/Keybinding#194).
/// </summary>
[TestClass]
public class DirectoryLockSpellingTests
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
	public void TrailingSeparator_SharesTheDirectoryLock()
	{
		JsonKeybindingRepository plain = new(_testDataDirectory);
		JsonKeybindingRepository trailing = new(_testDataDirectory + Path.DirectorySeparatorChar);

		Assert.AreSame(plain.DirectoryLock, trailing.DirectoryLock);
	}

	[TestMethod]
	public void DifferentLetterCase_SharesTheDirectoryLockOnCaseInsensitiveSystems()
	{
		if (!OperatingSystem.IsWindows() && !OperatingSystem.IsMacOS())
		{
			Assert.Inconclusive("Only Windows and macOS volumes are case-insensitive by default.");
		}

		JsonKeybindingRepository original = new(_testDataDirectory);
		JsonKeybindingRepository upper = new(_testDataDirectory.ToUpperInvariant());

		Assert.AreSame(original.DirectoryLock, upper.DirectoryLock);
	}

	[TestMethod]
	public void DifferentDirectories_KeepSeparateLocks()
	{
		JsonKeybindingRepository first = new(Path.Combine(_testDataDirectory, "a"));
		JsonKeybindingRepository second = new(Path.Combine(_testDataDirectory, "b"));

		Assert.AreNotSame(first.DirectoryLock, second.DirectoryLock);
	}

	[TestMethod]
	public async Task ParallelSavesThroughBothSpellings_KeepEveryProfile()
	{
		JsonKeybindingRepository plain = new(_testDataDirectory);
		JsonKeybindingRepository trailing = new(_testDataDirectory + Path.DirectorySeparatorChar);

		const int count = 16;
		await Task.WhenAll(Enumerable.Range(0, count).Select(i =>
			Task.Run(() => (i % 2 == 0 ? plain : trailing).SaveProfileAsync(new Profile($"p{i}", $"P{i}"))))).ConfigureAwait(false);

		IReadOnlyCollection<Profile> profiles = await new JsonKeybindingRepository(_testDataDirectory).LoadAllProfilesAsync().ConfigureAwait(false);
		Assert.AreEqual(count, profiles.Count);
	}
}
