// Chirper & UI Restrictions for Cities: Skylines II
// Copyright (C) 2026 CityGecko
// Licensed under the GNU General Public License v3 or later. See LICENSE.

import { bindValue, useValue } from "cs2/api";
import { getModule } from "cs2/modding";
import { Children, ComponentType, cloneElement, isValidElement, ReactElement } from "react";
import styles from "./hide.module.scss";

const GROUP = "chirperUIRestrictions";

/** Options "Show Chirper", "Show event journal", "Show followed citizens", "Show advisor" and "Show radio", sent by ChirperUIRestrictionsUISystem. */
export const showChirper$ = bindValue<boolean>(GROUP, "showChirper", true);
export const showJournal$ = bindValue<boolean>(GROUP, "showJournal", true);
export const showLifePath$ = bindValue<boolean>(GROUP, "showLifePath", true);
export const showAdvisor$ = bindValue<boolean>(GROUP, "showAdvisor", true);
export const showRadio$ = bindValue<boolean>(GROUP, "showRadio", true);

/** Our class for the Chirper button: added to the game's class of the button's box (right-menu.module.scss). */
export const chirperAnchorClass = styles.chirperAnchor as string;

/** Icons of the right menu buttons, registered by the game next to RightMenu (journal, lifepath, chirper ...). */
const menuIcons = (): Record<string, string> => {
    try {
        return getModule("game-ui/game/components/right-menu/right-menu.tsx", "images") ?? {};
    } catch {
        return {};
    }
};

/** A button of the right menu: a uiTag wrapper around the game's (unregistered) menu button with this icon. */
const hasIcon = (child: any, icons: string[]) =>
    isValidElement(child) && icons.includes((child.props as any)?.children?.props?.src);

/**
 * Right menu. Chirper: one class on the menu hides the box with the Chirper button and its popup (see hide.module.scss).
 * Event journal and followed citizens: their buttons have no class or export of their own, so they are filtered out
 * of the menu's children by their icon. The game keeps writing chirps, the journal and life paths, ticking the boxes
 * again shows everything. If a game update changes the menu, the buttons simply show again.
 */
export const extendRightMenu = (RightMenu: ComponentType<any>) => {
    // A plain function component can be called here, which gives its element to filter (its hooks run in our component,
    // always in the same order). Anything else is only rendered.
    const callable = typeof RightMenu === "function" && !(RightMenu as any).prototype?.isReactComponent;
    return (props: any) => {
        const showChirper = useValue(showChirper$);
        const showJournal = useValue(showJournal$);
        const showLifePath = useValue(showLifePath$);
        const className = showChirper ? props.className : [props.className, styles.hideChirper].filter(Boolean).join(" ");
        if (!callable) {
            return <RightMenu {...props} className={className} />;
        }

        const menu = (RightMenu as (p: any) => ReactElement)({ ...props, className });
        if ((showJournal && showLifePath) || !isValidElement(menu)) {
            return menu;
        }

        const images = menuIcons();
        const hidden = [!showJournal && images.journal, !showLifePath && images.lifepath].filter((icon): icon is string => !!icon);
        const children = Children.toArray((menu.props as any).children).filter((child) => !hasIcon(child, hidden));
        return cloneElement(menu, undefined, ...children);
    };
};

/** Renders the game's component only while the option is ticked. */
export const showOnly = (binding: typeof showChirper$) => (Component: ComponentType<any>) => (props: any) => {
    const show = useValue(binding);
    return show ? <Component {...props} /> : <></>;
};

/**
 * Advisor: the game shows its button (top right) and takes its shortcut only while useAdvisorPanelAvailable() says yes.
 * Not ticked: it says no. Tutorials the game shows on its own are not affected.
 */
export const extendAdvisorAvailable = (useAvailable: () => boolean) => () => {
    const available = useAvailable();
    const show = useValue(showAdvisor$);
    return available && show;
};
