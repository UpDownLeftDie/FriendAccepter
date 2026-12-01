using System;
using System.Composition;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using ArchiSteamFarm.Core;
using ArchiSteamFarm.Plugins.Interfaces;
using ArchiSteamFarm.Steam;
using JetBrains.Annotations;

namespace FriendAccepter;

[Export(typeof(IPlugin))]
[UsedImplicitly]
internal sealed class FriendAccepterPlugin : IBotFriendRequest, IGitHubPluginUpdates {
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
	public Task<bool> OnBotFriendRequest(Bot bot, ulong steamID) => Task.FromResult(true);
#else
	public Task<bool> OnBotFriendRequest(Bot bot, ulong steamID, CancellationToken cancellationToken = default) => Task.FromResult(true);
#endif
}
