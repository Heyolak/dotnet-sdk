namespace Heyolak;

/// <summary>What the user owns.</summary>
/// <param name="AppUserId">The customer in the Panel.</param>
/// <param name="ExternalUserId">The user id given to <see cref="HeyolakSdk.IdentifyAsync"/>.</param>
/// <param name="Items">One for each feature the user owns, or owned.</param>
/// <param name="IsFromCache"><c>true</c> when the server could not be asked and this is its last good answer.</param>
public sealed record Entitlements(
    string? AppUserId,
    string? ExternalUserId,
    [property: System.Text.Json.Serialization.JsonPropertyName("entitlements")] IReadOnlyList<Entitlement> Items,
    bool IsFromCache)
{
    /// <summary>Whether a feature is unlocked, by its key (<c>"pro"</c>), never by a product id.</summary>
    public bool IsActive(string key) => Items.Any(e => e.Key == key && e.IsActive);
}

/// <summary>One feature.</summary>
/// <param name="Key">The thing to check.</param>
/// <param name="IsActive">Whether it is unlocked now.</param>
/// <param name="ExpiresAt"><c>null</c> when it does not end.</param>
/// <param name="AutoRenews"><c>false</c> with a later <paramref name="ExpiresAt"/>: cancelled, not ended yet.</param>
/// <param name="RemainingQuantity">Consumables only.</param>
/// <param name="Source"><c>Purchase</c> or <c>Grant</c>.</param>
/// <param name="Environment"><c>Production</c> or <c>Sandbox</c>.</param>
/// <param name="ProductIds">The products that gave it.</param>
/// <param name="Platforms">Where it was bought.</param>
public sealed record Entitlement(
    string Key,
    bool IsActive,
    DateTimeOffset? ExpiresAt,
    bool? AutoRenews,
    int? RemainingQuantity,
    string? Source,
    string? Environment,
    IReadOnlyList<string> ProductIds,
    IReadOnlyList<string> Platforms);

/// <summary>What the app sells on this platform.</summary>
/// <param name="ApplicationId">The app's id in the Panel.</param>
/// <param name="Platform"><c>iOS</c> or <c>Android</c>.</param>
/// <param name="Products">In the order to show them.</param>
/// <param name="IsFromCache"><c>true</c> when the server could not be asked and this is its last good answer.</param>
public sealed record Offerings(
    string ApplicationId, string Platform, IReadOnlyList<OfferedProduct> Products, bool IsFromCache);

/// <summary>One product.</summary>
/// <param name="ProductId">The store's id for it.</param>
/// <param name="DisplayName">Its name in the Panel.</param>
/// <param name="Description">Its description in the Panel.</param>
/// <param name="Type"><c>Consumable</c>, <c>NonConsumable</c>, <c>AutoRenewableSubscription</c> or <c>NonRenewingSubscription</c>.</param>
/// <param name="EntitlementKey">What buying it unlocks.</param>
/// <param name="BasePrice">For sorting and badges only. Show the user the store's own price.</param>
/// <param name="BaseCurrency">The currency of <paramref name="BasePrice"/>.</param>
/// <param name="BaseRegion">The country of <paramref name="BasePrice"/>.</param>
/// <param name="SubscriptionDurationDays">Length of the subscription.</param>
/// <param name="FreeTrialDurationDays">Length of the free trial.</param>
/// <param name="SubscriptionGroup">Subscriptions a user can switch between.</param>
/// <param name="SubscriptionGroupLevel">1 is the highest.</param>
/// <param name="Localizations">Its texts by language.</param>
public sealed record OfferedProduct(
    string ProductId,
    string DisplayName,
    string? Description,
    string Type,
    string? EntitlementKey,
    decimal BasePrice,
    string BaseCurrency,
    string BaseRegion,
    int? SubscriptionDurationDays,
    int? FreeTrialDurationDays,
    string? SubscriptionGroup,
    int? SubscriptionGroupLevel,
    IReadOnlyList<ProductLocalization> Localizations);

/// <summary>A product's texts in one language.</summary>
/// <param name="Locale">Such as <c>en-US</c>.</param>
/// <param name="Name">The product's name.</param>
/// <param name="Description">The product's description.</param>
/// <param name="IsDefault">Use this one when the user's language is missing.</param>
public sealed record ProductLocalization(string Locale, string Name, string? Description, bool IsDefault);

/// <summary>A device that push can reach.</summary>
/// <param name="DeviceId">The device in the Panel.</param>
/// <param name="AppUserId">The customer in the Panel; purchases attach to it.</param>
public sealed record RegisteredDevice(string DeviceId, string AppUserId);
