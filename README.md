# BotReplay

A [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) plugin for CS2 that records your movement during [MatchZy](https://github.com/shobhit-pathak/MatchZy) practice and replays it on an enemy bot.

## Usage

Join T or CT and enter MatchZy practice with `.prac`. These commands require the `@css/root` permission:

- `.botrec` starts recording your movement and grenade inputs. You must be alive.
- `.botstop` finishes the recording.
- `.botplay` spawns an enemy bot and replays the recording from your recorded position, including grenade throws. If the bot dies, playback ends immediately. The bot is removed after playback or cancellation.
- `.botcancel` stops recording or playback.

Recordings are held in memory for the current map, up to two minutes. They are lost when the map changes, the plugin reloads or the server restarts. A completed recording replaces the previous one; cancelling or capturing no input keeps the previous recording. Recording ends if the player dies or disconnects.

The bot starts with the recorded knife, standard firearms and grenade types so it can replay switches such as knife, HE grenade, then AK-47. For each single-weapon slot, it equips the first recorded item in that slot and reports any additional items it cannot equip. Carry limits or changed surroundings may affect grenade playback. Fights and other interactions may also change the outcome.

The plugin reads the loaded MatchZy instance's practice flag and requests its practice bot through MatchZy's own bot manager. It refuses commands and stops active recording or replay when practice ends. If the needed MatchZy state is unavailable, it fails closed. This uses MatchZy 0.9.x internals and may need updating if they change.

## Import a take into a scenario

BotReplay 1.5.0 adds an optional `ExportScenarioRecordingV1(CCSPlayerController requester, string map)` method on the loaded plugin. A scenario plugin can call it on the game thread after `.botstop`. The caller must pass a human player with `@css/root` in MatchZy practice and the current map. The method returns a nullable tuple of four independent byte arrays from the latest completed take. In order, the arrays contain packed BotController v0.9.2 replay ticks (256 bytes each), subticks (32 bytes each), command frames (68 bytes each), and the original input history. The caller receives `null` if access checks fail or there is no completed take for that map. The same take remains available to `.botplay`.

## Install

Requires a Linux CS2 dedicated server with Metamod:Source, CounterStrikeSharp 1.0.379 or newer (.NET 10), and MatchZy. Download the latest `BotReplay-v*.zip` from [Releases](https://github.com/axel0806/botreplay/releases), extract it into the server's `game/csgo/` directory, and restart the server. The ZIP includes the matching BotController native Metamod plugin; do not also install its CounterStrikeSharp provider, which exposes separate replay commands outside MatchZy practice mode.

Run `meta list`, `bc_status`, and `css_botreplay_status` in the server console to check the installation. BotController relies on game signatures, which may need updating after a CS2 update.

## Build and package

Needs the .NET 10 SDK, `curl`, `unzip`, Python 3, and `sha256sum`:

```sh
dotnet build -c Release -o dist
./package.sh v1.5.0
```

The packaging script downloads BotController v0.9.2 for Linux, checks its checksum, and creates an installable ZIP under `dist/`. Install both components together and restart the server so BotReplay can bind to the native module loaded by Metamod. The source for the native binary is available upstream. The managed bindings copied under `vendor/` come from [CS2-Bot-Controller v0.9.0](https://github.com/XBribo/CS2-Bot-Controller/tree/v0.9.0). [BotController v0.9.2](https://github.com/XBribo/CS2-Bot-Controller/tree/v0.9.2)

## License

[AGPL-3.0](LICENSE). BotController is by XBribo and its contributors; its original licenses are included under `vendor/`.
