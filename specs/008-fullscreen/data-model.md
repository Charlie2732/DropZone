# Data Model: Fullscreen and Centered Heading

Nothing is saved between visits.

## BrowserDisplay (facts from the browser, once per visit)

| Field | Type | Meaning |
|-------|------|---------|
| CanFullscreen | bool | The page can be made fullscreen |
| IsIPhone | bool | iPhone or iPod |
| FromHomeScreen | bool | Opened as a home screen app |

## FullscreenOffer

| Value | Button | Press or F |
|-------|--------|-----------|
| None | not shown | nothing |
| Toggle | shown | enter or leave fullscreen |
| HomeScreenHelp | shown | open the help panel |

Order of decision: FromHomeScreen → None; CanFullscreen → Toggle; IsIPhone → HomeScreenHelp;
otherwise None. Before the facts have arrived the offer is None.

## Page state

- `IsFullscreen` (bool): set only from the browser's reports.

## GameSession additions

| Member | Meaning |
|--------|---------|
| HelpOpen | The help panel is shown |
| (private) paused by help | Closing must resume |

| From | Event | To | Sound |
|------|-------|----|-------|
| running game, closed | OpenHelp | paused, open | as pause |
| paused by help, open | CloseHelp | running, closed | as resume |
| paused by player, open or closed | OpenHelp / CloseHelp | still paused | none |
| title or game over, closed | OpenHelp / CloseHelp | only HelpOpen changes | none |
| splash | OpenHelp | unchanged | none |
