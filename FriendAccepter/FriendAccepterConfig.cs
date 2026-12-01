using System.Collections.Immutable;
using System.Text.Json.Serialization;
using ArchiSteamFarm.Helpers.Json;

namespace FriendAccepter;

internal sealed class FriendAccepterConfig {
	[JsonDisallowNull]
	[JsonInclude]
	public ImmutableHashSet<string> EnabledBots { get; private init; } = [];

	[JsonDisallowNull]
	[JsonInclude]
	public ImmutableHashSet<string> DisabledBots { get; private init; } = [];

	[JsonConstructor]
	internal FriendAccepterConfig() { }
}
