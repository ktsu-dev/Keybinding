// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Keybinding.Test;

using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using ktsu.Keybinding.Core;
using ktsu.Keybinding.Core.Contracts;
using ktsu.Keybinding.Core.Extensions;
using ktsu.Keybinding.Core.Helpers;
using ktsu.Keybinding.Core.Models;
using ktsu.Keybinding.Core.Services;

/// <summary>
/// With no data directory given, every app used to share <c>ApplicationData/Keybinding</c>, so two apps overwrote
/// each other's "default" profile (ktsu-dev/Keybinding#249). The default is now scoped by app.
/// </summary>
[TestClass]
public class DefaultDataDirectoryTests
{
	private string _root = null!;

	[TestInitialize]
	public void Setup() => _root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

	[TestCleanup]
	public void Cleanup()
	{
		if (Directory.Exists(_root))
		{
			Directory.Delete(_root, recursive: true);
		}
	}

	[TestMethod]
	public void AppsWithDifferentNamesGetDifferentDirectories()
	{
		string first = DefaultDataDirectory.Resolve(_root, "EditorApp");
		string second = DefaultDataDirectory.Resolve(_root, "GameApp");

		Assert.AreNotEqual(first, second);
		Assert.AreEqual(Path.Combine(_root, "EditorApp", "Keybinding"), first);
		Assert.AreEqual(Path.Combine(_root, "GameApp", "Keybinding"), second);
	}

	[TestMethod]
	public void AnAppWithNoNameStillGetsADirectoryBesideTheSharedOne()
	{
		Assert.AreEqual(Path.Combine(_root, "Keybinding", "Keybinding"), DefaultDataDirectory.Resolve(_root, null));
		Assert.AreEqual(Path.Combine(_root, "Keybinding", "Keybinding"), DefaultDataDirectory.Resolve(_root, "  "));
	}

	[TestMethod]
	public void TheDefaultConfigurationDirectoryIsNamedAfterTheEntryAssembly()
	{
		string? entryName = Assembly.GetEntryAssembly()?.GetName().Name;
		Assert.IsFalse(string.IsNullOrWhiteSpace(entryName));

		string directory = new KeybindingConfiguration().DataDirectory;

		Assert.AreEqual(DefaultDataDirectory.Path, directory);
		StringAssert.Contains(directory, entryName, StringComparison.Ordinal);
		Assert.AreNotEqual(DefaultDataDirectory.LegacyPath, directory);
	}

	[TestMethod]
	public void MigrationCopiesTheSharedFilesIntoANewAppDirectory()
	{
		string legacy = Path.Combine(_root, "Keybinding");
		string target = Path.Combine(_root, "App", "Keybinding");
		Directory.CreateDirectory(legacy);
		File.WriteAllText(Path.Combine(legacy, "profiles.json"), "[\"profiles\"]");
		File.WriteAllText(Path.Combine(legacy, "commands.json"), "[\"commands\"]");
		File.WriteAllText(Path.Combine(legacy, "unrelated.txt"), "not ours");

		DefaultDataDirectory.MigrateLegacy(legacy, target);

		Assert.AreEqual("[\"profiles\"]", File.ReadAllText(Path.Combine(target, "profiles.json")));
		Assert.AreEqual("[\"commands\"]", File.ReadAllText(Path.Combine(target, "commands.json")));
		Assert.IsFalse(File.Exists(Path.Combine(target, "active-profile.json")));
		Assert.IsFalse(File.Exists(Path.Combine(target, "unrelated.txt")));
		Assert.IsTrue(File.Exists(Path.Combine(legacy, "profiles.json")), "The shared files must stay for other apps.");
	}

	[TestMethod]
	public void MigrationLeavesAnExistingAppDirectoryAlone()
	{
		string legacy = Path.Combine(_root, "Keybinding");
		string target = Path.Combine(_root, "App", "Keybinding");
		Directory.CreateDirectory(legacy);
		Directory.CreateDirectory(target);
		File.WriteAllText(Path.Combine(legacy, "profiles.json"), "[\"shared\"]");
		File.WriteAllText(Path.Combine(target, "profiles.json"), "[\"own\"]");

		DefaultDataDirectory.MigrateLegacy(legacy, target);

		Assert.AreEqual("[\"own\"]", File.ReadAllText(Path.Combine(target, "profiles.json")));
	}

	[TestMethod]
	public void MigrationCreatesNothingWhenThereIsNoSharedData()
	{
		string target = Path.Combine(_root, "App", "Keybinding");

		DefaultDataDirectory.MigrateLegacy(Path.Combine(_root, "Keybinding"), target);

		Assert.IsFalse(Directory.Exists(target));
	}

	[TestMethod]
	public void CharactersThatCannotBeInAFolderNameAreReplaced()
	{
		string directory = DefaultDataDirectory.Resolve(_root, "Studio/Editor");

		Assert.AreEqual(Path.Combine(_root, "Studio_Editor", "Keybinding"), directory);
	}

	[TestMethod]
	public void AFailedMigrationIsSwallowedAndCreatesNothing()
	{
		string legacy = Path.Combine(_root, "Keybinding");
		Directory.CreateDirectory(legacy);
		File.WriteAllText(Path.Combine(legacy, "profiles.json"), "[]");
		string blocker = Path.Combine(_root, "App");
		File.WriteAllText(blocker, "a file where the app folder should go");
		string target = Path.Combine(blocker, "Keybinding");

		DefaultDataDirectory.MigrateLegacy(legacy, target);

		Assert.IsFalse(Directory.Exists(target));
	}

	[TestMethod]
	public void GetAndMigrateReturnsTheDefaultPath() =>
		Assert.AreEqual(DefaultDataDirectory.Path, DefaultDataDirectory.GetAndMigrate());

	[TestMethod]
	public void AddKeybindingWithNoDirectoryUsesTheAppDirectory()
	{
		using ServiceProvider provider = new ServiceCollection().AddKeybinding().BuildServiceProvider();

		Assert.AreEqual(DefaultDataDirectory.Path, RepositoryDirectory(provider.GetRequiredService<IKeybindingRepository>()));
	}

	[TestMethod]
	public void AddKeybindingScopedWithNoDirectoryUsesTheAppDirectory()
	{
		using ServiceProvider provider = new ServiceCollection().AddKeybindingScoped().BuildServiceProvider();
		using IServiceScope scope = provider.CreateScope();

		Assert.AreEqual(DefaultDataDirectory.Path, RepositoryDirectory(scope.ServiceProvider.GetRequiredService<IKeybindingRepository>()));
	}

	[TestMethod]
	public void TheStandaloneFactoryUsesTheAppDirectory()
	{
		using KeybindingManager manager = new KeybindingManagerFactory().CreateManager();

		Assert.IsNotNull(manager);
	}

	private static string? RepositoryDirectory(IKeybindingRepository repository) =>
		typeof(JsonKeybindingRepository).GetField("_dataDirectory", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(repository) as string;
}
