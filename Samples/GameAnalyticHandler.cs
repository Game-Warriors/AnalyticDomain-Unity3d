#if GAME_ANALYTICS
using GameAnalyticsSDK;
using GameWarriors.AnalyticDomain.Abstraction;
using GameWarriors.AnalyticDomain.Constants;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace Managements.Handlers.Analytics
{
    public class GameAnalyticHandler : IAnalyticHandler, ICustomAnalytic, IEngagementAnalytic, IShopAnalytic, ITutorialAnalytic, ILevelAnalytic, IResourceAnalytic
    {
        public string AnalyticType => AnalyticProvider.GameAnalytics;

        public GameAnalyticHandler(string startAnalyticEvent)
        {
            GameAnalytics.Initialize();
            if (!string.IsNullOrEmpty(startAnalyticEvent))
                GameAnalytics.NewDesignEvent(startAnalyticEvent);
        }

        Task IAnalyticHandler.Loading()
        {
            return Task.CompletedTask;
        }

        IEnumerable IAnalyticHandler.LoadingEnumerable()
        {
            yield break;
        }

        void IAnalyticHandler.SetABTestTag(string abTestTag)
        {
            GameAnalytics.SetCustomDimension01(abTestTag);
        }

        void ICustomAnalytic.CustomEvent(string eventName)
        {
            GameAnalytics.NewDesignEvent(eventName);
        }

        void ICustomAnalytic.CustomEvent<T1>(string eventName, string param1Name, T1 param1)
        {
            string eventId = param1 is float || param1 is double ? eventName : $"{eventName}:{param1}";
            LogDesignEvent(eventId, (param1Name, param1));
        }

        void ICustomAnalytic.CustomEvent<T1, T2>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2)
        {
            LogDesignEvent($"{eventName}:{param1}:{param2}", (param1Name, param1), (param2Name, param2));
        }

        void ICustomAnalytic.CustomEvent<T1, T2, T3>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2, string param3Name, T3 param3)
        {
            LogDesignEvent(eventName, (param1Name, param1), (param2Name, param2), (param3Name, param3));
        }

        void ICustomAnalytic.CustomEvent<T1, T2, T3, T4>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2, string param3Name, T3 param3, string param4Name, T4 param4)
        {
            LogDesignEvent(eventName, (param1Name, param1), (param2Name, param2), (param3Name, param3), (param4Name, param4));
        }

        void ICustomAnalytic.CustomEvent(string eventName, params (string paramName, IConvertible param)[] items)
        {
            LogDesignEvent(eventName, items);
        }

        private static void LogDesignEvent(string eventName, params (string paramName, IConvertible param)[] items)
        {
            var fields = new Dictionary<string, object>(items.Length);
            foreach (var item in items)
            {
                object value = item.param;
                if (item.param == null || item.param is bool || item.param is char || item.param is DateTime || item.param is Enum)
                    value = Convert.ToString(item.param, CultureInfo.InvariantCulture);

                fields[item.paramName] = value;
            }

            GameAnalytics.NewDesignEvent(eventName, fields);
        }

        void ILevelAnalytic.StartLevel(string levelId, int levelIndex, int? score)
        {
            LogLevelEvent(GAProgressionStatus.Start, levelId, levelIndex, score);
        }

        void ILevelAnalytic.LevelCompleted(string levelId, int levelIndex, int? score)
        {
            LogLevelEvent(GAProgressionStatus.Complete, levelId, levelIndex, score);
        }

        void ILevelAnalytic.LevelFailed(string levelId, int levelIndex, int? score)
        {
            LogLevelEvent(GAProgressionStatus.Fail, levelId, levelIndex, score);
        }

        private static void LogLevelEvent(GAProgressionStatus status, string levelId, int levelIndex, int? score)
        {
            string index = levelIndex.ToString(CultureInfo.InvariantCulture);
            if (score.HasValue)
                GameAnalytics.NewProgressionEvent(status, levelId, index, score.Value);
            else
                GameAnalytics.NewProgressionEvent(status, levelId, index);
        }

        void ITutorialAnalytic.StartTutorial(string tutorialKey, string levelId, int levelIndex)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start,
                $"Tutorial_{tutorialKey}", levelId, levelIndex.ToString(CultureInfo.InvariantCulture));
        }

        void ITutorialAnalytic.CompleteTutorial(string tutorialKey, string levelId, int levelIndex)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete,
                $"Tutorial_{tutorialKey}", levelId, levelIndex.ToString(CultureInfo.InvariantCulture));
        }

        public void OnMusicClicked(bool value, string location)
        {
            GameAnalytics.NewDesignEvent($"Music:{location}:{(value ? "On" : "Off")}");
        }

        public void OnEffectClicked(bool value, string location)
        {
            GameAnalytics.NewDesignEvent($"Sound:{location}:{(value ? "On" : "Off")}");
        }

        void IEngagementAnalytic.FriendHelpClicked(string location)
        {
            GameAnalytics.NewDesignEvent($"Help:{location}:Touched");
        }

        void IEngagementAnalytic.RateUsClicked(string location)
        {
            GameAnalytics.NewDesignEvent($"Rate:{location}:Touched");
        }

        void IEngagementAnalytic.InvideFriendClicked(string location)
        {
            GameAnalytics.NewDesignEvent($"Share:{location}:Touched");
        }

        void IEngagementAnalytic.ReferralUser()
        {
            GameAnalytics.NewDesignEvent("ReferralUser");
        }

        void IEngagementAnalytic.FreeCoinsClick(string type)
        {
            GameAnalytics.NewDesignEvent($"FreeCoin:{type}:Touched");
        }

        void IEngagementAnalytic.VideoAdClick(string location)
        {
            GameAnalytics.NewDesignEvent($"VideoAd:{location}:Touched");
        }

        void IEngagementAnalytic.WatchVideoAd(string location)
        {
            GameAnalytics.NewDesignEvent($"VideoAd:{location}:Watched");
        }

        void IEngagementAnalytic.InviteClick(string location)
        {
            GameAnalytics.NewDesignEvent($"InviteButton:{location}:Touched");
        }

        void IEngagementAnalytic.DailyReward(string type)
        {
            GameAnalytics.NewDesignEvent($"DailyReward:{type}");
        }

        void IShopAnalytic.ShopOpen(string placement)
        {
            GameAnalytics.NewDesignEvent($"ShopOpen:{placement}");
        }

        void IShopAnalytic.ShopPackClick(string sku, string packName)
        {
            LogDesignEvent($"PackClick:{sku}", ("pack_name", packName));
        }

        void IShopAnalytic.PurchaseStartSuccess(string sku, string packName, string currency, double price, string orderId)
        {
            LogDesignEvent("PurchaseStartSuccess", ("sku", sku), ("pack_name", packName),
                ("currency", currency), ("price", price), ("order_id", orderId));
        }

        void IShopAnalytic.PurchaseStartFailed(string sku, string packName, string reason)
        {
            LogDesignEvent("PurchaseStartFailed", ("sku", sku), ("pack_name", packName), ("reason", reason));
        }

        void IShopAnalytic.PurchaseSuccessResult(string sku, string packName, string currency, double price, string orderId)
        {
            LogDesignEvent("PurchaseSuccessResult", ("sku", sku), ("pack_name", packName),
                ("currency", currency), ("price", price), ("order_id", orderId));
        }

        void IShopAnalytic.PurchaseFailedResult(string sku, string packName, string currency, double price, string orderId, string reason)
        {
            LogDesignEvent("PurchaseFailedResult", ("sku", sku), ("pack_name", packName),
                ("currency", currency), ("price", price), ("order_id", orderId), ("reason", reason));
        }

        void IShopAnalytic.PurchaseComplete(string sku, string packName, string currency, double price, string orderId)
        {
            int amountInCents = (int)Math.Round((decimal)price * 100m, MidpointRounding.AwayFromZero);
            GameAnalytics.NewBusinessEvent(currency, amountInCents, packName, sku, "Shop",
                new Dictionary<string, object> { { "order_id", orderId } });
        }

        void IResourceAnalytic.EarnCurrency(string currencyType, int count, string earnType, string gainType)
        {
            GameAnalytics.NewResourceEvent(GAResourceFlowType.Source, currencyType, count, earnType, gainType);
        }

        void IResourceAnalytic.SpendCurrency(string currencyType, int count, string spendType, string spendMeta)
        {
            GameAnalytics.NewResourceEvent(GAResourceFlowType.Sink, currencyType, count, spendType, spendMeta);
        }
    }
}
#endif
