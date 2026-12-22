## Note on AI assistance
Parts of this mod were developed with the help of AI (Claude by Anthropic). All changes are reviewed and tested in the game by the author before a release.

# Chirper & UI Restrictions (Cities: Skylines II)

Hide the Chirper, stop new chirps or delete them all. The event journal, followed citizens, advisor and radio buttons can be hidden too. Options page only, applies to all cities and works at once. Ticked means as in the game.

Download: [Paradox Mods](https://mods.paradoxplaza.com/mods/173485/Windows)

## Chirper

- **Show Chirper**: not ticked hides the Chirper button, its popups and its panel. Chirps keep coming in.
- **Chirper popups**: the game's own option from Options > Interface, shown here too and kept in step both ways.
- **New chirps**: not ticked stops all new chirps, also those of followed citizens (the game's chirp queue is emptied before chirps are created).
- **Delete all chirps**: deletes all chirps of the loaded city, also from the life path of followed citizens.

## Other controls

- **Show event journal**: not ticked hides the button. The game keeps writing the journal.
- **Clear event journal**: deletes the completed entries of the loaded city. Running events stay.
- **Show followed citizens**: not ticked hides the button. The citizens stay followed and their life path keeps being written.
- **Show advisor**: not ticked hides the button next to the pause menu.
- **Show radio**: not ticked hides the radio button, player and station list. The music keeps playing.

Hiding is not switching off: the game keeps working as usual behind a hidden button. The keyboard shortcut of a hidden button does not work either.

**Custom Chirps** is not replaced: other mods (for example Advanced Building Control and Time2Work) need it to post their own chirps. Our switches hide those chirps too, and "New chirps" not ticked stops them as well.

23 languages, in `ChirperUIRestrictions/Translations`.

Build: `build.ps1` (C# mod and the UI module in `UI/`, run `npm install` in `UI/` once).

License: GNU General Public License v3 or later.
