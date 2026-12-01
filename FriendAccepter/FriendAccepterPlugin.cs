using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ArchiSteamFarm.Core;
using ArchiSteamFarm.Helpers.Json;
using ArchiSteamFarm.Plugins.Interfaces;
using ArchiSteamFarm.Steam;
using JetBrains.Annotations;

namespace FriendAccepter;

[Export(typeof(IPlugin))]
[UsedImplicitly]
internal sealed class FriendAccepterPlugin : IASF, IBotFriendRequest, IGitHubPluginUpdates {
	private FriendAccepterConfig Config = new();

#if ASF_V6
	public Task OnLoaded() {
#else
	public Task OnLoaded(CancellationToken cancellationToken = default) {
#endif
		ASF.ArchiLogger.LogGenericInfo($"{Name} by {RepositoryName} | Support & source code: https://github.com/{RepositoryName}");

		return Task.CompletedTask;
	}

	public string Name => nameof(FriendAccepter);
	public string RepositoryName => "UpDownLeftDie/FriendAccepter";
	public Version Version => Assembly.GetExecutingAssembly().GetName().Version ?? throw new InvalidOperationException(nameof(Version));

#if ASF_V6
	public Task OnASFInit(IReadOnlyDictionary<string, JsonElement>? additionalConfigProperties = null) {
#else
	public Task OnASFInit(IReadOnlyDictionary<string, JsonElement>? additionalConfigProperties = null, CancellationToken cancellationToken = default) {
#endif
		if (additionalConfigProperties == null) {
			return Task.CompletedTask;
		}

		foreach ((string configProperty, JsonElement configValue) in additionalConfigProperties) {
			if (configProperty != Name) {
				continue;
			}

			FriendAccepterConfig? config;

			try {
				config = configValue.ToJsonObject<FriendAccepterConfig>();
			} catch (Exception e) {
				ASF.ArchiLogger.LogGenericException(e);
				ASF.ArchiLogger.LogGenericWarning($"{Name} config is invalid; continuing with accept-all behavior.");

				return Task.CompletedTask;
			}

			if (config == null) {
				ASF.ArchiLogger.LogGenericWarning($"{Name} config could not be parsed; continuing with accept-all behavior.");

				return Task.CompletedTask;
			}

			Config = config;

			if (!Config.EnabledBots.IsEmpty && !Config.DisabledBots.IsEmpty) {
				ASF.ArchiLogger.LogGenericWarning($"{Name} has both {nameof(FriendAccepterConfig.EnabledBots)} and {nameof(FriendAccepterConfig.DisabledBots)} set; using opt-in ({nameof(FriendAccepterConfig.EnabledBots)}) and ignoring {nameof(FriendAccepterConfig.DisabledBots)}.");
			}

			if (!Config.EnabledBots.IsEmpty) {
				ASF.ArchiLogger.LogGenericInfo($"{Name} opt-in mode: accepting for bots [{string.Join(", ", Config.EnabledBots)}].");
			} else if (!Config.DisabledBots.IsEmpty) {
				ASF.ArchiLogger.LogGenericInfo($"{Name} opt-out mode: skipping bots [{string.Join(", ", Config.DisabledBots)}].");
			}

			break;
		}

		return Task.CompletedTask;
	}

#if ASF_V6
	public Task<bool> OnBotFriendRequest(Bot bot, ulong steamID) => Task.FromResult(ShouldAccept(bot));
#else
	public Task<bool> OnBotFriendRequest(Bot bot, ulong steamID, CancellationToken cancellationToken = default) => Task.FromResult(ShouldAccept(bot));
#endif

	private bool ShouldAccept(Bot bot) {
		ArgumentNullException.ThrowIfNull(bot);

		if (!Config.EnabledBots.IsEmpty) {
			return ContainsBot(Config.EnabledBots, bot.BotName);
		}

		if (!Config.DisabledBots.IsEmpty) {
			return !ContainsBot(Config.DisabledBots, bot.BotName);
		}

		return true;
	}

	private static bool ContainsBot(ImmutableHashSet<string> botNames, string botName) =>
		botNames.Contains(botName, StringComparer.OrdinalIgnoreCase);
}
