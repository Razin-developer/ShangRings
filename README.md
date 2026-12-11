# Shang-Rings

A real perfect game inspired by inspired from Shang-Chi from Marvel. use rings that rebouds.
A 2D top-down action game made in Unity. You throw rings at enemies, survive waves, and collect rewards.
It was started for a haven game jam (the old name was Rebound Rumble).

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

## Scenes

`GameScene` is the main scene (the world, player, enemies). It is always loaded.
Each menu screen is its own scene that opens on top of it:

- `SplashScene` - intro
- `LoadingScene` - preloads art and sounds
- `LoginScene` - sign in / register / play offline
- `HomeScene` - main menu
- `LeaderboardScene`
- `SettingsScene`
- `CoopLobbyScene` - rooms and friends for co-op

`SceneFlow` opens and closes them, and all of them are in Build Settings (menu: SHANG-RINGS > 1. Add scenes to Build Settings).
Story, tutorial and the pause/game over screens are still part of the main scene.

## Folders

- `Assets/Scripts` - game code
- `Assets/Editor` - build helpers
- `multiplayer-server` - the co-op server
- `Branding` - logo and cover images

## Status

Still being worked on, so some things are rough or unfinished.

## AI Usage

In this project, I just only used AI for making me the what I connect the my AI agent Claude to know to do what exactly next, like to where to click, to where to add next code, or not suggesting the real code itself. That's the rule set between me and my Claude, and the else is the song, the background song and assets have been suggested by the AI itself. I have been chatting with it and finding out the assets I needed and not directly use. And I have learned this skills of game development with using AI, and I just like to make the game just by coding, and I don't I like the the UI for me is very hard. I don't like it really.

## Credits

**Art pack**
- tiles, props, trees, grass, stairs, walls and the chest: [Pixel Art Top Down - Basic](https://assetstore.unity.com/packages/2d/environments/pixel-art-top-down-basic-187605) by Cainos ([itch.io page](https://cainos.itch.io/pixel-art-top-down-basic), [docs](https://docs.cainos.net/pixel-art-top-down-basic)). Free, Unity Asset Store licence.

**Font**
- [press start 2p font](https://fonts.google.com/specimen/Press+Start+2P) by CodeMan38.

**Made it**
- characters, enemies, rings and UI elements
- logo and cover
- forgot to add the game itself

**Story narration**
- voice generated with [ElevenLabs](https://elevenlabs.io) only this ai asset, where i just added for a fun. and the haven conductor's knowledge, i think of removing it, but on development after haven i forgot to delete it as i loved it in. but the main things its story not on game.

**Tools**
- unity 6, literally made my pc a cooker.
- co-op uses a small nodejs websocket server and webRTC with google's public STUN server
- coding on Jetbrains rider.


