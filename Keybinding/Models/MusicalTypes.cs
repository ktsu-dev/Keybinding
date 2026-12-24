// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Keybinding.Core.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Represents a musical note - a single key
/// </summary>
[JsonConverter(typeof(NoteJsonConverter))]
public sealed class Note : IEquatable<Note>
{
	/// <summary>
	/// Initializes a new instance of the <see cref="Note"/> class
	/// </summary>
	/// <param name="key">The key that this note represents</param>
	/// <exception cref="ArgumentException">Thrown when key is null or whitespace, or contains whitespace, '+' or ',' other than as the single-character key "+" or ","</exception>
	[JsonConstructor]
	public Note(NoteName key)
	{
		Ensure.NotNull(key);
		if (string.IsNullOrWhiteSpace(key.ToString()))
		{
			throw new ArgumentException("Key cannot be null or whitespace", nameof(key));
		}

		string canonical = NormalizeKey(key.ToString());
		Key = canonical == key.ToString() ? key : NoteName.Create(canonical);
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Note"/> class from a string
	/// </summary>
	/// <param name="key">The key string that this note represents</param>
	/// <exception cref="ArgumentException">Thrown when key is null or whitespace, or contains whitespace, '+' or ',' other than as the single-character key "+" or ","</exception>
	public Note(string key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentException("Key cannot be null or whitespace", nameof(key));
		}

		Key = NoteName.Create(NormalizeKey(key));
	}

	/// <summary>
	/// Trims, uppercases and canonicalizes a key name. Both constructors go through this, so a note
	/// compares and hashes the same however it was built.
	/// </summary>
	/// <param name="key">A key name in any case</param>
	/// <returns>The canonical key name</returns>
	private static string NormalizeKey(string key) => CanonicalizeKey(ValidateKey(key.Trim()).ToUpperInvariant());

	/// <summary>
	/// Rejects a key that contains whitespace or a separator, such as "Page Up" or "K, Ctrl", which no key press
	/// can produce. The separator keys "+" and "," are valid on their own.
	/// </summary>
	/// <param name="key">A trimmed key name</param>
	/// <returns>The key name, unchanged</returns>
	/// <exception cref="ArgumentException">Thrown when the key contains whitespace, '+' or ','</exception>
	private static string ValidateKey(string key) =>
		key.Length > 1 && key.Any(c => char.IsWhiteSpace(c) || c is ',' or '+')
			? throw new ArgumentException($"Key \"{key}\" cannot contain whitespace, '+' or ','", nameof(key))
			: key;

	/// <summary>
	/// Maps key aliases to canonical key names, so that every way of building a note
	/// (parsing, constructing directly, or loading a stored profile) compares and hashes the same.
	/// </summary>
	/// <param name="key">An uppercase key name</param>
	/// <returns>The canonical key name</returns>
	private static string CanonicalizeKey(string key)
	{
		// Letter and main-row digit keys as UI frameworks name them: WinForms/WPF D0-D9, ImGui
		// ImGuiKey.Key0-Key9, browser KeyboardEvent.code KeyA-KeyZ and Digit0-Digit9, and Silk.NET
		// Key.Number0-Number9. Numpad keys are longer, so they stay distinct from these; see NumpadKey below.
		if (key.Length == 2 && key[0] == 'D' && key[1] is >= '0' and <= '9')
		{
			return key[1..];
		}

		if (key.Length == 4 && key.StartsWith("KEY", StringComparison.Ordinal) && key[3] is (>= 'A' and <= 'Z') or (>= '0' and <= '9'))
		{
			return key[3..];
		}

		if (((key.Length == 6 && key.StartsWith("DIGIT", StringComparison.Ordinal))
			|| (key.Length == 7 && key.StartsWith("NUMBER", StringComparison.Ordinal)))
			&& key[^1] is >= '0' and <= '9')
		{
			return key[^1..];
		}

		if (NumpadKey(key) is string numpad)
		{
			return numpad;
		}

		return key switch
		{
			// Modifiers, including the left and right variants and the names UI frameworks give them
			// (WinForms Keys.ControlKey/LMenu/LWin, WPF Key.LeftCtrl/LeftAlt/LWin, browser KeyboardEvent.code
			// ControlLeft/OSLeft, Silk.NET Key.ControlLeft/SuperLeft, ImGuiKey.LeftSuper and the ImGuiKey.ModCtrl
			// chord flags, GLFW LEFT_CONTROL)
			"CONTROL" or "CONTROLKEY" or "LCONTROLKEY" or "RCONTROLKEY" or "LEFTCTRL" or "RIGHTCTRL"
				or "LCTRL" or "RCTRL" or "LEFTCONTROL" or "RIGHTCONTROL" or "CONTROLLEFT" or "CONTROLRIGHT"
				or "LEFT_CONTROL" or "RIGHT_CONTROL" or "MODCTRL" => "CTRL",
			// The bare name "Menu" is not folded: it is Alt only in Win32/WinForms (VK_MENU, Keys.Menu), while GLFW,
			// Silk.NET, ImGui and SDL use it for the application/context-menu key. Folding it would merge that key
			// into the Alt modifier. LMenu/RMenu are unambiguous and stay Alt; a WinForms host maps Keys.Menu itself.
			"OPTION" or "LMENU" or "RMENU" or "LEFTALT" or "RIGHTALT" or "LALT" or "RALT"
				or "ALTLEFT" or "ALTRIGHT" or "LEFT_ALT" or "RIGHT_ALT" or "MODALT" => "ALT",
			"SHIFTKEY" or "LSHIFTKEY" or "RSHIFTKEY" or "LEFTSHIFT" or "RIGHTSHIFT" or "LSHIFT" or "RSHIFT"
				or "SHIFTLEFT" or "SHIFTRIGHT" or "LEFT_SHIFT" or "RIGHT_SHIFT" or "MODSHIFT" => "SHIFT",
			"WIN" or "WINDOWS" or "CMD" or "COMMAND" or "SUPER" or "LWIN" or "RWIN" or "LEFTWINDOWS" or "RIGHTWINDOWS"
				or "LEFTMETA" or "RIGHTMETA" or "METALEFT" or "METARIGHT" or "SUPERLEFT" or "SUPERRIGHT"
				or "LEFTSUPER" or "RIGHTSUPER" or "OSLEFT" or "OSRIGHT" or "LEFTCOMMAND" or "RIGHTCOMMAND"
				or "LEFT_SUPER" or "RIGHT_SUPER" or "MODSUPER"
				// SDL SDLK_LGUI/SDLK_RGUI and KMOD_GUI, siblings of the LCTRL/LALT/LSHIFT names above
				or "GUI" or "LGUI" or "RGUI" => "META",
			// The application/context-menu key (VK_APPS) as the frameworks that do not call it Menu name it:
			// WinForms Keys.Apps and WPF Key.Apps, browser KeyboardEvent.code ContextMenu, and System.ConsoleKey.Applications.
			// They fold to MENU, the GLFW, Silk.NET, ImGui and SDL name, which stays a key of its own (see above).
			"APPS" or "CONTEXTMENU" or "APPLICATIONS" => "MENU",
			// Named separators and punctuation, as written in a profile or by WinForms/WPF (Keys.Oemplus, Key.OemComma).
			// Only the main-row keys fold: numpad keys (Add, Subtract, Decimal, Multiply, Divide, NumPad0-9) fold to
			// NUMPAD<x> instead, in NumpadKey, so an app can bind them separately.
			// Windows defines these four OEM keys as the same character on every layout.
			"PLUS" or "OEMPLUS" => "+",
			"COMMA" or "OEMCOMMA" => ",",
			"MINUS" or "OEMMINUS" => "-",
			"PERIOD" or "OEMPERIOD" => ".",
			// The other OEM keys (Oem1-Oem7, OemQuestion, OemSemicolon, OemQuotes, OemOpenBrackets, OemCloseBrackets,
			// OemPipe, OemTilde) name a physical key whose character depends on the layout: Oem2 is "/" on a US
			// keyboard but "#" on a German one. They stay distinct, so a "Ctrl+/" binding does not fire on whichever
			// key happens to sit where the US "/" is. A host that wants characters should map the key press to one.
			// Framework names for special keys (WinForms/WPF Back, Prior, Next, Capital)
			"BACK" => nameof(SpecialKeys.Backspace).ToUpperInvariant(),
			"PRIOR" => nameof(SpecialKeys.PageUp).ToUpperInvariant(),
			"NEXT" => nameof(SpecialKeys.PageDown).ToUpperInvariant(),
			"CAPITAL" or "CAPS" => nameof(SpecialKeys.CapsLock).ToUpperInvariant(),
			// System.ConsoleKey.Spacebar, and WinForms Keys.Snapshot/Keys.Scroll
			"SPACEBAR" => nameof(SpecialKeys.Space).ToUpperInvariant(),
			"SNAPSHOT" => nameof(SpecialKeys.PrintScreen).ToUpperInvariant(),
			"SCROLL" => nameof(SpecialKeys.ScrollLock).ToUpperInvariant(),
			"ESC" => nameof(SpecialKeys.Escape).ToUpperInvariant(),
			"RETURN" => nameof(SpecialKeys.Enter).ToUpperInvariant(),
			"DEL" => nameof(SpecialKeys.Delete).ToUpperInvariant(),
			"INS" => nameof(SpecialKeys.Insert).ToUpperInvariant(),
			"PGUP" => nameof(SpecialKeys.PageUp).ToUpperInvariant(),
			"PGDN" => nameof(SpecialKeys.PageDown).ToUpperInvariant(),
			// GLFW's snake_case names for the multi-word keys (GLFW_KEY_PAGE_UP and so on)
			"PAGE_UP" => nameof(SpecialKeys.PageUp).ToUpperInvariant(),
			"PAGE_DOWN" => nameof(SpecialKeys.PageDown).ToUpperInvariant(),
			"CAPS_LOCK" => nameof(SpecialKeys.CapsLock).ToUpperInvariant(),
			"NUM_LOCK" => nameof(SpecialKeys.NumLock).ToUpperInvariant(),
			"SCROLL_LOCK" => nameof(SpecialKeys.ScrollLock).ToUpperInvariant(),
			"PRINT_SCREEN" => nameof(SpecialKeys.PrintScreen).ToUpperInvariant(),
			// The bracket and grave keys as GLFW (LEFT_BRACKET, GRAVE_ACCENT) and the browser (BracketLeft, Backquote)
			// name them, folded to the ImGui and Silk.NET spelling.
			"LEFT_BRACKET" or "BRACKETLEFT" => "LEFTBRACKET",
			"RIGHT_BRACKET" or "BRACKETRIGHT" => "RIGHTBRACKET",
			"GRAVE_ACCENT" or "BACKQUOTE" => "GRAVEACCENT",
			// Browser KeyboardEvent.code Quote, folded to the ImGui, Silk.NET and GLFW spelling. Both name the physical
			// key, so this is not the layout-dependent OEM case above: OemQuotes stays distinct.
			"QUOTE" => "APOSTROPHE",
			"UP" or "UPARROW" => nameof(SpecialKeys.ArrowUp).ToUpperInvariant(),
			"DOWN" or "DOWNARROW" => nameof(SpecialKeys.ArrowDown).ToUpperInvariant(),
			"LEFT" or "LEFTARROW" => nameof(SpecialKeys.ArrowLeft).ToUpperInvariant(),
			"RIGHT" or "RIGHTARROW" => nameof(SpecialKeys.ArrowRight).ToUpperInvariant(),
			_ => key
		};
	}

	/// <summary>
	/// The numpad keys other than the digits, as every framework names them after its numpad prefix.
	/// </summary>
	private static readonly string[] NumpadOperators = ["ADD", "SUBTRACT", "MULTIPLY", "DIVIDE", "DECIMAL", "ENTER", "EQUAL"];

	/// <summary>
	/// Folds each framework's name for a numpad key to one canonical NUMPAD&lt;x&gt; name, still distinct from the
	/// main-row key: WinForms/WPF NumPad1 and bare Add/Subtract/Multiply/Divide/Decimal, browser Numpad1/NumpadEnter,
	/// ImGui and Silk.NET Keypad1/KeypadAdd, and GLFW KP_1/KP_ENTER.
	/// </summary>
	/// <param name="key">An uppercase key name</param>
	/// <returns>The canonical numpad key name, or <see langword="null"/> when <paramref name="key"/> is not a numpad key</returns>
	private static string? NumpadKey(string key)
	{
		string? suffix = key switch
		{
			_ when key.StartsWith("NUMPAD", StringComparison.Ordinal) => key[6..],
			_ when key.StartsWith("KEYPAD", StringComparison.Ordinal) => key[6..],
			_ when key.StartsWith("KP_", StringComparison.Ordinal) => key[3..],
			// WinForms Keys.Add and WPF Key.Add (and so on) are the numpad keys; no framework uses these bare
			// names for a main-row key.
			_ when NumpadOperators.Contains(key) && key is not ("ENTER" or "EQUAL") => key,
			_ => null,
		};

		return suffix is not null
			&& ((suffix.Length == 1 && suffix[0] is >= '0' and <= '9') || NumpadOperators.Contains(suffix))
			? "NUMPAD" + suffix
			: null;
	}

	/// <summary>
	/// Gets the key that this note represents
	/// </summary>
	public NoteName Key { get; }

	/// <summary>
	/// Returns a string representation of the note
	/// </summary>
	/// <returns>The key name</returns>
	public override string ToString() => Key.ToString();

	/// <inheritdoc/>
	public bool Equals(Note? other) => other is not null && Key.Equals(other.Key);

	/// <inheritdoc/>
	public override bool Equals(object? obj) => obj is Note other && Equals(other);

	/// <inheritdoc/>
	public override int GetHashCode() => Key.GetHashCode();

	/// <summary>
	/// Equality operator
	/// </summary>
	public static bool operator ==(Note? left, Note? right) => (left?.Equals(right)) ?? (right is null);

	/// <summary>
	/// Inequality operator
	/// </summary>
	public static bool operator !=(Note? left, Note? right) => !(left == right);

	/// <summary>
	/// Implicitly converts a string to a Note
	/// </summary>
	/// <param name="key">The key string</param>
	/// <returns>A new Note instance</returns>
	public static implicit operator Note(string key) => new(key);

	/// <summary>
	/// Creates a Note from a string (explicit alternative to implicit operator)
	/// </summary>
	/// <param name="key">The key string</param>
	/// <returns>A new Note instance</returns>
	public static Note FromString(string key) => new(key);
}

/// <summary>
/// Represents a musical chord - a combination of notes pressed simultaneously
/// </summary>
public sealed class Chord : IEquatable<Chord>
{
	private readonly List<Note> _notes;

	/// <summary>
	/// Initializes a new instance of the <see cref="Chord"/> class
	/// </summary>
	/// <param name="notes">The notes that make up this chord</param>
	/// <exception cref="ArgumentNullException">Thrown when notes is null</exception>
	/// <exception cref="ArgumentException">Thrown when notes is empty or contains a null note</exception>
	public Chord(IEnumerable<Note> notes)
	{
		Ensure.NotNull(notes);
		List<Note> given = [.. notes];
		if (given.Any(n => n is null))
		{
			throw new ArgumentException("Chord cannot contain a null note", nameof(notes));
		}

		// Ordinal, so the stored order (which ToString, the saved file and GetHashCode rely on) is the same
		// whatever the culture of the thread that built the chord.
		_notes = [.. given.Distinct().OrderBy(n => n.Key.ToString(), StringComparer.Ordinal)];

		if (_notes.Count == 0)
		{
			throw new ArgumentException("Chord must contain at least one note", nameof(notes));
		}
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Chord"/> class with a single note
	/// </summary>
	/// <param name="note">The note</param>
	/// <exception cref="ArgumentNullException">Thrown when note is null</exception>
	public Chord(Note note)
	{
		Ensure.NotNull(note);
		_notes = [note];
	}

	// The serializer binds constructor parameters by name and exact type, so it needs a constructor that
	// takes the Notes property's own type.
	[JsonConstructor]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "Called by System.Text.Json through [JsonConstructor].")]
	private Chord(IReadOnlyList<Note>? notes) : this((IEnumerable<Note>)JsonArguments.RequireItems(notes, nameof(Chord), nameof(Notes)))
	{
	}

	/// <summary>
	/// Gets all notes in this chord
	/// </summary>
	public IReadOnlyList<Note> Notes => _notes.AsReadOnly();

	/// <summary>
	/// Returns a string representation of the chord
	/// </summary>
	/// <returns>String representation in format "Ctrl+Alt+Key" or "Note1+Note2+Note3"</returns>
	public override string ToString()
	{
		List<string> parts = [];

		// Group modifier notes and regular notes for consistent display
		List<Note> modifierNotes = [];
		List<Note> regularNotes = [];

		foreach (Note note in _notes)
		{
			if (IsModifierNote(note))
			{
				modifierNotes.Add(note);
			}
			else
			{
				regularNotes.Add(note);
			}
		}

		// Add modifiers first in a consistent order
		foreach (Note note in modifierNotes.OrderBy(n => GetModifierOrder(n.Key.ToString())))
		{
			parts.Add(FormatModifierForDisplay(note.Key.ToString()));
		}

		// Add regular notes
		foreach (Note note in regularNotes)
		{
			parts.Add(note.ToString());
		}

		return string.Join("+", parts);
	}

	/// <summary>
	/// Checks if a note represents a modifier key
	/// </summary>
	/// <param name="note">The note to check</param>
	/// <returns>True if the note is a modifier key</returns>
	/// <remarks>Notes are canonicalized on construction, so every modifier alias has already become one of these.</remarks>
	private static bool IsModifierNote(Note note) => note.Key.ToString() is "CTRL" or "ALT" or "SHIFT" or "META";

	/// <summary>
	/// Gets the display order for modifier keys
	/// </summary>
	/// <param name="modifier">The modifier key name</param>
	/// <returns>Order value for consistent display</returns>
	private static int GetModifierOrder(string modifier)
	{
		return modifier switch
		{
			"CTRL" => 1,
			"ALT" => 2,
			"SHIFT" => 3,
			"META" => 4,
			_ => 5
		};
	}

	/// <summary>
	/// Formats a modifier key for display
	/// </summary>
	/// <param name="modifier">The modifier key name</param>
	/// <returns>Formatted display name</returns>
	private static string FormatModifierForDisplay(string modifier)
	{
		return modifier switch
		{
			"CTRL" => "Ctrl",
			"ALT" => "Alt",
			"SHIFT" => "Shift",
			"META" => "Meta",
			_ => modifier
		};
	}

	/// <inheritdoc/>
	public bool Equals(Chord? other) =>
		other is not null &&
		(ReferenceEquals(this, other) ||
		 (_notes.Count == other._notes.Count &&
		  _notes.All(other._notes.Contains)));

	/// <inheritdoc/>
	public override bool Equals(object? obj) => obj is Chord other && Equals(other);

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		// _notes is already in ordinal order, so equal chords hash their notes in the same order on any thread.
		HashCode hashCode = new();
		foreach (Note note in _notes)
		{
			hashCode.Add(note);
		}
		return hashCode.ToHashCode();
	}

	/// <summary>
	/// Equality operator
	/// </summary>
	public static bool operator ==(Chord? left, Chord? right) => (left?.Equals(right)) ?? (right is null);

	/// <summary>
	/// Inequality operator
	/// </summary>
	public static bool operator !=(Chord? left, Chord? right) => !(left == right);

	/// <summary>
	/// Implicitly converts a Note to a Chord (with no modifiers)
	/// </summary>
	/// <param name="note">The note</param>
	/// <returns>A new Chord instance with no modifiers</returns>
	public static implicit operator Chord(Note note) => new(note);

	/// <summary>
	/// Creates a Chord from a Note (explicit alternative to implicit operator)
	/// </summary>
	/// <param name="note">The note</param>
	/// <returns>A new Chord instance with no modifiers</returns>
	public static Chord FromNote(Note note) => new(note);

	/// <summary>
	/// Parses a string representation into a Chord
	/// </summary>
	/// <param name="value">String in format "Ctrl+Alt+Key" or "Note1+Note2+Note3"</param>
	/// <returns>A new Chord instance</returns>
	/// <exception cref="ArgumentException">Thrown when the format is invalid</exception>
	public static Chord Parse(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Value cannot be null or whitespace", nameof(value));
		}

		string[] parts = KeyStringTokenizer.SplitChord(value);

		if (parts.Length == 0)
		{
			throw new ArgumentException("Invalid chord format", nameof(value));
		}

		// Convert all parts to Notes - modifiers and regular keys are now treated the same
		List<Note> notes = [];

		foreach (string part in parts)
		{
			// The Note constructor normalizes key aliases such as "Control" and "Esc"
			notes.Add(new Note(part));
		}

		return new Chord(notes);
	}
}

/// <summary>
/// Represents a musical phrase - a sequence of notes and/or chords
/// </summary>
public sealed class Phrase : IEquatable<Phrase>
{
	private readonly List<Chord> _sequence;

	/// <summary>
	/// Initializes a new instance of the <see cref="Phrase"/> class
	/// </summary>
	/// <param name="sequence">The sequence of chords that make up this phrase</param>
	/// <exception cref="ArgumentNullException">Thrown when sequence is null</exception>
	/// <exception cref="ArgumentException">Thrown when sequence is empty or contains a null chord</exception>
	public Phrase(IEnumerable<Chord> sequence)
	{
		Ensure.NotNull(sequence);
		_sequence = [.. sequence];
		if (_sequence.Any(c => c is null))
		{
			throw new ArgumentException("Phrase cannot contain a null chord", nameof(sequence));
		}

		if (_sequence.Count == 0)
		{
			throw new ArgumentException("Phrase must contain at least one chord", nameof(sequence));
		}
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Phrase"/> class with a single chord
	/// </summary>
	/// <param name="chord">The single chord that makes up this phrase</param>
	/// <exception cref="ArgumentNullException">Thrown when chord is null</exception>
	public Phrase(Chord chord) : this([Ensure.NotNull(chord)])
	{
	}

	// The serializer binds constructor parameters by name and exact type, so it needs a constructor that
	// takes the Sequence property's own type.
	[JsonConstructor]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "Called by System.Text.Json through [JsonConstructor].")]
	private Phrase(IReadOnlyList<Chord>? sequence) : this((IEnumerable<Chord>)JsonArguments.RequireItems(sequence, nameof(Phrase), nameof(Sequence)))
	{
	}

	/// <summary>
	/// Gets the sequence of chords in this phrase
	/// </summary>
	public IReadOnlyList<Chord> Sequence => _sequence.AsReadOnly();

	/// <summary>
	/// Gets a value indicating whether this phrase contains only a single chord
	/// </summary>
	public bool IsSingleChord => _sequence.Count == 1;

	/// <summary>
	/// Gets the length of the phrase (number of chords)
	/// </summary>
	public int Length => _sequence.Count;

	/// <summary>
	/// Returns a string representation of the phrase
	/// </summary>
	/// <returns>String representation with chords separated by ", "</returns>
	public override string ToString() => string.Join(", ", _sequence.Select(c => c.ToString()));

	/// <inheritdoc/>
	public bool Equals(Phrase? other) =>
		other is not null && _sequence.SequenceEqual(other._sequence);

	/// <inheritdoc/>
	public override bool Equals(object? obj) => obj is Phrase other && Equals(other);

	/// <inheritdoc/>
	public override int GetHashCode()
	{
		HashCode hash = new();
		foreach (Chord chord in _sequence)
		{
			hash.Add(chord);
		}
		return hash.ToHashCode();
	}

	/// <summary>
	/// Equality operator
	/// </summary>
	public static bool operator ==(Phrase? left, Phrase? right) => (left?.Equals(right)) ?? (right is null);

	/// <summary>
	/// Inequality operator
	/// </summary>
	public static bool operator !=(Phrase? left, Phrase? right) => !(left == right);

	/// <summary>
	/// Implicitly converts a Chord to a Phrase (single chord phrase)
	/// </summary>
	/// <param name="chord">The chord</param>
	/// <returns>A new Phrase instance with a single chord</returns>
	public static implicit operator Phrase(Chord chord) => new(chord);

	/// <summary>
	/// Creates a Phrase from a Chord (explicit alternative to implicit operator)
	/// </summary>
	/// <param name="chord">The chord</param>
	/// <returns>A new Phrase instance with a single chord</returns>
	public static Phrase FromChord(Chord chord) => new(chord);

	/// <summary>
	/// Parses a string representation into a Phrase
	/// </summary>
	/// <param name="value">String in format "Ctrl+R, R" or "Ctrl+C"</param>
	/// <returns>A new Phrase instance</returns>
	/// <exception cref="ArgumentException">Thrown when the format is invalid</exception>
	public static Phrase Parse(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Value cannot be null or whitespace", nameof(value));
		}

		string[] chordStrings = KeyStringTokenizer.SplitPhrase(value);

		return chordStrings.Length == 0
			? throw new ArgumentException("Invalid phrase format", nameof(value))
			: new Phrase(chordStrings.Select(Chord.Parse));
	}

	/// <summary>
	/// Creates a phrase from a sequence of chord strings
	/// </summary>
	/// <param name="chordStrings">Array of chord strings</param>
	/// <returns>A new Phrase instance</returns>
	public static Phrase FromStrings(params string[] chordStrings) =>
		new(chordStrings.Select(Chord.Parse));
}
