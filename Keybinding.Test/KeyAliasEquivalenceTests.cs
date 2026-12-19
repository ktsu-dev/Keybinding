// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Keybinding.Test;

using ktsu.Keybinding.Core.Models;

[TestClass]
public class KeyAliasEquivalenceTests
{
	[TestMethod]
	[DataRow("Ctrl+Plus", "Ctrl++")]
	[DataRow("Ctrl+OemPlus", "Ctrl++")]
	[DataRow("Ctrl+Comma", "Ctrl+,")]
	[DataRow("Ctrl+OemComma", "Ctrl+,")]
	[DataRow("Ctrl+Minus", "Ctrl+-")]
	[DataRow("Ctrl+OemMinus", "Ctrl+-")]
	[DataRow("Ctrl+Period", "Ctrl+.")]
	[DataRow("Ctrl+OemPeriod", "Ctrl+.")]
	[DataRow("Back", "Backspace")]
	[DataRow("Prior", "PageUp")]
	[DataRow("Next", "PageDown")]
	[DataRow("Capital", "CapsLock")]
	[DataRow("Ctrl+Spacebar", "Ctrl+Space")]
	[DataRow("Snapshot", "PrintScreen")]
	[DataRow("Scroll", "ScrollLock")]
	[DataRow("LWin+A", "Meta+A")]
	[DataRow("RWin+A", "Meta+A")]
	[DataRow("LeftWindows+A", "Meta+A")]
	[DataRow("RightWindows+A", "Meta+A")]
	[DataRow("LControlKey+A", "Ctrl+A")]
	[DataRow("RControlKey+A", "Ctrl+A")]
	[DataRow("ControlKey+A", "Ctrl+A")]
	[DataRow("LeftCtrl+A", "Ctrl+A")]
	[DataRow("RightCtrl+A", "Ctrl+A")]
	[DataRow("LShiftKey+A", "Shift+A")]
	[DataRow("RShiftKey+A", "Shift+A")]
	[DataRow("ShiftKey+A", "Shift+A")]
	[DataRow("LeftShift+A", "Shift+A")]
	[DataRow("RightShift+A", "Shift+A")]
	[DataRow("LMenu+A", "Alt+A")]
	[DataRow("RMenu+A", "Alt+A")]
	[DataRow("LeftAlt+A", "Alt+A")]
	[DataRow("RightAlt+A", "Alt+A")]
	// Browser KeyboardEvent.code, Silk.NET Key, ImGuiKey, GLFW and macOS spellings (ktsu-dev/Keybinding#205)
	[DataRow("ControlLeft+C", "Ctrl+C")]
	[DataRow("ControlRight+C", "Ctrl+C")]
	[DataRow("ShiftLeft+C", "Shift+C")]
	[DataRow("ShiftRight+C", "Shift+C")]
	[DataRow("AltLeft+C", "Alt+C")]
	[DataRow("AltRight+C", "Alt+C")]
	[DataRow("MetaLeft+C", "Meta+C")]
	[DataRow("MetaRight+C", "Meta+C")]
	[DataRow("SuperLeft+C", "Meta+C")]
	[DataRow("SuperRight+C", "Meta+C")]
	[DataRow("LeftSuper+C", "Meta+C")]
	[DataRow("RightSuper+C", "Meta+C")]
	[DataRow("OSLeft+C", "Meta+C")]
	[DataRow("OSRight+C", "Meta+C")]
	[DataRow("LeftCommand+C", "Meta+C")]
	[DataRow("RightCommand+C", "Meta+C")]
	[DataRow("LEFT_CONTROL+C", "Ctrl+C")]
	[DataRow("RIGHT_CONTROL+C", "Ctrl+C")]
	[DataRow("LEFT_SHIFT+C", "Shift+C")]
	[DataRow("RIGHT_SHIFT+C", "Shift+C")]
	[DataRow("LEFT_ALT+C", "Alt+C")]
	[DataRow("RIGHT_ALT+C", "Alt+C")]
	[DataRow("LEFT_SUPER+C", "Meta+C")]
	[DataRow("RIGHT_SUPER+C", "Meta+C")]
	// ImGuiKey main-row digits and chord flags, and GLFW's multi-word key names (ktsu-dev/Keybinding#224)
	[DataRow("LeftCtrl+Key1", "Ctrl+1")]
	[DataRow("Key0", "0")]
	[DataRow("Key9", "D9")]
	[DataRow("ModCtrl+S", "Ctrl+S")]
	[DataRow("ModShift+ModAlt+S", "Shift+Alt+S")]
	[DataRow("ModSuper+S", "Meta+S")]
	[DataRow("LEFT_CONTROL+PAGE_UP", "Ctrl+PageUp")]
	[DataRow("PAGE_DOWN", "PageDown")]
	[DataRow("CAPS_LOCK", "CapsLock")]
	[DataRow("NUM_LOCK", "NumLock")]
	[DataRow("SCROLL_LOCK", "ScrollLock")]
	[DataRow("PRINT_SCREEN", "PrintScreen")]
	// Numpad, bracket and grave keys across ImGui/Silk.NET, GLFW, WinForms/WPF and the browser (ktsu-dev/Keybinding#244)
	[DataRow("LeftCtrl+Keypad1", "Ctrl+NumPad1")]
	[DataRow("LEFT_CONTROL+KP_1", "Ctrl+NumPad1")]
	[DataRow("Ctrl+Numpad1", "Ctrl+NumPad1")]
	[DataRow("KP_0", "NumPad0")]
	[DataRow("Keypad9", "NumPad9")]
	[DataRow("LeftCtrl+KeypadAdd", "Ctrl+Add")]
	[DataRow("KP_ADD", "Add")]
	[DataRow("NumpadAdd", "Add")]
	[DataRow("KeypadSubtract", "Subtract")]
	[DataRow("KP_SUBTRACT", "NumpadSubtract")]
	[DataRow("KeypadMultiply", "Multiply")]
	[DataRow("KP_MULTIPLY", "NumpadMultiply")]
	[DataRow("KeypadDivide", "Divide")]
	[DataRow("KP_DIVIDE", "NumpadDivide")]
	[DataRow("KeypadDecimal", "Decimal")]
	[DataRow("KP_DECIMAL", "NumpadDecimal")]
	[DataRow("LEFT_CONTROL+KP_ENTER", "Ctrl+KeypadEnter")]
	[DataRow("NumpadEnter", "KeypadEnter")]
	[DataRow("KP_EQUAL", "KeypadEqual")]
	[DataRow("NumpadEqual", "KeypadEqual")]
	[DataRow("LEFT_CONTROL+LEFT_BRACKET", "Ctrl+LeftBracket")]
	[DataRow("BracketLeft", "LeftBracket")]
	[DataRow("RIGHT_BRACKET", "RightBracket")]
	[DataRow("BracketRight", "RightBracket")]
	[DataRow("LEFT_CONTROL+GRAVE_ACCENT", "Ctrl+GraveAccent")]
	[DataRow("Backquote", "GraveAccent")]
	// SDL, Unity KeyCode and WinUI VirtualKey aliases (ktsu-dev/Keybinding#261)
	[DataRow("LCtrl+KP_PLUS", "Ctrl+KP_ADD")]
	[DataRow("LCtrl+KP_MINUS", "Ctrl+KP_SUBTRACT")]
	[DataRow("LCtrl+KP_PERIOD", "Ctrl+KP_DECIMAL")]
	[DataRow("LCtrl+KP_EQUALS", "Ctrl+KP_EQUAL")]
	[DataRow("LCtrl+EQUALS", "Ctrl+Equal")]
	[DataRow("NUMLOCKCLEAR", "NumLock")]
	[DataRow("LeftControl+KeypadPlus", "Ctrl+KeypadAdd")]
	[DataRow("KeypadMinus", "Subtract")]
	[DataRow("KeypadPeriod", "Decimal")]
	[DataRow("KeypadEquals", "KeypadEqual")]
	[DataRow("LeftControl+Alpha1", "Ctrl+D1")]
	[DataRow("Alpha0", "0")]
	[DataRow("Alpha9", "9")]
	[DataRow("LeftMenu+S", "Alt+S")]
	[DataRow("RightMenu+S", "Alt+S")]
	[DataRow("Control+NumberPad1", "Ctrl+NumPad1")]
	[DataRow("NumberPad0", "NumPad0")]
	[DataRow("NumberPad9", "NumPad9")]
	[DataRow("CapitalLock", "CapsLock")]
	[DataRow("NumberKeyLock", "NumLock")]
	public void Alias_EqualsAndHashesLikeItsCanonicalForm(string alias, string canonical)
	{
		Chord fromAlias = Chord.Parse(alias);
		Chord fromCanonical = Chord.Parse(canonical);

		Assert.AreEqual(fromCanonical, fromAlias);
		Assert.AreEqual(fromCanonical.GetHashCode(), fromAlias.GetHashCode());
		Assert.AreEqual(fromCanonical.ToString(), fromAlias.ToString());
	}

	[TestMethod]
	[DataRow("LWin+A", "Meta+A")]
	[DataRow("A+LeftCtrl+RightShift", "Ctrl+Shift+A")]
	[DataRow("RMenu+LWin+LControlKey+X", "Ctrl+Alt+Meta+X")]
	[DataRow("C+ControlLeft", "Ctrl+C")]
	[DataRow("C+SuperLeft+ShiftRight", "Shift+Meta+C")]
	[DataRow("X+LEFT_SUPER+LEFT_ALT+LEFT_CONTROL", "Ctrl+Alt+Meta+X")]
	[DataRow("S+ModSuper+ModShift+ModCtrl", "Ctrl+Shift+Meta+S")]
	[DataRow("LeftMenu+S", "Alt+S")]
	[DataRow("RightMenu+S", "Alt+S")]
	public void LeftAndRightModifiers_SortAndDisplayAsModifiers(string value, string expected) =>
		Assert.AreEqual(expected, Chord.Parse(value).ToString());

	[TestMethod]
	[DataRow("Ctrl+Add", "Ctrl++")]
	[DataRow("Ctrl+Subtract", "Ctrl+-")]
	[DataRow("Ctrl+Decimal", "Ctrl+.")]
	[DataRow("Ctrl+Multiply", "Ctrl+*")]
	[DataRow("Ctrl+Divide", "Ctrl+/")]
	[DataRow("Ctrl+NumPad1", "Ctrl+1")]
	[DataRow("Ctrl+Keypad1", "Ctrl+1")]
	[DataRow("Ctrl+KeypadAdd", "Ctrl++")]
	[DataRow("Ctrl+KP_1", "Ctrl+1")]
	[DataRow("Ctrl+KP_1", "Ctrl+D1")]
	[DataRow("Ctrl+NumPad1", "Ctrl+Key1")]
	[DataRow("Ctrl+KP_ADD", "Ctrl++")]
	[DataRow("Ctrl+KP_SUBTRACT", "Ctrl+-")]
	[DataRow("Ctrl+KP_ENTER", "Ctrl+Enter")]
	[DataRow("Ctrl+KeypadEnter", "Ctrl+Return")]
	[DataRow("Ctrl+KP_EQUAL", "Ctrl+=")]
	[DataRow("Ctrl+KP_PLUS", "Ctrl++")]
	[DataRow("Ctrl+KeypadPlus", "Ctrl++")]
	[DataRow("Ctrl+NumberPad1", "Ctrl+1")]
	public void NumpadKey_StaysDistinctFromTheMainRowKey(string numpad, string mainRow)
	{
		Chord fromNumpad = Chord.Parse(numpad);
		Chord fromMainRow = Chord.Parse(mainRow);

		Assert.AreNotEqual(fromMainRow, fromNumpad);
		Assert.AreNotEqual(fromMainRow.ToString(), fromNumpad.ToString());
	}

	/// <summary>
	/// These OEM keys name a physical key whose character depends on the keyboard layout, so they do not fold
	/// to the character the key produces on a US layout (ktsu-dev/Keybinding#198).
	/// </summary>
	[TestMethod]
	[DataRow("Ctrl+OemQuestion", "Ctrl+/")]
	[DataRow("Ctrl+Oem2", "Ctrl+/")]
	[DataRow("Ctrl+OemSemicolon", "Ctrl+;")]
	[DataRow("Ctrl+Oem1", "Ctrl+;")]
	[DataRow("Ctrl+OemQuotes", "Ctrl+'")]
	[DataRow("Ctrl+Oem7", "Ctrl+'")]
	[DataRow("Ctrl+OemOpenBrackets", "Ctrl+[")]
	[DataRow("Ctrl+Oem4", "Ctrl+[")]
	[DataRow("Ctrl+OemCloseBrackets", "Ctrl+]")]
	[DataRow("Ctrl+Oem6", "Ctrl+]")]
	[DataRow("Ctrl+OemPipe", "Ctrl+\\")]
	[DataRow("Ctrl+Oem5", "Ctrl+\\")]
	[DataRow("Ctrl+Oemtilde", "Ctrl+`")]
	[DataRow("Ctrl+Oem3", "Ctrl+`")]
	public void LayoutDependentOemKey_StaysDistinctFromItsUsLayoutCharacter(string oem, string usCharacter)
	{
		Chord fromOem = Chord.Parse(oem);
		Chord fromCharacter = Chord.Parse(usCharacter);

		Assert.AreNotEqual(fromCharacter, fromOem);
		Assert.AreNotEqual(fromCharacter.ToString(), fromOem.ToString());
	}

	[TestMethod]
	public void NamedSeparator_ConstructedDirectly_MatchesTheSymbol()
	{
		Assert.AreEqual(new Note("+"), new Note("Plus"));
		Assert.AreEqual(new Note(","), new Note("comma"));
	}
}
