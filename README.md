# Shang-Rings

A 2D top-down action game made in Unity. You throw rings at enemies, survive waves, and collect rewards.
It was started for a game jam (the old name was Rebound Rumble).

## How to play

- Move with WASD or the arrow keys
- Throw rings with the mouse (hold to keep throwing)
- Shift = dash
- Ctrl = fly over things (not over the edge of the map)
- Guard and the other skills have cooldowns, so don't spam them
- Kill enemies to fill the chest in the middle, then walk into it to get your rewards
- On phones there are on-screen buttons for everything

## Co-op

Two players can play together online. One person hosts and the other joins.
Each player has their own hearts. If you go down your partner can revive you.
The host is gold and the guest is blue.
The small server for it is in `multiplayer-server/`.

## Run it

1. Open the project in Unity 6 (6000.6.9f1)
2. Open `Assets/Scenes/GameScene.unity`
3. Press Play

## Folders

- `Assets/Scripts` - game code
- `Assets/Editor` - build helpers
- `multiplayer-server` - the co-op server
- `Branding` - logo and cover images

## Status

Still being worked on, so some things are rough or unfinished.
