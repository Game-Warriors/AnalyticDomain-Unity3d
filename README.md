# Analytic Domain for Unity

Analytic Domain gives your game one API for sending analytics to multiple providers. Register the providers you use, then send events from gameplay code through `IAnalytic`. Each event goes to the registered handlers that implement its interface.

## Install

The package ID is `com.gamewarriors.analyticsystem`. The runtime source uses C# 8 syntax, and the steps below use Unity 6. Check your provider SDK's Unity and platform requirements separately.

Open **Window > Package Manager** in Unity and choose the installation source.

- For a local checkout, choose **Install package from disk** and select the checkout's [package.json](package.json). If the package is already under your project's `Assets` folder, use that copy.
- For a published Git revision, choose **Install package from git URL** and enter `https://github.com/Game-Warriors/AnalyticDomain-Unity3d.git#<tag-or-commit>`. Replace `<tag-or-commit>` with a revision that contains the package version you want.

[Unity's local package guide](https://docs.unity3d.com/6000.0/Documentation/Manual/upm-ui-local.html) · [Unity's Git package guide](https://docs.unity3d.com/6000.0/Documentation/Manual/upm-ui-giturl.html)

## Enable a provider

1. Install and configure the provider's Unity SDK.
2. Use an editable package checkout for assembly changes. If the SDK has its own assembly definition, add it to **Assembly Definition References** in [GameWarriors.AnalyticDomain.Sample.asmdef](Samples/GameWarriors.AnalyticDomain.Sample.asmdef). If the SDK's scripts compile into `Assembly-CSharp`, move the adapter and its startup code into an `Assets` folder outside any assembly definition.
3. In **Project Settings > Player > Other Settings > Script Compilation**, add the provider's **Scripting Define Symbol** for each build target where you use it. From your own assembly definitions, reference `GameWarriors.AnalyticDomain.Runtime` to use the API and `GameWarriors.AnalyticDomain.Sample` to construct a bundled handler.

| Provider | Scripting define | Sample handler | Events |
| --- | --- | --- | --- |
| Firebase | `FIREBASE` | [FirebaseAnalyticHandler](Samples/FirebaseAnalyticHandler.cs) | Custom, shop, level, resource |
| AppsFlyer | `APPS_FLYER` | [AppsFlyerAnalyticHandler](Samples/AppsFlyerAnalyticHandler.cs) | Custom, shop |
| AppMetrica | `APPMETRICA` | [AppMetricaAnalyticHandler](Samples/AppMetricaAnalyticHandler.cs) | Custom, shop, level, resource |
| GameAnalytics | `GAME_ANALYTICS` | [GameAnalyticHandler](Samples/GameAnalyticHandler.cs) | Custom, shop, level, resource, tutorial, engagement |
| Metrix | `METRIX` | [MetrixAnalyticHandler](Samples/MetrixAnalyticHandler.cs) | SDK initialization |

- **Firebase** requires Firebase Unity SDK 12.4 or later for the sample's item payloads. Configure Firebase for your app and leave the sample's `DEVELOPMENT` define unset when testing its dependency check and startup event. [Firebase setup](https://firebase.google.com/docs/unity/setup) · [Firebase Unity SDK release notes](https://github.com/firebase/firebase-unity-sdk/blob/main/docs/readme.md#1240)
- **AppsFlyer** uses the 6.x `initSDK`, `startSDK`, and `sendEvent` APIs. Adapt the handler if your project uses the 7.x SDK. [AppsFlyer Unity plugin](https://github.com/AppsFlyerSDK/appsflyer-unity-plugin)
- **AppMetrica** uses the legacy Unity plugin with `AppMetrica.Instance`. [Legacy AppMetrica Unity plugin](https://github.com/yandexmobile/metrica-plugin-unity)
- **Metrix** currently references a missing `AnalyticProvider.Metrix` member. Set the sample's `AnalyticType` to return `"Metrix"` in your editable copy before enabling `METRIX`.

## Initialize analytics

After setting up Firebase and enabling `FIREBASE`, save this script as `AnalyticsBootstrap.cs` and attach it to a GameObject in your startup scene. Add other configured handlers to the same `AnalyticsConfig` to send events to multiple providers.

```csharp
using System;
using GameWarriors.AnalyticDomain.Abstraction;
using GameWarriors.AnalyticDomain.Core;
using GameWarriors.AnalyticDomain.Extension;
using Managements.Handlers.Analytics;
using UnityEngine;

public sealed class AnalyticsBootstrap : MonoBehaviour
{
    public IAnalytic Analytics { get; private set; }

    private async void Start()
    {
        try
        {
            var system = new AnalyticSystem(new AnalyticsConfig(
                new FirebaseAnalyticHandler("app_started")));

            await system.WaitForLoading();
            Analytics = system;
            Analytics.CustomEvent("analytics_ready");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
        }
    }

    private sealed class AnalyticsConfig : IAnalyticConfig
    {
        public IAnalyticHandler[] AnalyticHandlers { get; }

        public AnalyticsConfig(params IAnalyticHandler[] handlers)
        {
            AnalyticHandlers = handlers;
        }
    }
}
```

Check the Unity Console for SDK initialization errors and verify that `analytics_ready` arrives in your provider's debug tools on a supported device. Use the `Analytics` instance after initialization.

In a Unity coroutine, use the same task-based loader and yield frames until it completes. The current `WaitForLoadingCoroutine()` yields each handler's `IEnumerable` directly, so the task-based path ensures asynchronous initialization is awaited.

```csharp
private System.Collections.IEnumerator LoadAnalytics(AnalyticSystem system)
{
    var loading = system.WaitForLoading();
    while (!loading.IsCompleted)
        yield return null;

    loading.GetAwaiter().GetResult();
}
```

## Send events

Import `GameWarriors.AnalyticDomain.Extension` and use the initialized `IAnalytic` instance. Custom event values implement `IConvertible`, which includes strings, numbers, and booleans. Use `GameWarriors.AnalyticDomain.Constants` for the provider IDs.

```csharp
analytics.CustomEvent("settings_opened");
analytics.CustomEvent("reward_claimed", ("source", "daily"), ("amount", 100));
analytics.CustomEvent("level_retry", "level", 1, analyticType: AnalyticProvider.Firebase);

analytics.StartLevelEvent("forest_01", 1);
analytics.CompleteLevelEvent("forest_01", 1, score: 250);

analytics.OpenShop("main_menu");
analytics.ShopPackClick("coins_100", "100 Coins");
```

Call the purchase methods from the matching store callbacks. Use `PurchaseStartSuccess` or `PurchaseStartFailed` for the start outcome, then `PurchaseSuccessResult` or `PurchaseFailedResult` for the store result. Call `PurchaseComplete` once per confirmed transaction using the store's SKU, pack name, ISO currency code, localized price, and transaction ID. The samples that report revenue do so at completion.

## Add your own provider

Implement [IAnalyticHandler](Runtime/Abstraction/IAnalyticHandler.cs) with a stable string `AnalyticType`, `Loading()`, `LoadingEnumerable()`, and `SetABTestTag()`. Then implement the [event interfaces](Runtime/Abstraction) your adapter supports, such as `ICustomAnalytic`, `ILevelAnalytic`, or `IShopAnalytic`. Add the adapter to `IAnalyticConfig.AnalyticHandlers`.

[AnalyticExtension.cs](Runtime/Extension/AnalyticExtension.cs) lists the dispatch helpers for custom events, levels, quests, ads, shop, and resources. Tutorial and engagement handlers are available through `IAnalytic.TutorialAnalytics` and `IAnalytic.EngagementAnalytics`.

See the [changelog](CHANGELOG.md) for release history and the [license](LICENSE) for distribution terms.
