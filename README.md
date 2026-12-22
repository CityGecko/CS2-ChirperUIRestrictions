# Chirper & UI Restrictions (Cities: Skylines II)

Options page only, applies to all cities:

- **Show Chirper**: not ticked hides the Chirper button, its popups and its panel. Chirps keep coming in.
- **New chirps**: not ticked stops all new chirps (the game's chirp queue is emptied before chirps are created).
- **Delete all chirps**: deletes all chirps of the loaded city, also from the life path of followed citizens.
- **Show radio**: not ticked hides the radio button, player and station list. The music keeps playing.

**Custom Chirps** is not replaced: other mods (for example Advanced Building Control and Time2Work) need it to post their own chirps. Our switches hide those chirps too, and "New chirps" not ticked stops them as well.

Build: `build.ps1` (C# mod and the UI module in `UI/`, run `npm install` in `UI/` once).

License: GNU General Public License v3 or later.
