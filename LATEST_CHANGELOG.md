## v2.2.3 (patch)

Changes since v2.2.2:

- Flush each temporary file to disk before moving it over the saved file (Claude)
- Fold the context-menu key, SDL GUI modifiers and browser Quote to their canonical names [patch] Three framework names for a key were missing from CanonicalizeKey, so a binding captured from one front end never matched a press from another: (Claude)
- Cover the default-directory call sites and a failed migration (Claude)
- Join default-directory paths and trace a failed legacy copy (Claude)
- Store each app's keybindings in its own default folder (Claude)

