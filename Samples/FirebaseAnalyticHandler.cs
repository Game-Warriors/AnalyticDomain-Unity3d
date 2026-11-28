#if FIREBASE
using Firebase;
using Firebase.Analytics;
using GameWarriors.AnalyticDomain.Abstraction;
using GameWarriors.AnalyticDomain.Constants;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

namespace Managements.Handlers.Analytics
{
    public class FirebaseAnalyticHandler : IAnalyticHandler, ILevelAnalytic, IShopAnalytic, IResourceAnalytic, ICustomAnalytic
    {
        private readonly string _startAnalyticEvent;
#if !DEVELOPMENT
        private Task _loadingTask;
#endif

        public string AnalyticType => AnalyticProvider.Firebase;

        public FirebaseAnalyticHandler(string startAnalyticEvent)
        {
            _startAnalyticEvent = startAnalyticEvent;
        }

        Task IAnalyticHandler.Loading()
        {
#if DEVELOPMENT
            return Task.CompletedTask;
#else
            return _loadingTask ?? (_loadingTask = InitializeAsync());
#endif
        }

        IEnumerable IAnalyticHandler.LoadingEnumerable()
        {
            Task loading = ((IAnalyticHandler)this).Loading();
            while (!loading.IsCompleted)
                yield return null;

            loading.GetAwaiter().GetResult();
        }

        private async Task InitializeAsync()
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
            {
                Debug.LogError($"Could not resolve Firebase dependencies: {status}");
                return;
            }

            FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
            if (!string.IsNullOrEmpty(_startAnalyticEvent))
                FirebaseAnalytics.LogEvent(_startAnalyticEvent);
        }

        void IAnalyticHandler.SetABTestTag(string abTestTag)
        {
        }

        void ICustomAnalytic.CustomEvent(string eventName)
        {
            FirebaseAnalytics.LogEvent(eventName);
        }

        void ICustomAnalytic.CustomEvent<T1>(string eventName, string param1Name, T1 param1)
        {
            LogCustomEvent(eventName, (param1Name, param1));
        }

        void ICustomAnalytic.CustomEvent<T1, T2>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2)
        {
            LogCustomEvent(eventName, (param1Name, param1), (param2Name, param2));
        }

        void ICustomAnalytic.CustomEvent<T1, T2, T3>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2, string param3Name, T3 param3)
        {
            LogCustomEvent(eventName, (param1Name, param1), (param2Name, param2), (param3Name, param3));
        }

        void ICustomAnalytic.CustomEvent<T1, T2, T3, T4>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2, string param3Name, T3 param3, string param4Name, T4 param4)
        {
            LogCustomEvent(eventName, (param1Name, param1), (param2Name, param2), (param3Name, param3), (param4Name, param4));
        }

        void ICustomAnalytic.CustomEvent(string eventName, params (string paramName, IConvertible param)[] items)
        {
            LogCustomEvent(eventName, items);
        }

        private static void LogCustomEvent(string eventName, params (string paramName, IConvertible param)[] items)
        {
            var parameters = new Parameter[items.Length];
            for (int i = 0; i < items.Length; i++)
                parameters[i] = CreateParameter(items[i].paramName, items[i].param);

            FirebaseAnalytics.LogEvent(eventName, parameters);
        }

        private static Parameter CreateParameter(string name, IConvertible value)
        {
            switch (value?.GetTypeCode())
            {
                case TypeCode.Byte:
                case TypeCode.SByte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                    return new Parameter(name, value.ToInt64(CultureInfo.InvariantCulture));
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                    return new Parameter(name, value.ToDouble(CultureInfo.InvariantCulture));
                default:
                    return new Parameter(name, Convert.ToString(value, CultureInfo.InvariantCulture));
            }
        }

        void IShopAnalytic.ShopOpen(string placement)
        {
            LogCustomEvent(FirebaseAnalytics.EventScreenView,
                (FirebaseAnalytics.ParameterScreenName, "Shop"), ("placement", placement));
        }

        void IShopAnalytic.ShopPackClick(string sku, string packName)
        {
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAddToCart, CreatePurchaseItem(sku, packName));
        }

        void IShopAnalytic.PurchaseStartSuccess(string sku, string packName, string currency, double price, string orderId)
        {
            LogCustomEvent("purchase_start_success",
                (FirebaseAnalytics.ParameterItemID, sku), (FirebaseAnalytics.ParameterItemName, packName),
                (FirebaseAnalytics.ParameterCurrency, currency), (FirebaseAnalytics.ParameterPrice, price),
                (FirebaseAnalytics.ParameterTransactionID, orderId));
        }

        void IShopAnalytic.PurchaseStartFailed(string sku, string packName, string reason)
        {
            LogCustomEvent("purchase_start_failed",
                (FirebaseAnalytics.ParameterItemID, sku), (FirebaseAnalytics.ParameterItemName, packName), ("reason", reason));
        }

        void IShopAnalytic.PurchaseSuccessResult(string sku, string packName, string currency, double price, string orderId)
        {
            LogCustomEvent("purchase_success_result",
                (FirebaseAnalytics.ParameterItemID, sku), (FirebaseAnalytics.ParameterItemName, packName),
                (FirebaseAnalytics.ParameterCurrency, currency), (FirebaseAnalytics.ParameterPrice, price),
                (FirebaseAnalytics.ParameterTransactionID, orderId));
        }

        void IShopAnalytic.PurchaseFailedResult(string sku, string packName, string currency, double price, string orderId, string reason)
        {
            LogCustomEvent("purchase_failed_result",
                (FirebaseAnalytics.ParameterItemID, sku), (FirebaseAnalytics.ParameterItemName, packName),
                (FirebaseAnalytics.ParameterCurrency, currency), (FirebaseAnalytics.ParameterPrice, price),
                (FirebaseAnalytics.ParameterTransactionID, orderId), ("reason", reason));
        }

        void IShopAnalytic.PurchaseComplete(string sku, string packName, string currency, double price, string orderId)
        {
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventPurchase,
                CreatePurchaseItem(sku, packName, price),
                new Parameter(FirebaseAnalytics.ParameterCurrency, currency),
                new Parameter(FirebaseAnalytics.ParameterValue, price),
                new Parameter(FirebaseAnalytics.ParameterTransactionID, orderId));
        }

        private static Parameter CreatePurchaseItem(string sku, string packName, double? price = null)
        {
            var item = new Dictionary<string, object>
            {
                { FirebaseAnalytics.ParameterItemID, sku },
                { FirebaseAnalytics.ParameterItemName, packName },
                { FirebaseAnalytics.ParameterQuantity, 1L }
            };
            if (price.HasValue)
                item.Add(FirebaseAnalytics.ParameterPrice, price.Value);

            return new Parameter(FirebaseAnalytics.ParameterItems, new[] { item });
        }

        void IResourceAnalytic.EarnCurrency(string currencyType, int count, string earnType, string gainType)
        {
            LogCustomEvent(FirebaseAnalytics.EventEarnVirtualCurrency,
                (FirebaseAnalytics.ParameterVirtualCurrencyName, currencyType), (FirebaseAnalytics.ParameterValue, count),
                (FirebaseAnalytics.ParameterMethod, earnType), ("GainType", gainType));
        }

        void IResourceAnalytic.SpendCurrency(string currencyType, int count, string spendType, string spendMeta)
        {
            LogCustomEvent(FirebaseAnalytics.EventSpendVirtualCurrency,
                (FirebaseAnalytics.ParameterVirtualCurrencyName, currencyType), (FirebaseAnalytics.ParameterValue, count),
                (FirebaseAnalytics.ParameterMethod, spendType), ("Type", spendMeta));
        }

        void ILevelAnalytic.StartLevel(string levelId, int levelIndex, int? score)
        {
            LogLevelEvent("level_start", levelId, levelIndex, score);
        }

        void ILevelAnalytic.LevelCompleted(string levelId, int levelIndex, int? score)
        {
            LogLevelEvent("level_finish", levelId, levelIndex, score);
        }

        void ILevelAnalytic.LevelFailed(string levelId, int levelIndex, int? score)
        {
            LogLevelEvent("level_fail", levelId, levelIndex, score);
        }

        private static void LogLevelEvent(string eventName, string levelId, int levelIndex, int? score)
        {
            if (score.HasValue)
                LogCustomEvent(eventName, ("level_name", levelId), ("level_number", levelIndex), ("score", score.Value));
            else
                LogCustomEvent(eventName, ("level_name", levelId), ("level_number", levelIndex));
        }
    }
}
#endif
