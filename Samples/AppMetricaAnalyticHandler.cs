#if APPMETRICA
using GameWarriors.AnalyticDomain.Abstraction;
using GameWarriors.AnalyticDomain.Constants;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Managements.Handlers.Analytics
{
    public class AppMetricaAnalyticHandler : IAnalyticHandler, ILevelAnalytic, IShopAnalytic, IResourceAnalytic, ICustomAnalytic
    {
        public string AnalyticType => AnalyticProvider.AppMetrica;

        public AppMetricaAnalyticHandler(string startAnalyticEvent)
        {
            if (!string.IsNullOrEmpty(startAnalyticEvent))
                AppMetrica.Instance.ReportEvent(startAnalyticEvent);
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
        }

        public void CustomEvent(string eventName)
        {
            AppMetrica.Instance.ReportEvent(eventName);
        }

        public void CustomEvent<T1>(string eventName, string param1Name, T1 param1)
            where T1 : IConvertible
        {
            CustomEvent(eventName, (param1Name, param1));
        }

        public void CustomEvent<T1, T2>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2)
            where T1 : IConvertible where T2 : IConvertible
        {
            CustomEvent(eventName, (param1Name, param1), (param2Name, param2));
        }

        public void CustomEvent<T1, T2, T3>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2, string param3Name, T3 param3)
            where T1 : IConvertible where T2 : IConvertible where T3 : IConvertible
        {
            CustomEvent(eventName, (param1Name, param1), (param2Name, param2), (param3Name, param3));
        }

        public void CustomEvent<T1, T2, T3, T4>(string eventName, string param1Name, T1 param1, string param2Name, T2 param2, string param3Name, T3 param3, string param4Name, T4 param4)
            where T1 : IConvertible where T2 : IConvertible where T3 : IConvertible where T4 : IConvertible
        {
            CustomEvent(eventName, (param1Name, param1), (param2Name, param2), (param3Name, param3), (param4Name, param4));
        }

        public void CustomEvent(string eventName, params (string paramName, IConvertible param)[] items)
        {
            var parameters = new Dictionary<string, object>(items.Length);
            foreach (var item in items)
                parameters[item.paramName] = item.param;

            AppMetrica.Instance.ReportEvent(eventName, parameters);
        }

        void IShopAnalytic.ShopOpen(string placement)
        {
            CustomEvent("ShopOpen", ("Location", placement));
        }

        void IShopAnalytic.ShopPackClick(string sku, string packName)
        {
            CustomEvent("ShopPackClick", ("PurchaseId", sku), ("PackName", packName));
        }

        void IShopAnalytic.PurchaseStartSuccess(string sku, string packName, string currency, double price, string orderId)
        {
            CustomEvent("PurchaseStartSuccess", ("PurchaseId", sku), ("PackName", packName),
                ("CurrencyId", currency), ("Price", price), ("TransactionId", orderId));
        }

        void IShopAnalytic.PurchaseStartFailed(string sku, string packName, string reason)
        {
            CustomEvent("PurchaseStartFailed", ("PurchaseId", sku), ("PackName", packName), ("Reason", reason));
        }

        void IShopAnalytic.PurchaseSuccessResult(string sku, string packName, string currency, double price, string orderId)
        {
            CustomEvent("PurchaseSuccessResult", ("PurchaseId", sku), ("PackName", packName),
                ("CurrencyId", currency), ("Price", price), ("TransactionId", orderId));
        }

        void IShopAnalytic.PurchaseFailedResult(string sku, string packName, string currency, double price, string orderId, string reason)
        {
            CustomEvent("PurchaseFailedResult", ("PurchaseId", sku), ("PackName", packName),
                ("CurrencyId", currency), ("Price", price), ("TransactionId", orderId), ("Reason", reason));
        }

        void IShopAnalytic.PurchaseComplete(string sku, string packName, string currency, double price, string orderId)
        {
            AppMetrica.Instance.ReportRevenue(new YandexAppMetricaRevenue((decimal)price, currency));
            CustomEvent("Purchase", ("PurchaseId", sku), ("PackName", packName),
                ("CurrencyId", currency), ("Price", price), ("TransactionId", orderId));
        }

        void IResourceAnalytic.EarnCurrency(string currencyType, int count, string earnType, string gainType)
        {
            CustomEvent("EarnCurrency", ("CurrencyId", currencyType), ("Count", count), ("EarnType", earnType), ("GainType", gainType));
        }

        void IResourceAnalytic.SpendCurrency(string currencyType, int count, string spendType, string spendMeta)
        {
            CustomEvent("SpendCurrency", ("CurrencyId", currencyType), ("Count", count), ("Action", spendType), ("ItemType", spendMeta));
        }

        void ILevelAnalytic.StartLevel(string levelId, int levelIndex, int? score)
        {
            ReportLevelEvent("level_start", levelId, levelIndex, score);
        }

        void ILevelAnalytic.LevelCompleted(string levelId, int levelIndex, int? score)
        {
            ReportLevelEvent("level_finish", levelId, levelIndex, score);
        }

        void ILevelAnalytic.LevelFailed(string levelId, int levelIndex, int? score)
        {
            ReportLevelEvent("level_fail", levelId, levelIndex, score);
        }

        private void ReportLevelEvent(string eventName, string levelId, int levelIndex, int? score)
        {
            if (score.HasValue)
                CustomEvent(eventName, ("level_name", levelId), ("level_number", levelIndex), ("score", score.Value));
            else
                CustomEvent(eventName, ("level_name", levelId), ("level_number", levelIndex));

            AppMetrica.Instance.SendEventsBuffer();
        }
    }
}
#endif
