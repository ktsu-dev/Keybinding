// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Keybinding.Test;

using System.Collections.Concurrent;
using ktsu.Keybinding.Core.Models;
using ktsu.Keybinding.Core.Services;

[TestClass]
public class RepositoryFlushTests
{
	private static readonly string[] ExpectedFiles = ["commands", "active-profile", "profiles"];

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
	public async Task EverySave_FlushesTheWholeTemporaryFileBeforeMovingIt()
	{
		JsonKeybindingRepository repository = new(_testDataDirectory);
		await repository.SaveCommandsAsync([new Command("file.save", "Save")]).ConfigureAwait(false);
		await repository.SaveActiveProfileAsync("old").ConfigureAwait(false);

		ConcurrentQueue<(string TempPath, string TempContents, string TargetContents)> flushes = new();
		void OnFlushed(string tempPath)
		{
			if (!tempPath.StartsWith(_testDataDirectory, StringComparison.Ordinal))
			{
				return;
			}

			string target = tempPath[..tempPath.LastIndexOf('.', tempPath.Length - ".tmp".Length - 1)];
			flushes.Enqueue((tempPath, File.ReadAllText(tempPath), File.Exists(target) ? File.ReadAllText(target) : string.Empty));
		}

		JsonKeybindingRepository.TemporaryFileFlushed += OnFlushed;
		try
		{
			await repository.SaveCommandsAsync([new Command("file.open", "Open")]).ConfigureAwait(false);
			await repository.SaveActiveProfileAsync("new").ConfigureAwait(false);
			await repository.SaveProfileAsync(new Profile("p", "P")).ConfigureAwait(false);
		}
		finally
		{
			JsonKeybindingRepository.TemporaryFileFlushed -= OnFlushed;
		}

		string[] names = [.. flushes.Select(f => Path.GetFileName(f.TempPath).Split('.')[0])];
		CollectionAssert.AreEqual(ExpectedFiles, names);

		foreach ((string tempPath, string tempContents, string targetContents) in flushes)
		{
			string target = tempPath[..tempPath.LastIndexOf('.', tempPath.Length - ".tmp".Length - 1)];
			Assert.AreEqual(await File.ReadAllTextAsync(target).ConfigureAwait(false), tempContents, $"{tempPath} was not complete when flushed");
			Assert.AreNotEqual(tempContents, targetContents, $"{target} was replaced before its data was flushed");
		}

		Assert.AreEqual(0, Directory.GetFiles(_testDataDirectory, "*.tmp").Length);
	}
}
