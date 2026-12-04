# Changelog

Versions go 0.1.0, 0.1.1 ... 0.1.9, then 0.2.0. Each release is a full GitHub release with a Setup, a Portable download and checksums.
New entries go under "Unreleased" as work lands; a release moves them under its version.

## 0.4.0 (4 Dec 2026)

- OSD: new "Hide in full-screen games" switch. While a full-screen game is in front the OSD shows nothing; full-screen videos, browsers and slideshows still show it. Exclusive full-screen games always count; a borderless (windowed full-screen) one counts when it covers its monitor and is a game: Windows' Game Bar knows it, or it is installed in a game store's library (Steam, Epic, GOG, Ubisoft, EA, Riot, Xbox, Amazon, Battle.net).
- OSD: new "Never show in these apps" card. Pick an app list (add programs by browsing in the app lists) and the OSD shows nothing while one of them is in front.
- Taskbar gadget: a gadget higher than the taskbar (Windows 10's taskbar is lower than Windows 11's, and lower still with small taskbar buttons) is drawn smaller so it fits, instead of sticking out above the taskbar with the top of its first line cut off.
- Taskbar gadget: new "Vertical offset" setting (-48 to 48 px, default 0) moves the gadget up or down on the taskbar. It belongs to the PC, so choosing a layout keeps it.

## 0.3.9 (1 Dec 2026)

### 🛠 Fixed

- **The tray panel's brightness slider says what it controls.** With "All displays" it moved the monitor's own brightness and digital dimming together and showed their average, so a monitor at 0 read 50 and dragging down also darkened the picture. Each display now uses one kind: the monitor's own brightness whenever the monitor accepts it, and digital dimming only when it doesn't. A small line under the slider says which ("Monitor brightness", "Digital dimming · monitor doesn't accept brightness", or how many of each), the icon shows a dimmed monitor for digital, and the display menu tags each screen Monitor or Digital. The number now matches what the brightness keys set.

## 0.3.8 (30 Nov 2026)

### ✨ New

- **Volume keys use your own step.** Volume up and down keys and volume knobs normally change the volume by 2 % per press, set by Windows. A new Volume keys group on the Volume page's Mixer tab lets them use OmniControl's step instead, 5 % by default and adjustable from 1 to 25 %, with OmniControl's volume pop-up. Mute stays with Windows. The switch is off by default, and the keys are only intercepted while it is on. It can also be toggled by an action.

### 🛠 Fixed

- **Saving a smart device password says why it failed.** When Windows refuses to keep a password, the message now includes the Windows error number and points to the log, which has Windows' full reason. The same applies to pairing keys for other PCs and the OpenWeatherMap key.

## 0.3.7 (28 Nov 2026)

### ✨ New

- **Screenshot: snap to windows.** While you draw, move or resize the area selection, its edges snap to the window borders behind it, the taskbar and the screen edges. Only edges you can see in the picture count, and a dashed guide shows the edge it snapped to. Hold Alt to drag freely.
- **Screenshot: click to pick a window.** Before you draw a selection, the window under the pointer lights up with its name and size; one click selects it. Tab and Shift+Tab step through the windows and Enter picks one.
- **Screenshot: magnet button.** A new magnet next to Close in the overlay's action bar (or the M key) turns snapping and window picking on or off. The choice is kept, and it is also "Snap to windows" in the area and Record area settings.

### ⚡ Lighter and faster

- **Lower RAM in tray and after closing:** Enabled background concurrent GC (`ConcurrentGarbageCollection`), compacted the managed heap and Skia caches off the UI thread when releasing the closed window, cleared `PageHost`, `MainWindow.DataContext`, cached process icons and search indices on release, and lazy-loaded the 545 icon-picker glyphs from `Assets/icons.txt` with weak geometry caching instead of keeping all 545 compiled in `Application.Resources`.
- **Fewer idle wakeups and background threads:** Disabled the 30 s OSD keep-warm redraw in default software rendering mode (kept on only when GPU drawing is enabled; OSD windows stay parked off-screen so scroll gestures remain instant), stopped `AutomationService` from polling every 5 s when no active rule or open picker needs a clock, merged Automation's emergency hotkey onto the single `HotkeyService` thread, removed `WarmLightScheduler`'s 30 s periodic timer, replaced `UiWatchdog` and `MouseHook`'s dedicated idle threads with timers (pausing `UiWatchdog` while minimised to tray), and scoped `FullScreenWatcher`'s move/resize hook to the foreground window only.
- **Lighter while open:** Replaced the 1-second Restore defaults JSON/pointer poll with an event-driven refresh on settings/state/hotkey changes, skipped redundant startup/window-show pre-warm work (`PickerWindow.Warm`, redundant app-list scans, and activating close mixer scans during hidden tray-panel warm-up), reduced `AutoscrollWatcher` cross-process UIA queries while moving the mouse quickly or over links, and made Windows performance-counter reads (`PdhCounter` / `WindowsSensors`) reuse a single native buffer with span-based instance parsing.

### 🛠 Fixed

- **Night light (Displays & Tray):** Turning Night light on or off from the tray panel, Displays page, or a hotkey now applies or removes the warm tint straight away regardless of the schedule window. Redesigned the Night light panel into a compact **Night light** section with paired **Night light** toggle + **Temperature** slider and a separate **Schedule night light** toggle that reveals **Turn on at** / **Turn off at** pickers and automatically flicks the Night light switch at those times; both **Night light** and **Schedule night light** are registered as live states and Toggle/On/Off actions.
- **Appearance:** Changed the default **Accent intensity** from `85` to `75` (slider default mark, double-click reset, new installs, and Restore defaults).
- **Audio and Volume:** Released CoreAudio session COM objects on refresh and exit, stopped unchanged 2-second mixer scans from re-running `EffectsEngine.Reconcile` and re-reading Equalizer APO config files, and stopped live microphone capture streams and the 16 fps meter timer when switching to Easy view or the Wiring tab.

## 0.3.6 (26 Nov 2026)

### ✨ New

- **Scroll gestures:** A "Snap to round steps" switch (off by default) sits next to "Change per wheel notch" for volume, microphone, combined microphone and every display level. With it on, each notch lands on the next multiple of the amount (from 32 at 5 %, up goes to 35 and down to 30), and the real minimum and maximum stay reachable.

### 🛠 Fixed

- **Volume:** Hotkey and scroll steps now start from the volume Windows has after it was changed outside OmniControl (Windows' flyout, keyboard, another app). Within 10 seconds of OmniControl's last step they started from the old level.
- **Displays:** An empty, focusable bar under "Warm light temperature" is gone: the hidden automation-rule line still drew its card, and the card now hides with the line.

## 0.3.5 (24 Nov 2026)

### ✨ New

- **Other PCs:** This PC’s wake setup can turn network-card wake, magic-packet wake and magic-packet-only wake on or off.

### 🛠 Fixed

- **Design:** The X remove button is 16px badge in a 20px hit, 8px cross, 4px corners everywhere: Automation and mouse rows, Volume and wiring rows, tray tiles, search boxes and the rest.
- **Sliders:** Double-click now resets sliders whose default is 0 (Colour temperature, Digital gamma, Digital black level) and the tray panel sliders too.
- **Sliders:** Every slider now shows the 2×12 default mark at its reset value (controls/SliderBar from Pages/SliderReset), so the reset is visible without trying it.

## 0.3.4 (23 Nov 2026)

### ✨ New

- **Automation:** Custom Rules now read as four parts — When / Only if / Do / Otherwise. The Only-if list joins with one "ALL of these" / "ANY of these" choice (a rule with mixed "and"/"or"/"and not" joins keeps its individual join words), and an "Otherwise do …" part with its own steps appears only while the Only-if list is non-empty: its steps run only when a trigger fires and the top line does not hold; when it holds, only the normal steps run.
- **Mouse and Trackpad / Automation:** Mapped mouse buttons and trackpad gestures now appear in Automation > From other pages as full rules (`When [layer is active] and [input is pressed] do [mapped actions]`), backed by a one-shot button-press state so they record `Ran` on press without double-running, stay live in sync with the Mouse page in both directions, and support `+ then`, `+ and`, `+ or` and `-`. Unmapped ("Default") inputs have no rule, and unmapping an input removes its rule.
- **Quick panel and Automation:** Rename any tile from its menu; clearing the name restores the original. Rotation tiles reflect the displays' reported orientation. Rotation, screen and picture settings, active warm light, USB presence, battery status and PC idle time are available as triggers and conditions.

### 🛠 Fixed

- **Design:** The X remove buttons are one shared `Button.xbtn` (16px badge in a 20px hit, 5px corners, accent hover, 2px accent focus) everywhere: Automation and mouse rows, Volume and wiring rows, tray tiles, search boxes and the rest. The cross drew large and white because the generic glyph style overrode it.
- **Tray panel:** Another fix attempt for the panel that kept hiding or escaping while you used it; it now only hides on a click outside or Esc, and stays open while its menus and pickers are up.

### ✏️ Renamed and tidied

- **Dialogs:** Message and confirmation windows now use one uniform button style and size (`DialogButtonHeight` × `DialogCloseWidth`) across all foot buttons, with only destructive confirms outlined in red.
- **Automation:** Removed the separate "Choose a condition" window; `+ and` in Do rules and `+ condition` / `+ and` in Block rules now open the shared "Choose a trigger or state" list (`TriggerList`), and existing stored conditions with a trigger/state equivalent migrate on load.

## 0.3.3 (23 Nov 2026)

### ✨ New

- **Tray panel timings** in App settings > Appearance: **Panel reopen delay** (ms), **Tile refresh spacing** (ms) and **Tile refresh at most every** (s). The defaults are the old fixed values (400 ms, 400 ms, 10 s), and double-clicking a slider restores them.

### 🛠 Fixed

- "Open Task Manager" said Windows refused to start it with normal rights when Task Manager was found through the Start menu or App Paths instead of Windows' folder; it now always opens through the shell's administrator prompt.
- The tray panel could hide itself when a tile's menu closed or an action picker opened (Tile, Slider, Change action, Change icon), so the action could not be chosen; it now stays open while a picker is up.

### ✏️ Renamed and tidied

- The built-in tray panel no longer starts with a "rotate to portrait" tile (add it from the panel's Edit if you want it).

## 0.3.2 (22 Nov 2026)

### ✨ New

- **Search finds everything.** Every page, choice, menu item, tooltip and the Presets Manager are searchable. Exact matches come first; a misspelling shows "No exact matches" with "Similar matches" (typo-tolerant), and the matching text is highlighted. A test keeps new pages from being missed.
- **Presets Manager** has its own sidebar entry (above Actions and Hotkeys). Each preset row has its hotkey box, "Switch to", rename and delete icons, and a link: "* <triggers> · Edit in Automation" or "More options in Automation", which starts a ready rule that switches to that preset.
- **Every preset is an action**, with or without a hotkey: use it in rules, mouse buttons, gestures and tray tiles. Actions and Hotkeys has a **Presets** section, each preset group gets **Next · Previous**, and "Switch to" has **Run again to switch back** (off by default).
- **Automation:**
  - **Custom Rules** (renamed from Rules) holds your rules, including preset rules.
  - **From other pages** lists what pages run by themselves as real, editable rules: warm light, per-network traffic limits, smart device checks and the emulator's idle close. Your existing settings move into them once.
  - Pause all rules and switching automation off stop only your own and preset rules; those page rules keep running.
- **Choose a trigger or state** is one list with icons, grouped under "PC and time" and "Your pages", with live values. **Programs are states** ("Steam is running": starts, closes, or starts or closes), with "＋ Add a program…" to browse for an .exe and a tag saying where each program came from. Your existing program rules are converted and behave the same.
- **Network states:** "Connected to <network>", "On a metered connection" and "Not connected" for rules and presets.
- **Network Traffic Control:**
  - an **Adapter** pull-down, with saved networks under each adapter, gives an adapter or a network its own limits and blocks (the most specific wins);
  - an **All apps** row sets every app at once;
  - its own presets;
  - its own settings file, apart from Resources.
- **Mouse:** actions can run when a button is **pressed twice or three times** ("Presses within", 300 ms by default); their pills say "· twice" / "· 3 times".
- **Backup and restore:** Export, Import from a file and Import from another PC share one window. You tick the areas, named like their pages, and every saved area is included.
- **Other PCs:** a **"Can't reach it on this network?" checklist** appears when a PC can't be reached or none shows for pairing. It checks Private/Public (with "Make it Private"), Windows Firewall (with "Allow on Private networks"), ports in use, other versions and pairing keys.
- **Screenshot:**
  - "Read QR code" also reads Aztec, Data Matrix, PDF417 and common barcodes, including light-on-dark and small codes.
  - Copying a screenshot shows "Screenshot copied".

### 🛠 Fixed

- **Other PCs** couldn't be found on the local network when the PC had an adapter with IPv4 off (for example Hyper-V's Default Switch), and switching a network to Private wasn't noticed until a restart. Setup now allows OmniControl on Private and Domain networks, never Public.
- **"Open Task Manager"** (gadget double-click, hotkeys) opens again when OmniControl runs as administrator, and the gadget no longer says its click action is unavailable right after start-up.
- **Pop-down menus** whose choices sometimes did nothing, and preset rows that lost their buttons.
- **Lists in the trigger picker** no longer flicker or scroll away by themselves.
- **The screenshot editor's empty text box** goes away when you change tool or click elsewhere.
- **Setup's "Choose features" page** no longer ignores the first click on Next.
- **Links to another page** bring the main window to the front.
- **The search box** shows "Search settings…" again.

### ⚡ Lighter and faster

- **Pages show their first cards at once** and build the rest between frames. Pointer settings, "Start with Windows" and microphone levels are read off the UI thread.
- **"Free memory after closing"** also hands the freed memory back to Windows, and .NET keeps a smaller memory budget.

### ✏️ Renamed and tidied

- **New names:** Audio and Volume, Presets Manager, Actions and Hotkeys, Network Traffic Control, and "Choose an action".
- **Custom actions** are made and edited only in Actions and Hotkeys, and deleting one asks first.
- **The taskbar gadget's right-click menu** is just Gadget settings…, Network Traffic Control… and Hide gadget. On the gadget tab, Position and Font sit at the right.
## 0.3.1 (22 Nov 2026)

- Windows' own volume pop-up is hidden from the first key press after OmniControl starts.
- Fixed: Setup's Choose features page no longer ignores the first click on Next (with an error sound).

- Mouse buttons: an action can run "When the button is held" (with "Hold for", 400 ms by default); that button's pressed actions then run on a short press only, and the held action's pill says "· held".
- Action settings: every choice (Runs, Act on, Search engine...) is a pull-down list; numbers keep their arrows.
- Windows' own volume pop-up is now hidden without a flash.
- Plug-in editors with many parameters build only the rows on screen.
- Other PCs: this PC is found and accepts connections only on networks set to Private in Windows and over Tailscale; on a Public network the page says so in one line with a link to Windows' network settings.

- Plug-ins: while OmniControl runs as administrator, a plug-in also loads only when every file in its folder (and its whole VST3 bundle) can be changed only by administrators and none of them is a link.
- Displays: the page's cards are made only when the page is first opened, so OmniControl uses less memory until then.

- Menus with many rows (the gadget's Font list) build only the rows in view, so opening them is lighter.

- Icons: a PNG added to Your icons is checked for its size before it is read, a very large one is refused in one sentence, and the rest is read straight at icon size; a removed or reloaded picture's memory is given back.
- Other PCs: messages to a paired PC wait in a bounded queue (only the newest value of a state or of the shared list is sent); a PC that stops taking them is disconnected and reconnects, and a request's wait now includes sending it.
- Settings changed quickly (a slider, a plug-in's window) are turned into file text once per pause instead of at every change.

- Effects: an open FX window remembers its last measured chain as a short digest instead of a copy of every plug-in's settings.

- Effects: while a plug-in's window is open, its settings are read only after it says they changed (VST2 plug-ins that say so) and are encoded and saved only when they really changed.

- Effects: a VST2 plug-in that changes without saying so (a preset loaded in its own window) is still followed live, checked every 2 seconds while its window is open.

- Logs: a flood of log lines can no longer take unbounded memory (the oldest routine lines are dropped and counted, errors kept); a line repeated back to back is written once with a count; logs roll over by their real size on disk.

- Restore: finishing or rolling back an interrupted restore checks the whole set from disk without holding every file in memory, then puts the files back one at a time.

- Other PCs: an imported area is written under a journal, so a crash or power cut in the middle of it is finished or undone at the next start instead of leaving the area half imported.

- Effects: watching Equalizer APO's config folder reads config.txt a line at a time and compares the chain file by size first, instead of loading whole files at every look.

- Effects: the FX window's chart measures one chain at a time; quick edits no longer load several copies of the same plug-ins or impulse responses at once, and a stopped measurement stops before its next plug-in or file is loaded.
- Effects: an impulse response file is read only up to the 10 seconds and two channels the IR Loader keeps, instead of whole.
- Effects: changing an IR Loader's Gain, Mix or another effect no longer reads and prepares its impulse response file again; a changed file is read once, and only the latest of quick file changes is prepared.
- Restore all on App settings no longer loads every page with a Restore defaults to see whether it can run, and a page's restore action no longer loads that page in the background; Undo reads the copy taken before the restore from disk.
- Changed: App settings > Start and close, "Free memory after closing" now defaults to 30 seconds, and has a new "Always" choice that frees the closed window's memory right away.

- Taskbar gadget > What it shows: the Upload and Download rows have a network adapter chip under their name (Auto = the choice on the Readings tab, or any one adapter), one for each, like the graphics card chip of the GPU rows.
- Hiding Windows' own volume pop-up now happens before it can be seen.
- Effects: a removed plug-in is unloaded only once the sound has moved on to the new chain, so removing one while sound plays is safer.
- Memory is no longer given back at start-up or after a short hide while OmniControl plays or records sound, as already after a long hide.
- Taskbar gadget: a double-click registers even if the mouse moves a little between the clicks.
- Fixed: links such as "Open on GitHub" did nothing when OmniControl ran as administrator (the Portable copy); they now open through Explorer in your normal session, and a failure is logged.

## 0.3.0 (22 Nov 2026)

- Added: Network traffic control's Upload limit and Download limit menus end with Block, which blocks only that direction for the program: Upload block is an outbound Windows Firewall rule (the program then cannot start new downloads either); Download block drops everything that arrives for the program through Windows Packet Filter (needs the driver and the Packet filter switch on). The row's On switch still blocks everything. The network service's protocol is now version 2 (install the service again after updating if it says it is from another version).
- Changed: the FX window's response charts show the whole chain as measured (a short test sweep played once through every switched-on effect, IR Loader and plug-ins included) a moment after each change, with Peak and Latency from the measurement and tags for a level-dependent effect, a reverb tail and Equalizer APO settings left out; the EQ and gain curve stays as a faint reference in the larger chart.
- Fixed: a removed effect could stay audible in Equalizer APO; its config is now written once per change, without the removed effect.
- Fixed: a removed plug-in is unloaded a moment after it leaves every running chain, instead of staying loaded until all effects stop.
- Changed: while a plug-in's window is open, its settings reach Equalizer APO and the FX window's chart live (within about a third of a second), not only when the window closes.


- Fixed: a program's download limit now holds from each new connection's first packet; before, every new connection ran unlimited for up to a second, so a browser opening many connections went well over its limit.
- Changed: a program's limit chips say "No limit" when no limit is on, and the Network traffic control status line says when a VPN tunnel (WireGuard, Tailscale) is up, since download limits don't reach traffic through it.
- Fixed: a backup that would be too large for OmniControl to read back is refused with one sentence and the previous backup is kept (also the automatic one before an import).
- Fixed: Undo after importing from another PC no longer forgets an area whose files could not be written back; it says so and a second Undo tries again.
- Fixed: a restore that failed part way and could not be rolled back (a file in use) no longer throws away its record; the next start finishes or rolls it back.
- Safer: importing Volume presets from another PC leaves out each effect's plug-in file and saved plug-in state, as the mixer and effect presets already did; a plug-in effect then shows as needing to be chosen again.
- Safer: when a paired PC imports your settings, your smart devices are handed over without account emails and without the text typed by recorded steps, the same as when devices are shared one by one.
- Safer: Setup removes an older per-user copy only when it was started without administrator rights for your own account; otherwise it leaves that copy in place and the finished page says to remove it from Apps & features.
- Safer: a device template's saved email and password are handed only to the kasa program; a template that runs any other program (for example one you imported) runs without them.
- Lighter: a device's own picture and your own PNG icons are decoded at the size they are drawn (twice that for sharpness on high-DPI screens) instead of full size, and the gadget's Font menu lets go of its font rows when it closes (looks unchanged).
- New: App settings, Start and close, "Keep recent pages ready" (off by default, which frees a page's view the moment you leave it): switched on, the open page and the last two visited stay built so going back is instant, and any other page goes once you have left it as long as "Free memory after closing" says (Never: kept); it uses more memory.
- New: App settings, Start and close, "Free memory after closing" (30 seconds, 1 minute, 2 minutes, 5 minutes, Never): how long the closed window stays ready to reopen instantly before its memory is freed; it was 5 minutes and is now 1 minute by default, and the next hide uses a new choice.
- Fixed: the taskbar gadget could show coloured blocks after a change of position, text colour or anything else that resized it; it now redraws whenever Windows gives it a new size.
- Faster first search: "Search settings..." makes only the pages that have a match (each page's words are read without making it), at the typing pause, instead of every page at the first letter; results and their order are unchanged.
- Faster and lighter: sliders, scroll bars, text boxes, switches, check boxes, drop-downs, the page lists' rows, ticked menu rows, the pane splitter and the menu pop-downs take their looks from control themes, so far fewer global styles are tried on every control (looks unchanged).
- Faster: the Displays page (and the Mouse page's inner groups) builds eight cards first and the rest right after, so its first frame shows sooner; looks and keys are the same.
- Faster: menu rows build their tag lists only when the row has tags (long menus such as the action picker's and the gadget's menus open sooner).
- Faster: the Volume page's level meters repaint only when a level moves by about a pixel and read less often while every meter is silent (the compressor and limiter cards too).
- Faster: the taskbar gadget no longer redraws, repaints or re-places itself on a reading that changed nothing it shows, and keeps its bitmap and picture buffer while its size is unchanged (less CPU at fast reading intervals).
- README: new screenshots of the Resources Readings tab and the Network traffic control page, drawn with made-up data (the screenshot tool can now draw both pages).
- Faster: typing in "Search settings..." no longer switches the page behind the results on every letter, only at the typing pause.
- Faster start: the Volume, Mouse and Trackpad, OSD and App settings pages are no longer made at start-up (about 140 ms); they are made when opened, App settings' "Restore all" making the others when App settings is first opened.
- New: App settings > Appearance "Use GPU drawing" (off by default): windows are drawn by the graphics card from the next start, for smoother scrolling and animations at about 40–80 MB more memory.

## 0.2.9 (22 Nov 2026)

- New: Setup's "Features you didn't tick" shows, while "Don't install them" is picked, what that leaves out (Equalizer APO, sensor libraries, Windows Packet Filter and network service, Tailscale firewall rule, QR-code library) from the features currently unticked, and that the rest stays installed but not running.

- Fixed: with Setup's "Don't install them", the app no longer refuses to start when the sensor library (and what only it loads), DiskInfoToolkit or the QR reader was left out: those files are taken out of OmniControl.deps.json at build and publish, and the app loads a present one itself.

- Changed: Setup's "Features you didn't tick" now starts on "Install them but keep them off" on a fresh install; "Don't install them" is the choice to make. An upgrade still shows the choice saved before, and the disk-space line follows the choice.

- Changed: Network traffic control has its own page under SYSTEM, right after Resources (Packet filter switch and Apps chip on its header as before), and its own place in the feature switch: with Resources off and Network traffic control on, only its page shows, and the Resources page no longer holds it. Its actions are listed under "Network traffic control". Search finds its Packet filter switch on the new page.

- New: Resources › Live readings shows one card per graphics card while the PC has more than one ("GPU · AMD Radeon RX 9070", "GPU · AMD Radeon(TM) Graphics"), each with its usage, graph and temperature chip; one card per physical disk ("Disk 0 · <model>") with its activity, graph and, where the drive reports one, its temperature chip. Both follow hardware added or removed. Each graphics card's usage and temperature are also gadget readings and states, as each disk's are. The gadget's GPU usage and GPU temperature get a "Graphics card" chip (Auto, or a chosen card; Auto again when that card is gone).

- Fixed: taskbar gadget: a reading's hover details showed only over its text and icon; the whole gadget is now hover zones with no dead space (each cell takes its gaps and the edge, split half and half; the last cell of a column takes the rest of it), so the details show anywhere over the gadget.
- Faster start: no page is made until the main window first shows (a tray start no longer builds and wires the Displays page); the brightness and colour service still starts with the app.
- New: taskbar gadget layout "Classic with GPU" (third among the ready-made layouts): upload and download, CPU usage and temperature, GPU usage and temperature (white icons), memory and weather on two lines, Classic with memory's look.
- Fixed: taskbar gadget: clicking quickly through the label editor's icons could write one icon inside another ("{cpu-2:{device-desktop-analytics:white}white}"), grow the label with every click, slow the app to a hang and blank the taskbar. An icon now never goes inside another; with an icon of the label selected, a click swaps that icon (its colour kept), so clicking through the grids tries each in its place; quick clicks are saved once; a long label no longer widens the readings table; a label broken this way is mended when OmniControl starts.
- New: a "None" ready-made choice (every feature off) in Setup's Choose features page and App settings > Features; ticking a feature after it makes the choice Custom.

- Fixed: App settings > Features: a feature switched on that failed to start was not written to the errors log and its card could still say "Couldn't start" when nothing had failed; now every start and stop is logged when it fails, "Couldn't start" shows only for a real failure, the cards always show what runs, the header counts the features running of those installed, and the note under the cards names only the drivers that are installed. Running Setup again with the same feature choice as an earlier Setup now applies it over switches changed since.
- Fixed: the Combine devices list and the Add effect window's results scroll to the highlighted row only after the list has laid out its changed rows (the same "Invalid Arrange rectangle" guard as Actions and hotkeys).
- Fixed: taskbar gadget: clicks, double-clicks and the hover outline now work on its whole area, also between letters, icons and columns (they passed through everywhere but the drawn strokes).

- New: taskbar gadget "Background" card (Size and spacing): See-through (the default), Taskbar colour, a colour dot or Custom colour…, so a taskbar skin behind it can't show through; the layout previews show it, a layout keeps it, and a "Solid background" switched on earlier loads as Taskbar colour.
- Fixed: taskbar gadget on a coloured or restyled taskbar (StartAllBack, ExplorerPatcher): coloured readings no longer show a dark halo (grey text smoothing instead of ClearType), and on Left it sits after a classic or StartAllBack Start orb instead of over it, also when the taskbar auto-hides.
- Changed: uninstalling no longer opens a separate window to ask about Windows Packet Filter and Equalizer APO; the uninstaller's own window shows "Remove Windows Packet Filter" and "Remove Equalizer APO" (ticked, only for what OmniControl installed) before it removes anything. /KEEPDRIVERS works as before.
- New: Setup's Choose features page asks what to do with the features you didn't tick: "Don't install them" (the default; Equalizer APO's installer, Windows Packet Filter, the sensor library and the QR reader are left out and the disk-space line shrinks) or "Install them but keep them off". An upgrade keeps your choice; running Setup again with a feature ticked adds it. App settings > Features shows a feature that is not installed as "Not installed: run Setup to add it", its switch unavailable.
- Fixed: with Network traffic control on and Resources and taskbar gadget off, the Resources page now shows with only its Network traffic control group (no readings, gadget tab, presets or reading states); before, no page appeared and traffic control did not run.
- New: choose which features run. Setup has a "Choose features" page (Everything, Sound only, Monitoring only or Custom, one box per feature, all ticked by default; an upgrade shows your current choice), and App settings has a Features group with a switch per feature, a "Ready-made" choice and Turn all on. Every file stays installed; a feature that is off starts nothing and has no page, actions, states or search entries. Hotkeys and automation, On-screen display, Resources and taskbar gadget, Network traffic control, Smart devices and the Screenshot tool switch at once; Sound and effects, Displays, Mouse and trackpad and Other PCs from the next start (their switch says so). Restore defaults turns every feature on.
- Changed: Setup offers the Equalizer APO task only with Sound and effects, Windows Packet Filter and the network service only with Network traffic control, and adds the Tailscale firewall rule only with Other PCs.
- Changed: less memory while pages are open: the groups of App settings, Smart Devices' import, Automation, the Volume page (Mixer groups, Wiring tables, Equalizer APO, Easy view and each Sound drawer), Other PCs and Resources (with the Taskbar gadget tab and its layouts gallery) are built only while open; gallery cards build only the layout they show; Automation's rules, blocks and custom actions and the preset manager's cards are built only near the screen. Looks and keys unchanged.
- Changed: the Volume and Displays pages are made when first opened (or searched) instead of at start-up; their shortcuts, states, presets and tray tiles work as before without them, and while the Volume page is not open OmniControl no longer refreshes its rows on every sound scan.
- Fixed: Actions and hotkeys: typing a new key into a hotkey box while a search was shown (for example Brightness Up) could end in "Something went wrong" (Invalid Arrange rectangle); the changed row now updates in place and the list scrolls only after it has laid out its rows.
- Changed: Setup has a "Start OmniControl as administrator at sign-in" box, ticked when your "Run as administrator" (Mouse and Trackpad) is on; only it adds the sign-in task that starts OmniControl as administrator without Windows' prompt, for the user signed in to the PC (also when another account answers the prompt). OmniControl itself no longer adds the task: with "Run as administrator" on and no task, Windows asks at each start. A task from before is kept by a silent Setup only when it is exactly Setup's own.
- Changed: uninstall offers to remove Windows Packet Filter and Equalizer APO only when OmniControl installed them (a record only administrators can change, kept by Setup, and by OmniControl for the driver); a copy that was there before stays and no box is shown for it. A silent uninstall removes only those, unless /KEEPDRIVERS.
- Changed: Setup adds the "OmniControl on Tailscale" firewall rule only when Tailscale is installed; Other PCs' Tailscale checklist adds it later when needed.
- Changed: Other PCs: while a pairing code is shown or typed, the switches Power actions (off), Other actions and settings (on) and Read settings and devices (off) sit under it, so what the other PC may do here is chosen before pairing; the PC's ⋯ menu calls them "What <PC> may do here", and each switch's tooltip says what happens when it is off.
- Fixed: App settings > Backup and restore: importing a backup or wiping is now all or nothing. Everything is checked and a copy of each changed file kept before any setting changes; if OmniControl or the PC stops part way, the next start finishes the restore (or puts everything back when the kept files are damaged), so settings are never left half restored.
- Changed: releases are built by a GitHub Actions workflow from a verified version tag and carry build provenance attestations beside the SHA-256 sums; `tools\release.ps1` now only creates and pushes the tag.
- timing-log.txt's memory lines also give the figure Task Manager shows (the private working set).
- Lighter memory: the drawing library's image cache is kept small, and its caches are emptied when the windows are let go after a long hide.
- Lighter memory: OmniControl uses Windows' newer segment heap for its native memory, which gives freed memory back to Windows sooner.
- Changed: before the main window is let go after a long hide it closes its tooltips and pop-ups and gives up the keyboard focus, which may have kept it in memory (timing-log.txt still says whether it was collected).
- Lighter start: when OmniControl starts in the tray (with Windows, or "Start minimised"), the main window is built only when it is first opened (that first opening takes a moment longer, as after a long hide).
- Lighter idle: on a PC without a laptop screen the OSD no longer listens to Windows' brightness event; one read a moment after start decides.
- Faster sensors: the hardware sensor library ships precompiled, so the first temperature reading needs less start-up work (the download is about 0.5 MB larger).
- Lighter memory: at most 6 MB is allocated between two of the runtime's quick collections (PCs with a large processor cache used to allow tens of MB).
- Fixed: since 0.2.8 the small outlined buttons (Restore defaults, Add, Remove…), field-like pickers and confirm buttons, state buttons, and the cards of the Method menu and the gadget's Ready-made layouts showed Windows' plain button fill instead of their own fill and edge; they look as designed again.
- Lighter memory: every button, and tags, panes, group cards, tick boxes, set-up stages and status lines, carry their looks in themes of their own, so a button checks about 40 styles instead of about 160; nothing else looks different.
- Taskbar gadget: a double-click is now recognised by Windows' own rule (its double-click time and rectangle) even while the gadget redraws between the clicks; a small move between the presses no longer loses the click. New "Double-click time" card in Clicks (default: Windows' own).

## 0.2.8 (21 Nov 2026)

- Changed: Resources > Taskbar gadget: the small "Preview" strip at the top is gone; the top line is "Show on taskbar", Position and Font (the Ready-made layouts tiles still show each look).
- Fixed: Resources > Taskbar gadget > Font: clicking a font closed the menu but kept "Default (Segoe UI)"; the picked font is now used and remembered (the same for every card menu that refreshes its rows when it closes).
- Changed: Resources > Taskbar gadget > What it shows: each "Warn at" box shows its unit at its right (KB/s or MB/s, %, °C) and "off" when empty; a network warning can be typed as 500 KB, 5 MB or 5MB/s (a plain number is KB/s), and clearing the box turns the warning off.
- New: Resources > Taskbar gadget: each reading (and the weather) has its own "Text colour" in What it shows (Automatic, the colour dots or Custom colour…; a reading over its warning still shows the warn colour), seen on the gadget and the layout tiles. A "Font" card beside Position lists every installed font, each in its own typeface, for every layout; the gadget's right-click menu has "Font ›" with the default, the fonts picked before and "More fonts…".
- Fixed: tooltips inside pop-down menus (Method, Plays on, presets and others) showed almost at once; every tooltip in the app, menus included, now waits 1 second of resting the pointer.
- New: Resources > Taskbar gadget > What it shows: every temperature row (CPU temperature, GPU temperature, Hottest sensor and each disk's temperature) has a chip under its name with the sensor it reads ("Auto · Core (Tctl/Tdie)", or the chosen sensor and its value); it opens the same sensor menu as the Readings tab. Each temperature reading has one sensor choice, used alike by the Readings tab, the gadget, its tooltips, its state and rules; a disk's temperature can now be read from any sensor too. Choices made before are kept.
- New: the taskbar gadget can sit on the left of the taskbar: "Position" (Right / Left) beside "Show on taskbar", and "Position" in the gadget's right-click menu. Left puts it after the Widgets button (or at the taskbar's left edge), or, with the taskbar icons left-aligned, after the last app button; it follows app buttons as they come and go within a few seconds. One position for every layout.
- Check boxes, radio buttons, sliders, progress bars and other standard controls follow OmniControl's accent instead of Windows' own accent colour.
- Changed: the Volume Method pop-down (master and microphones) has one install row under one divider, "Install Equalizer APO…" and "Install VB-CABLE…" side by side in the same pill style, each shown only while that program is missing; the separate install line above the divider, "More cables" and "Remove VB-CABLE" are gone from it.
- Fixed: the Method chip shows the method you picked, also while there are no effects to run (the master set to Equalizer APO said "Direct", so picking it looked like it did nothing); Automatic with nothing to run says "Automatic", and the line under the chip says "no effects". In the Method menu the current method keeps its selected look while it has the keyboard.
- Lighter memory: the main window keeps only the page you are on (none while search results show); a page you go back to is built again, a moment slower, and comes back at the same tab, open groups and scroll. A group's cards are built when it opens and let go when it closes (Mouse and Trackpad, OSD, Displays, inner groups), and the Volume page builds only the view and tab shown (Easy or Advanced, Mixer or Wiring).
- Lighter memory: seven kinds of button (pills, state buttons, option cards, field-like pickers, EQ band rows, gallery arrows, group headers) carry their looks in a theme of their own, so every other button checks far fewer styles; nothing looks different.
- Fixed: the main window was sometimes never let go after 5 minutes in the tray: the wait now counts only while it is hidden (a minimised window keeps its taskbar button), and when an FX window or the close question was open it tries again later instead of giving up; timing-log.txt says why it was kept, and the visuals before and after.
- Fixed: Up and Down reach the next row of a long list that is out of view (search results, mixer rows) instead of stopping or skipping it.
- New: uninstalling OmniControl asks first, with two ticked boxes, whether to also remove Windows Packet Filter (only the copy OmniControl installed) and Equalizer APO (through its own uninstaller; sound may need a restart of Windows afterwards); each box shows only when that part is installed. A silent uninstall removes both unless `/KEEPDRIVERS` is passed.
- Fixed: action buttons such as Add, Device folder and Remove in the FX window looked disabled (grey words on a grey fill) though they worked. Every small outlined button now has the control fill, a visible edge and normal words, and is dimmed only when it really is disabled.

## 0.2.7 (21 Nov 2026)

- Important: Other PCs uses a new connection protocol in this version (safer pairing and fresh keys for every connection). Update every PC you pair to 0.2.7 or later; until both PCs run it, existing pairs show offline and new pairing is refused with one sentence. (This comes from the protocol change, not from the move to .NET 10, which needs nothing from you: the app still brings its own .NET.)

- Fixed (GitHub issue #2): OmniControl no longer takes over your sound. With no effects it routes nothing: it never makes a virtual cable Windows' default device and never sends programs through one, so a mixer of your own on VB-CABLE (or Voicemeeter) keeps working without an echo. On upgrade, a setup with no effects anywhere is put back as Windows had it (default device and every program's device).
- New: every row's Method menu starts with "Off — no effects", the default for the master, programs and microphones (also for rows with no effects after the upgrade; rows with effects keep Automatic). Off routes and processes nothing; the line under the Method chip says "pick a method to use effects", the FX button is greyed and opens the Method menu, and adding an effect while Off opens it too. Easy view's sound steps pick Automatic for the row they set up.
- Changed: virtual cables are used only once you switch them on under Volume > Wiring > Virtual cables (a cable already on the PC may be another program's); a cable you mark yourself is switched on. Existing setups with effects keep the cables they used. A cable that is Windows' default or that a program plays on is never taken for effects.
- Changed: Plays on lists every output device, virtual cables included ("Cable"; one OmniControl uses is shown dimmed with what uses it, "Master bus" for the bus's).
- Changed: Restore defaults (Volume) also sets every method to Off and switches every virtual cable off, so all routing stops and Windows' default device and programs' devices go back.
- Fixed: "GPU temperature" could show the graphics card's memory junction (or hot spot) instead of the GPU itself; it now prefers the core (edge on AMD), then hot spot, memory and regulator sensors last. "CPU temperature" now prefers the CPU package (AMD: Tctl/Tdie) over single cores and CCDs, and the ACPI thermal zone only when the CPU's own sensor cannot be read (no PawnIO driver); Hottest sensor on Auto is still the hottest of all. The CPU and GPU cards on the Resources page show their temperature as a chip whose menu picks the sensor ("Auto" or any temperature sensor), as the Hottest sensor card does; the choice is kept per reading and falls back to Auto, saying so in the menu, when that sensor is gone.
- Lighter memory: every control carries less styling (fixed sizes and icons no longer follow the theme they never change with; the tray panel's, the screenshot overlay's, the browser tabs' and the FX window's own styles are matched only in their own windows), about 15 to 20 MB less with the main window open; nothing looks different. A slider being adjusted from the keyboard, a level meter and a choice chip no longer keep a let-go main window in memory, and timing-log.txt says after each let-go whether the window really left memory.
- Fixed: the taskbar gadget was invisible on Windows 11 since windows are drawn in software (Windows 11's taskbar covered it); it is drawn as its own see-through window in the taskbar again, looking as before.
- Changed: when the sign-in task is removed because something in OmniControl's folder can be changed without administrator rights, the errors log names that file or folder.
- Lighter memory: windows are drawn in software, so the graphics driver and ANGLE are no longer loaded (about 50 to 100 MB less, and no graphics-card memory); the download is about 2 MB smaller.
- Lighter memory: after OmniControl has sat in the tray for 5 minutes, its main window and the Actions and hotkeys window are let go and their memory given back by a background collection that never pauses the mouse or the sound (and none at all while sound plays through OmniControl's effects or a screen recording runs); the next opening takes a moment longer and comes back at the same place, page and scroll. The quick panel stays ready from start-up and is never let go, so it always opens at once.
- Lighter sensors: temperatures (CPU, graphics card, board, Hottest sensor) are read every 5 seconds, also while the gadget shows other readings every second; with a chosen Hottest sensor only its own hardware group is kept open (the board's only when the sensor is on it).
- Lighter sensors (2): GPU usage, disk activity and the graphics card's and drives' temperatures now come from Windows itself, as Task Manager shows them; LibreHardwareMonitor is loaded only for the CPU temperature, a reading Windows does not give (a drive or card that reports no temperature), a sensor of its own chosen for a reading, or while the sensor menu is open. Readings can differ a little from before (GPU usage is the busiest engine).
- Privacy: devices-log.txt no longer keeps MAC addresses, the Wi-Fi name, device ids or the place a smart plug reports, and each line is cut to 600 characters instead of kasa's whole answer.
- Lighter start-up and memory: the Mouse and Trackpad, Smart Devices, Other PCs, Automation, OSD, Resources and App settings pages are made the first time they are opened or searched instead of at start-up (their actions, presets and OSD pop-ups work from the start as before); the first opening of each, or the first search, takes a moment longer.
- Diagnostics: timing-log.txt records the app's memory (managed heap, private bytes, working set) two minutes after start, each time the window has settled hidden and after the windows are let go.
- Security: Setup and uninstall no longer start cmd while elevated (it would run your AutoRun command as administrator): they ask OmniControl to quit through its own quit signal instead of running OmniControl.exe, look for it and the network service with Windows' own tools by full path, and run netcfg directly; the old per-user copy's uninstaller (0.2.3 and earlier) runs with your normal rights, never as administrator. "Restart Tailscale" restarts the service through PowerShell instead of cmd.
- Security: a mouse button or middle-click gesture that starts a program, opens a path, or searches a custom address that is not a web page runs only once it is allowed on this PC: choosing it on the Mouse page allows it, one that came by an import or a restore asks "Allow this button or gesture?" at its first press. Your mappings from before this version stay allowed. Importing mouse settings no longer brings "Run as administrator" (starting OmniControl elevated).
- Security: plug-ins load their own DLLs only from their own folder and Windows' System32 (a plug-in that needs a DLL found through PATH no longer loads) and never from a mapped network drive; restoring a backup leaves out effects' plug-in and impulse-response files and their saved state, as an import from another PC does: choose them again after a restore.
- Security: OmniControl talks to the network service only after checking that the program answering on its connection is the service itself, and says so in one line otherwise; the network service and the sign-in task are set up only when every file in OmniControl's folder (not only the folder) can be changed by administrators alone.
- Security: Equalizer APO's config files are checked and written through the same open file, so a file swapped for a link in between is never followed.
- Security: memory limits on outside data: a backup is refused when all it holds unpacks to more than 64 MB or it holds a settings file twice; an Android screenshot larger than 16 million pixels is not read, and only the rows its header promises are unpacked; a hidden command's output is kept only up to what the log needs while it prints.
- Security: a screen recording whose action asks where to save is recorded into a private folder of yours (%LOCALAPPDATA%\OmniControl\Recording) and moved to the chosen place only on Save; Discard deletes it, and a recording left there by a run that ended first is deleted at the next start.
- New: each release has a SHA256SUMS file beside the Setup and Portable downloads, to check a download is the published one.
- Changed: OmniControl now runs on .NET 10 (long-term support, still carried inside the app; nothing to install). The Setup is about 0.2 MB larger.
- Security: Other PCs speaks protocol 3: update every PC to this version, or they no longer see or reach each other (already paired PCs stay paired and reconnect once both are updated). Pairing: the PC that is asked makes a new code for each attempt and the code is checked without ever being sent (CPace), so "Pair with <name>?" now means the code shown there really was typed on that PC; a wrong code or a PC that is not pairing no longer closes pairing (five wrong codes do); closing the panel stops a running pairing at once. Every connection gets fresh keys, so a pairing key that leaks later does not open recorded traffic. A newly paired PC may run this PC's power actions only once you allow it (its menu, Allowed here). A paired PC can relay a wake only for another PC this PC is paired with, and only when it may run power actions here. A flood of messages from a paired PC is held back instead of queuing up; an answer from one PC can no longer be taken for another's.
- Volume: a "Use microphones" switch on the Microphones group (off by default; on after the update if a microphone already had effects or a combined microphone exists). Off, OmniControl opens no microphone: no level meter capture, no microphone effects or combined microphones, no Listen, so Windows' microphone-in-use icon does not appear because of OmniControl; level and mute still work. Restore defaults turns it off; it is searchable and has a toggle action.

## 0.2.6 (21 Nov 2026)

- Security: pairing a PC now asks "Pair with <name>?" on the PC that shows the code too, a PC that is already paired must be unpaired before it can pair again, and the PC names are part of what both PCs prove (a name with hidden direction marks is cleaned). Both PCs need this version to pair.
- Security: while OmniControl runs as administrator, everything it starts (programs, files, web pages, commands, scripts, custom actions, Python and pip, adb, Tailscale) runs with your normal rights; only a step's own "Run as administrator" elevates. Windows' own tools are started from the Windows folder by their full path.
- Security: custom actions that start something and scripts ask "Allow …?" once the first time you run them (again after they are changed); a rule or another PC can run them only once allowed.
- Security: the sign-in task (Run as administrator without a prompt) is kept only for the installed version in Program Files; a task left by a portable or per-user copy is removed, and a copy started by the task acts only on its restart and background-start arguments.
- Lighter when idle: Smart Devices no longer looks for emulators, asks adb or reads the emulators' memory unless a device uses simulation or the Devices page is open, probes Python at start only when a device uses Scripts, and runs its auto-check timer only for a repeating auto-check; the autoscroll block sleeps while the mouse rests; the OSD keeps no windows or media watcher while it is off; spinners stop animating while hidden; network speeds take one look at Windows' adapter table per read; giving memory back no longer pauses the mouse and sound; settings are written off the UI thread.
- Lighter when idle (2): the Equalizer APO folder check runs only with folders to check (every minute while they are watched); the Volume page and FX window no longer hold fine timers for their meters, and meters draw without new objects per frame; the UI watchdog and the clock check wake every 5 and 10 seconds; the power journal decides a wake once instead of ticking; the laptop brightness check stops on a PC without a laptop panel; the drives' sensors are read every 30 seconds when only their temperatures are wanted; warm light ticks only while it is on; the touchpad settings watch is not asked again on top of itself; automations look every minute while no rule is on; "Pause in full-screen apps" follows Windows' window notices instead of asking twice a second; the taskbar gadget and the Resources readings do less per read; Skia's GPU cache is capped at 16 MB.
- Changed: the names on the gesture areas overlay follow the app's light or dark theme (window areas) and the ink drawn on the accent (edge strips); the mixer looks for programs every minute while no volume view is open (new sessions still show at once) and reads each program's path once.
- Fix: a damaged settings file is kept as name.bad.json before its defaults are saved over it, and the status line says which files were reset (once).
- Fix: a failure inside a button's or menu's handler, or in work started in the background, is written to errors-log.txt instead of being lost or showing the "Something went wrong" window.
- New: each paired PC's ⋯ menu has "Allowed here": whether it may run this PC's power actions (always behind this PC's own countdown, and never counted as a person's press), its other actions and settings, and read this PC's settings and device set-ups. Reading is off until you allow it, and every read is said in the status line.
- Security: Other PCs speaks protocol 2 (a connection's kind is part of its proof): update every PC to this version, or they no longer see or reach each other. Listening and announcing stop while no PC is paired and pairing is closed; beacons and connection attempts from one address are limited.
- Security: plug-ins load only from this PC's own drives (never a network share), and while OmniControl runs as administrator only from folders only administrators can change. An import from another PC leaves out effects' plug-in and impulse-response files and their saved state; importing or restoring app settings no longer brings plug-in folders or the update state.
- Security: a script runs from a temporary file that is held so nothing can change it before it runs; OmniControl refuses to write Equalizer APO's config folder when a file there is a link; the Tailscale firewall rule is for OmniControl's own program only; Setup runs only the old per-user copy's own uninstaller and starts the app's steps without cmd.
- Security: only https and Settings pages open as web pages (a router's page and a picked screenshot link may be http), and the update link opens only on GitHub.

## 0.2.5 (21 Nov 2026)

- Changed: tool tips no longer repeat the words already on screen (menu rows, chips, names, notes); a trimmed text shows its full words as a tip only while it is really cut off.
- Changed: on Resources, "Network by app" is now "Network traffic control", and the Packet filter switch sits on its header line (Restore defaults of the group turns it back on).
- Fix: a click on the taskbar gadget runs sooner: it waits Windows' double-click time counted from the press rather than from the release, so a double-click (Task Manager) is still recognised; with no double-click action every click runs on the press.
- New: favourite actions. Star an action in any Choose-an-action window (on its row, or beside its name in the settings pane); starred actions get a Favourites section at the top of the sidebar and show first in their own section, in every place that picks an action.
- Fix: the hover in pop-down menus no longer drops out while the mouse rests on a row: menus with live values (the Resources temperature sensor and network adapter menus, Plays on, Add program) update their rows in place instead of redrawing them every second. The preset, Sound, Apps scope ("Works in"), Plays on, Add program, rule link ("and" / "then wait"), app list manager and preset manager "…" menus now use the one shared menu, so they look and behave the same everywhere: the accent bar marks the current choice (the rule link's "now" tag is gone), a value sits at the row's right, "Manage …" rows are muted, and a device that can't be used is greyed with its reason as tooltip.
- New: the Tailscale checklist checks that Windows still gives Tailscale's adapter its address on this PC, with a "Restart Tailscale" fix; when only "Reaches OmniControl on it" fails, it suggests restarting Tailscale on that PC.

- New: "Send keys" (first in Editing and keys; it was "Send a shortcut") remaps a mouse button, trackpad gesture, middle-click or gesture rule step to any key or combination you type (F13, Enter, A, Ctrl+Shift+Esc, Win+Shift+S) or a short sequence of up to 8 separated by commas or spaces ("Ctrl+K, Ctrl+C"), sent in order; the card shows the keys themselves. An unknown key name shows one sentence under the box (also for "Also send this shortcut", which now takes sequences too). "Keys held down while the button is held" holds a single combination; a sequence is typed once on the press. For a keyboard hotkey or an automation rule, make a custom action of the new type "Send keys". Keys sent in a runaway (over 100 shortcuts a second) are stopped, and a shortcut Windows takes only half of is released at once.
- New: while Remote Desktop, a virtual machine or another remote-control app is in front, a mouse button's or trackpad gesture's volume, mute, play or pause, next or previous track and Close window action is sent to it as the standard key, so the remote PC acts instead of this one (Mouse page, "Send actions to remote PCs as keys", on by default; the mouse log names each one). Fix: shortcuts from a button or gesture (Switch window's Alt+Tab...) reach a Remote Desktop whose "Apply Windows key combinations" is "On the remote computer": they are typed into a remote window key by key, like a keyboard, instead of all at once. Where Remote Desktop keeps them on this PC ("On this computer", or not full screen with the default setting), Alt+Tab, Alt+Shift+Tab, Alt+Esc, the Windows key, Ctrl+Esc and Ctrl+Alt+Del go as its own replacements (Alt+PageUp, Alt+PageDown, Alt+Insert, Alt+Home, Ctrl+Alt+End). Media and volume keys always carry their standard scan code.
- Fix: Setup adds the Windows Firewall rule that lets your other PCs reach OmniControl over Tailscale (and the uninstaller removes it), so no PC is left "not reachable" on Tailscale after installing.
- Fix: the Other PCs page no longer shows a narrow jumble of the Volume page's Easy view in place of its PC tabs; a PC with no power countdown shows no tag again.
- New: the taskbar gadget's readings list has two rows for each physical disk, its activity and its temperature (named "Disk 0 activity (model)" and "Disk 0 temperature (model)"); a disk added or removed joins or leaves the list by itself and keeps its settings, and a drive that reports no temperature shows "—".
- Faster: going back to a page of the main window is instant (each page is built the first time it opens and kept, also while the window is hidden, so opening it from the tray is instant too), and the Actions and hotkeys window opens again at once (it is hidden, not closed, and still starts fresh each time); the app's screens bind to their data without run-time lookups (compiled bindings), so windows and pages build a little faster; the app and its UI core come precompiled, so it starts and opens things with less waiting (the Setup is about 5 MB larger), and every page builds faster the first time (a card builds only the layout it shows, not its full, half-width and knob layouts all at once).
- Fix: the taskbar gadget comes back after Windows Explorer restarts (Task Manager's Restart or a crash), and appears once the taskbar is there when OmniControl starts before it. Its text colour and the tray icon follow a change of Windows' light or dark mode even when the app mode stays the same, and on a Windows 10 taskbar at the left or right edge the gadget sits above the tray instead of in the middle of the bar.
- Fix: while a download limit is active, Windows Packet Filter no longer takes over Tailscale's (WinTun) adapter, so other PCs over Tailscale stay reachable. Download limits do not apply to traffic arriving through a WinTun VPN (Tailscale, WireGuard).

- New: Resources has a "Packet filter" switch. Off takes Windows Packet Filter's driver out of every network adapter (Windows asks unless OmniControl runs as administrator), for a conflict with other software; download limits are then kept but not applied, while upload limits and blocks keep working. On, or Restore defaults, puts it back.

## 0.2.4 (20 Nov 2026)

- Fix: on Other PCs, a PC reached over Tailscale or another address that said it went to sleep, hibernated or shut down is no longer called, checked or pinged until you press Wake, press Check now, or it shows up again (it connects to this PC or is seen on the network), so that traffic can't wake it. Its tag says "Asleep" or "Shut down" meanwhile, also after a restart of OmniControl.

- Security: Other PCs sends a wake signal only when you press Wake (or Test wake) for that PC, or its "Wake <PC>" key, button or tile: one signal per press, never sent again by itself, never from a rule, a chain or another PC's request, and nothing is kept across a restart. A PC asked to pass the signal on does so only for a press made on the PC that asks (an older OmniControl's request is refused). If the signal can't be sent, the status line says so once; press Wake again.

- New: the FX window has an Edit menu with Undo and Redo (Ctrl+Z, Ctrl+Y or Ctrl+Shift+Z), named after the step ("Undo Remove Compressor", "Undo Change Gain"). Adding, removing, moving, pasting and switching effects, the Effects on switch, presets, loading a chain and every setting are undone; a whole knob or slider drag is one step. The history is cleared when the window closes.

- New: on Other PCs, a PC's Sleep, Restart, Shut down and Sign out pills show the countdown that PC will use ("in 30 s", its own setting). Once it accepts, the pill reads "Sleeping in 0:25" with the accent fill growing, a Cancel pill beside it cancels there, and a "Sleep in 0:25" tag shows on its tab and header, then "Going to sleep…" and "Asleep" or "Off". A PC on an older OmniControl shows the pills as before. "Cancel power countdown" is a new action (never blocked).
- New: each microphone on the Mixer tab has the same Method menu as the master: Automatic, Cable bus (needs VB-CABLE) or Equalizer APO on that microphone (no cable, no delay; its chain is written into Equalizer APO's config for that device only), with the same box colours, line under it and "Equalizer APO devices…" step. A combined microphone's menu shows Cable bus and says why Equalizer APO can't run it. Restore audio defaults puts microphones back to Automatic.
- Changed: the line under the master's or a microphone's Method box says "no delay" while Equalizer APO is on that device and working (it said "on the speakers").
- New: OmniControl ships Equalizer APO's official 1.4.2 installer, unchanged, and uses Equalizer APO as its own program (its own installer, Device Selector, uninstaller and Installed apps entry). Setup's task "Equalizer APO" (on by default, skipped when it is already installed) runs it silently; its Device Selector opens so you tick your speakers, and the finish page says to restart Windows if its check showed a device that didn't start. When it isn't installed, "Install Equalizer APO…" (also in the Portable version) runs the same installer with one administrator prompt, and the first use of a master effect offers it once instead of installing anything by itself. "Equalizer APO devices…" opens its Device Selector. Uninstalling OmniControl leaves Equalizer APO installed.
- Changed: the master's Method chip is green "Equalizer APO" only while it is on the master's speakers and Windows loads it there; red "Equalizer APO · not running" with "sound plays without effects" when it is on them but Windows doesn't load it (audio enhancements off, not registered); plain with "not on this speaker yet" when it isn't on them. The Method menu's Automatic card says the same, and the Equalizer APO card says "On <speakers>" or "Not on <speakers>", with "installed separately" beside its name.
- Changed: the accent's default shade is stronger, close to Windows' raw accent colour (as toggles look on the taskbar); the Accent intensity slider still goes paler (down to 0) or stronger, and 50 is still Windows' own shade. A saved 50 (the old default) counts as the new default at start-up.
- Changed: every colour comes from one place; the OSD's Grey accent is one of the accent choices and shaded at Windows' strength like the rest.

- Fix: the OSD's bar, ring and icon use the same accent shade as the rest of the app (Windows' own, following the accent, intensity and the pop-up's dark or light background) instead of the raw, deeper accent colour.

- New: the Volume page's Wiring tab has an Equalizer APO group: whether it is installed, and its one step ("Equalizer APO devices…" or "Install Equalizer APO…").
- New: the accent colours are Windows' own accent palette, so they look as rich as "Windows accent"; a "Custom…" dot opens a colour editor (saturation square, hue bar, hex box, Hue, Saturation and Brightness sliders, live preview), and one Accent intensity setting makes every accent softer or stronger than Windows' own shade.
- Changed: every colour choice (Theme, Accent colour, Background colour, Tray icon colour, the OSD's Accent and Background, the gadget's Text, warn and icon colours) is now a compact swatch button showing the chosen colour and its name; it opens a grid of all the colours (arrow keys move, Enter picks), Left/Right and the mouse wheel still step the choice, and the accent's "Custom colour…" row opens the colour editor. The custom colour's dot has a rainbow ring so it never looks like a preset.
- Fixed: a remote playback device (Remote Audio) is no longer taken for a microphone when OmniControl reads where Equalizer APO is: such a device has no effect slots in Windows, and the master's Method menu says Equalizer APO can't run there.
- New: the Hottest sensor card has a sensor menu (Hottest (auto), or any temperature sensor grouped by hardware with its value now); the card, its state and the gadget then follow that sensor, and the card draws a 25-100 C graph along its foot that turns warm past 70 C.
- New: per-app network limits, blocks and speeds work without running OmniControl as administrator, through the small OmniControl Network service (Setup's task "Network service", on by default, or "Install…" on Network by app; one Windows prompt). Windows starts it when a limit or the speeds need it and it stops itself when idle; every rule leaves Windows when OmniControl closes. The status line says whether it runs; App settings › Your data › Network service › "Remove…" takes it away, and uninstall removes it.
- Changed: "Run as administrator" is needed only over administrator windows; without the service, OmniControl as administrator still does the network work itself.
- Changed: Setup installs OmniControl for all users into Program Files (one administrator prompt for the whole install, no more prompts for its steps); settings stay per user in %APPDATA%\OmniControl. An older per-user install is closed, uninstalled silently (settings and Windows Packet Filter kept) and its folder removed; the shortcuts, "Start with Windows", the sign-in task and the network service follow the new folder.
- Security: the network service, which runs OmniControl.exe as SYSTEM, is installed only from a folder that only administrators can change (checked from the folder's access rights), so nothing running as the user can swap the program it starts. The Portable version offers no service and says "Network service needs the installed version"; as administrator it still does the network work itself.
- Fixed: shortcuts sent by mouse buttons, gestures and rules carry the key's real scan code, so they reach Remote Desktop, virtual machine consoles and games that read scan codes.

## 0.2.3

- Fixed: a group inside a group (a monitor on the Displays page, a PC on Other PCs) follows the dark theme's darker card steps instead of a lighter grey panel.
- Fixed: buttons with accent-coloured words (Open OmniControl, accent pills, the accent menu row) show a subtle hover and press wash, so their words stay readable.
- Fixed: tray tile names are centred under their tiles (their style never applied before).
- Changed: the tray panel's footer buttons (Tile, Slider, Open OmniControl) no longer show tooltips; the Edit button's accessible name is "Edit".
- Changed: the tray panel's tiles are taller (56 px) with more room between rows and to their names, the names are centred under their buttons, and the slider rows are roomier vertically (the panel's width is unchanged).
- Changed: tooltips wait 2.5 s of hovering before they show (was 1 s), everywhere in the app, the tray panel and the gadget included.
- Fixed: setting a program's upload limit to None, changing it or unblocking it changes Windows at once: every change reads what Windows holds of OmniControl's throttle policies and firewall blocks, takes out whatever is not wanted (also a duplicate or one a crashed run left, found at every start), puts in what is missing and reads Windows again, saying once in one line if Windows still holds or lacks a rule.
- Fixed: Network by app no longer counts a program's traffic as another's when Windows gives a closed program's process id to a new one (download limits follow the same way); every process of a program is added up as before.
- Fixed: every slider now really shows the Windows 11 look (a dark round knob with a thin edge and a light accent dot that grows on hover, the light accent fill, Windows' grey 4 px track); before, the stock slider in the raw dark accent was drawn instead.

- Changed: on the dark theme groups sit a little darker than the page, the cards inside them darker again and the selected card darkest, for every background choice (light theme unchanged).
- Changed: one click on the taskbar gadget now opens the same quick panel as the tray icon, and a second click closes it (saved choices keep theirs).

- Changed: every menu and drop-down list looks like Windows 11's (raised surface, soft edge and shadow, rounded 32 px rows, an accent bar at the chosen entry instead of a tick; multi-choice lists keep accent ticks) and opens directly under its chip, as wide as it; the tray panel's display and speaker pickers show a muted second line (laptop panel or external monitor; the speaker's adapter and which is Windows' default).

- New: every search box shows a small magnifier at its left, and the main window's one also a quiet pill naming the key that focuses it (Ctrl F, or the key bound to the new action "Search settings"), hidden once you type or click in.
- Changed: the app icon's dial, slider bars and knobs are the tile's charcoal instead of light blue, and the slider tails light grey; the design is unchanged.
- Fix: in the sidebar each icon's left edge now lines up with the first letter of the group heading above it (the icon is drawn flush left in its box).
- New: Network by app shows each program's own icon and name (the technical name muted beside it when different); a pin at the start of a row (or its right-click menu, which also has "Open file location" and "Copy program path") keeps a program at the top of the list, still listed and editable while it is not running; pins are kept in resources.json and in Resources presets.
- New: "Background colour" in App settings > Appearance: Follow Windows (default; Windows 11's own tones, black while Windows' high contrast is on), Carbon, Slate blue, Black and Soft plum, each with a light-theme set; pages, cards, windows, pop-downs and the tray panel change live, and the OSD's background choices are the same colours (its Navy and Forest choices are gone; a saved colour still shows).
- Changed: every slider looks like Windows' own: a 4 px track with the accent fill and a 20 px round knob whose accent dot grows under the pointer and shrinks while dragged; the equalisers' vertical sliders use the same knob upright (the parametric equaliser's thick gain slider and the large band sliders are gone).
- Changed: accent colours are painted the way Windows paints them: a lighter shade on the dark theme and a darker one on the light theme (Windows' own Accent Light 2 / Accent Dark 1 for "Windows accent"); words and knobs on an accent fill are near-black or white, whichever reads better; "Windows accent" falls back to Blue when Windows reports none.
- Changed: a switch that is off is Windows' hollow track with a clear outline and a light knob, so on and off differ with any accent, greys and white included.
- Fixed: a quick double-click on the tray icon opens OmniControl instead of opening and closing the tray panel; a single click still opens the panel at once.
- Changed: the tray panel has a Windows 11 finish: 360 px wide with a soft edge and shadow, tiles on top (Windows-style buttons, name under each, lit tiles filled with the accent), sliders below on a darker band with Windows-style drop-downs, and a foot with separate "+ Tile" and "+ Slider" buttons, Edit and "Open OmniControl".
- Changed: the app icon (window, taskbar, Setup, shortcuts and the tray's "OmniControl logo") is now a flat charcoal tile with a thin grey edge, the white screen and a light blue dial and sliders, same design; the tray logo with a colour still tints only its white parts.
- Taskbar gadget: new "Space to the tray" setting (-16 to 40 px, default 0) and no padding inside its right edge, so 0 px puts the last column right at the tray.
- Taskbar gadget: "Space to the tray" now starts at 0 px (saved values stay) and goes down to -16 px, so the gadget can sit in the padding Windows leaves by the tray's "^" button; its card says so.
- Accent: colour dot galleries (Accent colour, Tray icon colour, the OSD's and the rest) show only whole dots and follow the choice when it does not all fit, never a dot cut off; new accent choices "Windows accent" (follows Windows' accent colour live, now the default; orange stays a choice) and "White" (words and switch knobs on an accent turn dark when the accent is light, and the light theme darkens a very light accent so it still shows); the tray icon's default is now Logo outline in Follow Windows (looks chosen or saved before keep theirs); "Accent colour" spelled the British way; the gadget's "Classic with memory" layout shows Memory with the new SD card icon (also in the label editor's Memory icons).
- Fixed: colour dots show as dots again everywhere (the label editor's Icon colour row listed text instead); menus and pop-downs opened low on the screen now open upwards when they fit there, or shrink with a scroll bar, instead of running under the taskbar.
- Changed: the Taskbar gadget tab's groups are Ready-made layouts, What it shows, Weather, Size and spacing, Numbers and units, Hover details and Clicks; every built-in layout with network speeds shows their unit; gadget speeds show at most three digits (12.4 K/s, 813 K/s, 1.40 M/s, 23.5 M/s, 812 M/s) and the Decimals card is gone; the sample rain chance is 10 %.

- Added: choose the tray icon's look and colour: "Tray icon ›" (OmniControl logo; Logo outline, the default; Sliders; Command key; Choose any icon…) and "Tray icon colour ›" (Follow Windows, white on a dark taskbar and black on a light one; accent; white, black, green, blue, purple, red) in the tray's right-click menu and as two cards in App settings > Appearance.
- Added: the gadget label editor has an "Icon colour" row (follow the text colour, or a colour dot) for the icon clicked in the label, or every icon when none is; the icon grids draw in that colour. The Readings table has an "Icon colour" column beside "Warn colour" (was "Colour").
- Changed: a sub-menu opens when the pointer rests on its row (Windows' menu delay), closes when the pointer moves to another row, and opens with Right as well as a click.
- Added: a temperature style ("None" 54, "°" 54°, "°C" 54 °C) for the PC's temperatures (the chip menu in Numbers > Show units, which replaces the Temperatures chip) and for the weather (default "°"); the old switch maps to "°C" or "None".
- Added: the layouts "Classic" (the new default: network, CPU, hottest sensor and weather, plain icons) and "Classic with memory"; the favourites are Classic, Classic with memory, Essentials, Gaming and Network. The Memory reading's default icon is the new memory stick, and the label editor offers memory icons.
- Fixed: when the weather cannot reach its provider (no network yet after sign-in or waking) it asks again after 30 seconds, then waiting twice as long each time, instead of showing "—" until the next update.

- Changed: the taskbar gadget's right-click menu is six rows with icons: Layout (the favourite layouts, "More layouts…") and Show (every reading, including Disk activity, Hottest sensor and Weather) open sub-menus at their side, then Gadget settings…, Network by app… and Hide gadget.
- Fixed: Network by app no longer shows "0 KB/s" for programs with a small, steady trickle of traffic (a few hundred bytes a second now reads "0.3 KB/s"; speeds below 10 KB/s have one decimal), and if Windows stops reporting traffic per program the status line says so instead of showing zeros.
- Changed: download limits just work: the first download limit you set (or one saved from before, at start-up) installs the included Windows Packet Filter driver by itself while OmniControl runs as administrator ("Installing Windows Packet Filter…", then running); a failure shows one line, and "Install Windows Packet Filter…" appears only then, as a retry.
- Changed: without administrator rights, Network by app shows only "Network limits need OmniControl to run as administrator" and a "Restart as administrator" button; no limit, block or per-program speed pretends to work. Live readings, the taskbar gadget and its weather keep working.
- Added: "Run as administrator" (Mouse and Trackpad) is backed by OmniControl's own Task Scheduler task, so later starts (Start with Windows at sign-in, shortcuts, restarts) run as administrator without Windows' prompt; the app adds and removes the task when the setting changes, Setup adds it when the setting is on, and uninstalling removes it.
- Changed: the gadget's Layouts group shows two-column tiles (name over a short description, a preview at the right); "More layouts" now unfolds in place with filter chips (All, Yours, Everyday, Gaming and heat, Network, Weather, Minimal), a section per category, "+ Save current as a layout", "Manage layouts…" and "Fewer layouts". New layouts: System load, Hot or not, Streamer, Download watcher, Forecast, Big numbers and Colourful. Fixed: clicking a layout from the more list now applies it, layout names are no longer cut short, and previews show sample values for unknown or zero readings and for the weather instead of "—" or "0".

- Fixed: the taskbar gadget, its preview and the layout cards show their labels and icons again (a reading this PC cannot read shows a sample value in a layout card), and switching between the Resources tabs is instant (the Taskbar gadget tab is built once and kept while the page is open).
- Added: the gadget's Layouts group has five default layouts (Essentials, now a new gadget's look; Gaming; Network; Minimal line; With weather) and a "More layouts…" card listing your own layouts and Classic text, Workstation, Thermals, Weather only and Network tiny, with "+ Save current as a layout" and "Manage layouts…"; an icon in a gadget label can carry its own colour ({upload:green}), the built-in labels colour upload green, download blue, the GPU purple and temperatures orange or red, and a reading past its warn point still takes its warn colour.
- Changed: the Download and Upload network adapter menu lists real adapters only (Windows' filter instances such as QoS Packet Scheduler are hidden by their flags), one line each with its speeds at the right, grouped Connected, VPN and virtual, and a collapsed Not connected row.
- Changed: the Resources page has two tabs, Readings (Live readings, Network by app) and Taskbar gadget, which holds everything the Gadget settings window had (preview with a "Show on taskbar" switch, Layouts, Readings, Layout, Numbers, Behaviour, Weather, Hover details); the window, its cogwheel and the page's old Taskbar gadget group are gone, and the gadget's "Gadget settings…" and "More readings…" open that tab. The Readings group's labels are one "Labels: …" chip; the gadget settings appear in search.
- Added: the gadget label editor has a Network icons group (eight up/down pairs) and puts each reading's suggested icons first (network for Upload and Download, components for CPU, GPU, memory and disk, thermometers for temperatures); its icon grids have even lines; Upload and Download's icon labels are now the upload / download icons.
- Fixed: "Space between columns" at 0 px left wide gaps on the gadget; each reading now keeps room only for its realistic widest value ("999.9 K/s", "100"), Auto speeds move to M/s before a fourth digit, and the Icons, compact layout (and a new gadget) uses 3 px between columns.
- Added: hover details for the taskbar gadget (Gadget settings > Hover details): hovering the readings shows the reading under the pointer (or all shown readings) with your chosen details (full name, value, today's high / low, a small graph, the sensor or adapter, the warn point), and hovering the weather shows place and sky, temperatures, rain chance for the next hour or today, wind, humidity, sunrise / sunset, the next hours and the provider, as you choose; either part can be switched off.
- Fixed: the slider's handle, halo and focus ring are no longer cut off at the minimum and maximum.
- Changed: the gadget weather's place name can be shown Short (city only, the new default), Full, or as a Nickname you type (Gadget settings > Weather > Place > Name shown); and chosen choice chips (such as the Shows chips) keep their outline, so chosen and unchosen chips are the same shape.
- Changed: Windows Packet Filter (for per-app download limits) now comes with OmniControl: Setup has the task "Install Windows Packet Filter", on by default, which installs its official driver itself after OmniControl's files (one admin prompt, no second installer and no separate entry in Windows' installed apps; skipped when it is already installed; a failure does not stop Setup), and "Install Windows Packet Filter…" in the app installs the same included driver instead of downloading anything. Uninstalling OmniControl removes the driver only if OmniControl installed it.
- Changed: the taskbar gadget now starts as the Icons, compact layout (new settings and Restore defaults; saved choices are kept); Numbers has three unit chips (Speeds, Percent, Temperatures) in place of Show units, each shown on the gadget, its preview and the layout thumbnails; the old Show units value becomes the Speeds chip. Gadget settings groups Layouts and Readings now collapse like the others, and the Display heading is gone.

- Fixed: the Gadget settings label editor is no longer cut off at its sides; it takes the pop-down's width and its icon grids and chips wrap.
- Changed: the tray panel's footer "+" opens a small menu (Add a tile…, Add a slider…); the dashed "+ slider" button in edit mode is gone.
- Changed: the tray panel's slider rows line up (icon, name or device chip, slider and value each in one column; long device names trim, values right aligned), its tiles are a little shorter and spread evenly across the panel, adding a tile is always the "+" in the footer, and Portrait has its own rotate icon. Fixed: double-clicking the tray icon now always closes the panel and opens OmniControl instead of sometimes just closing the panel.
- Changed: the "Window title bar" scroll gesture starts off and with no action ("Default behaviour"), so the scroll passes through until you pick one; saved settings are kept.
- Changed: the Mouse and Trackpad page now holds every mouse gesture (scroll over a screen area, middle click over a screen area, scroll while holding a key, custom gesture rules) and the Gestures page is gone; the Trackpad group and every gesture group have an "Apps:" chip and each card a cogwheel to limit it to apps (outside them the input passes through). "Where mouse features work" is now "All mouse and trackpad features" with Enable gestures in it and "Never in these apps" (None or a list). The sidebar has two headings, DEVICES and SYSTEM.
- Added: on the Resources page the Download and Upload cards have a network adapter chip ("Auto · Wi-Fi"): choose Auto (the busiest adapter), all adapters combined, or one adapter (its icon and speed listed live); the choice drives both cards, their states and the taskbar gadget's speeds, and a chosen adapter that goes away reads as Auto until it returns. Download and upload limits still apply on every adapter. Auto now reads the busiest adapter alone instead of adding all adapters together.
- Fixed: scrolling over the taskbar did nothing while a video or app was full screen (it covers the taskbar); the same strip at the screen's edge now runs the taskbar gesture there too.
- Changed: the taskbar gadget's settings are tidy and compact: a live preview, layout cards (Classic 2 lines, Icons compact, One line, Network only, Temperatures, With weather, plus your own through the preset picker), a compact readings list with Labels Text / Icons / Both, a label editor that mixes words and icons (temperature and component icon grids, any icon from the library, quick label chips, a gap after each reading), and Layout, Numbers and Behaviour cards (odd last reading: centred, larger or top; text size, colour, spaces between columns and lines; refresh typed in ms from 100 ms with quick choices; the dashed outline on hover is now off by default). Added: weather on the gadget from Open-Meteo (default), MET Norway or OpenWeatherMap (your key), for a typed place or Windows' location, with the parts you choose, °C or °F, a tooltip and states for rules; it asks only while the gadget and its weather are on. Removed: the "Left end of the taskbar" place (it covered the program icons); the gadget always sits left of the tray.
- Fixed: in the screenshot overlay the toolbar of copy, save, record and the rest never overlaps the vertical drawing bar: it drops just below it, or moves to its left when there is no room.
- Fixed: the taskbar gadget no longer vanishes for a moment when you click the taskbar, open Start or the tray, or take a screenshot (it is now part of the taskbar itself), and it no longer flickers or shifts as its numbers change (each value keeps its width).
- Fixed: Network by app showed 0 KB/s for every program; Windows now hands the traffic events over every second. Added: download limits per program (if they cannot run, traffic passes untouched and the status line says why).
- Added: download limits run through Windows Packet Filter (not bundled: "Install Windows Packet Filter…" on the Network by app status line downloads its official installer, checks it and runs it), covering every network adapter, VPNs included, and handing only the limited programs' packets to OmniControl; without it the download limit chips are greyed out and the status line says why.
- Changed: Resources is lighter: the sensor library opens only for GPU, disk or temperature readings and only for that hardware (updated at most once a second, drives every 5 s, even with a 100 ms gadget), the gadget and rules read only what they show or follow, the adapter list is built only while its menu is open, the download-limit driver opens only while a limited program has connections (ports looked at every 5 s until then), and start-up looks for left-over network rules only after a run that set some. Network by app no longer shows old speeds after it was closed. Fixed: the taskbar gadget could stay above a full-screen video where Windows would not let it into the taskbar; it now hides there until the video leaves full screen. The gadget label editor's "more…" link is gone ("+ icon" beside the label does the same).
- Setup and uninstall now close a running OmniControl themselves instead of failing on locked files, and "Start OmniControl" after setup works. They ask it to quit (one admin prompt when it runs as administrator), so its network rules, displays and sound are put back first, and end it by force only if it does not quit in time; uninstall also takes out network blocks a crashed run left (admin prompt).
- Changed: one slider design everywhere (Displays, Volume, Mouse, OSD, tray panel, effect editors): a 10 px rounded track with the accent fill, a small upright handle with a grip line, the value as a plain number beside it (still typed by double-click or Ctrl+Enter), a soft accent halo on hover and an accent ring on keyboard focus; ranges through zero (pan, gain) fill from a centre mark. Clicking anywhere on the bar moves the value there and keeps dragging; a double-click still resets, even if the mouse shifts a little. Slider cards are compact again (the Displays page's Hardware rows no longer leave large gaps).

- Added: a Resources page (System): live CPU, GPU, memory, hottest sensor, download and upload readings with sparklines (each a state for rules), a taskbar gadget beside the tray (right-click menu, Gadget settings, click actions), and Network by app: per-program traffic, upload limits (Windows throttle rules), blocks (Windows Firewall) and presets. Every limit, block and the gadget are actions.

- Changed: trimmed the code base. Removed the optional OmniControl APO (the Equalizer APO fork) and its advanced install, the bundled installer folders (Equalizer APO and VB-CABLE now open their download pages), the developer screenshot export, settings conversions for files from early pre-releases, and the old design notes and mock-ups. Equalizer APO support is unchanged.

- Changed: much smaller download (installed about 139 MB to 61 MB, Portable zip 55 to 25 MB, Setup 41 to 20 MB): the release trims unused parts of .NET, carries only the Windows part of Avalonia, uses Windows' own Segoe UI font instead of bundling Inter, and ships no debug symbols. Drawing keeps Avalonia's default (ANGLE over Direct3D, then software), so the ANGLE library is still shipped. The hang log now records a stall and its length without thread stacks; program icons are read without System.Drawing.

- Changed: lighter and calmer while idle. Less background work (the mixer reads programs every 10 s while no Volume page, FX window or tray panel is open, and devices only when Windows announces a change; the Resources sensors close after a minute unused; the touchpad watcher runs only while a mapping, rule or the Mouse page needs it; the foreground program is told by Windows instead of polled; Windows' pop-up is looked for only right after a change; brightness and USB pop-ups are watched only while shown in the OSD); less memory (the hidden window lets its page go after 30 s and gives freed memory back, normal process priority, fine timers only while a meter, graph, recording or pop-up is on screen); and the mixer and OSD settings and every log are written off the UI thread (logs roll over at 1 MB). The USB pop-up now waits for Windows' device notice to settle (about 2 s).

- Changed: the IR Loader uses several times less CPU with long impulse responses (a 20 s reverb: about an eighth of the work left on the audio thread) and spreads the work over several cores: the far part of the response is computed in larger blocks on a background worker. The sound and its zero added latency are unchanged.

## 0.2.1 (19 Nov 2026)

- Changed: the screen rotation suggested keys swap Left and Right: Ctrl+Alt+Right = Portrait, Ctrl+Alt+Left = Portrait (flipped). The Window title bar scroll gesture stays off by default.
- Fixed: searching could show "Something went wrong" and freeze the window (an endless layout loop in the results list); the results' editor column now takes a fixed share of the row instead of sizing itself from every result.
