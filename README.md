# FriendAccepter

Simple [ArchiSteamFarm](https://github.com/JustArchiNET/ArchiSteamFarm) plugin for accepting all friend invites.

Fork of [ezhevita/FriendAccepter](https://github.com/ezhevita/FriendAccepter), maintained for current ASF releases.

## How to use

1. Download the zip that matches your ASF major version from [Releases](https://github.com/UpDownLeftDie/FriendAccepter/releases):
   - `FriendAccepter-V6.zip` for ASF V6
   - `FriendAccepter-V7.zip` for ASF V7
2. Unpack it into a subdirectory under ASF's `plugins` directory
3. Restart ASF

## Configuration

Optional. Add a `FriendAccepter` object to `config/ASF.json`. With no config (or empty lists), the plugin accepts invites for every bot.

Use **either** opt-in or opt-out — not both.

**Opt-in** — only these bots auto-accept:

```json
"FriendAccepter": {
  "EnabledBots": ["Main", "Alt1"]
}
```

**Opt-out** — all bots auto-accept except these:

```json
"FriendAccepter": {
  "DisabledBots": ["TradeBot"]
}
```

Bot names match the ASF bot config file names (`config/<BotName>.json`). If both lists are set, opt-in wins and `DisabledBots` is ignored (a warning is logged).

## Automatic updates

This plugin implements `IGitHubPluginUpdates`. With plugin updates enabled in ASF, the correct zip is selected from each release based on the running (or target) ASF version, including the V6 → V7 transition.
