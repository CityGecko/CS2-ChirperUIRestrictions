// Chirper & UI Restrictions for Cities: Skylines II
// Copyright (C) 2026 CityGecko
// Licensed under the GNU General Public License v3 or later. See LICENSE.

import { ModRegistrar } from "cs2/modding";
import { chirperAnchorClass, extendAdvisorAvailable, extendRightMenu, showChirper$, showOnly, showRadio$ } from "mods/hide";

const GAME = "game-ui/game/components/";
const RIGHT_MENU = GAME + "right-menu/";

const register: ModRegistrar = (moduleRegistry) => {
    // The registry also takes SCSS classes and any exported value (the types know only components).
    const registry = moduleRegistry as any;

    // Chirper: button and popup share one box in the right menu. Our class goes onto it, hidden by a class on the menu.
    registry.extend(RIGHT_MENU + "right-menu.module.scss", { chirperPopupAnchor: chirperAnchorClass });
    registry.extend(RIGHT_MENU + "right-menu.tsx", "RightMenu", extendRightMenu);
    // The panel too, it can still be opened with its shortcut.
    registry.extend(GAME + "chirper/chirper-panel.tsx", "ChirperPanel", showOnly(showChirper$));

    // Event journal and followed citizens: filtered out of the right menu, see extendRightMenu.
    // Advisor: its button shows only while the game's hook says the advisor is available.
    registry.extend(GAME + "tutorials/tutorial-layout/tutorial-utils.ts", "useAdvisorPanelAvailable", extendAdvisorAvailable);

    // Radio: the button holds the player; the station list is a panel of its own.
    registry.extend(GAME + "radio/radio-player-button/radio-player-button.tsx", "RadioPlayerButton", showOnly(showRadio$));
    registry.extend(GAME + "radio/radio-panel/radio-panel.tsx", "RadioPanel", showOnly(showRadio$));
};

export default register;
