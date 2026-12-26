## v2.3.0 (minor)

Changes since v2.2.0:

- Save every profile change in one write of profiles.json (Claude)
- Flush each temporary file to disk before moving it over the saved file (Claude)
- Fold the context-menu key, SDL GUI modifiers and browser Quote to their canonical names [patch] Three framework names for a key were missing from CanonicalizeKey, so a binding captured from one front end never matched a press from another: (Claude)
- Cover the default-directory call sites and a failed migration (Claude)
- Join default-directory paths and trace a failed legacy copy (Claude)
- Store each app's keybindings in its own default folder (Claude)
- Fold every framework's numpad, bracket and grave key names to one canonical name [patch] (Claude)
- Merge main into fix/218-browser-silk-key-names (matt-edmondson)
- Merge main into fix/218-browser-silk-key-names (Claude)
- Merge remote-tracking branch 'origin/main' into fix/218-browser-silk-key-names (Claude)
- Fold browser and Silk.NET letter and digit key names into the plain key [patch] (Claude)

