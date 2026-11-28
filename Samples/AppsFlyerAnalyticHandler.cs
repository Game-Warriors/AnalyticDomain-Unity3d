#if APPS_FLYER
using AppsFlyerSDK;
using GameWarriors.AnalyticDomain.Abstraction;
using GameWarriors.AnalyticDomain.Constants;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace Managements.Handlers.Analytics
{
    public class AppsFlyerAnalyticHandler : IAnalyticHandler, ICustomAnalytic, IShopAnalytic
    {
        public string AnalyticType => AnalyticProvider.AppsFlyer;

        public AppsFlyerAnalyticHandler(string devKey, string appleAppId)
        {
            if (!string.IsNullOrEmpty(devKey))
            {
                AppsFlyer.initSDK(devKey, appleAppId);
                AppsFlyer.startSDK();
            }
        }

        public void SetABTestTag(string abTestTag)
        {
        }

        public Task Loading()
        {
            return Task.CompletedTask;
        }

        public IEnumerable LoadingEnumerable()
        {
            yield break;
        }

        public void CustomEvent(string eventName)
        {
            AppsFlyer.sendEvent(eventName, new Dictionary<string, string>());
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
            var parameters = new Dictionary<string, string>(items.Length);
            foreach (var item in items)
                parameters[item.paramName] = Convert.ToString(item.param, CultureInfo.InvariantCulture);

            AppsFlyer.sendEvent(eventName, parameters);
        }

        public void ShopOpen(string placement)
        {
            CustomEvent("ShopOpen", ("placement", placement));
        }

        public void ShopPackClick(string sku, string packName)
        {
            CustomEvent("ShopPackClick", ("SKU", sku), ("pack_name", packName));
        }

        public void PurchaseStartSuccess(string sku, string packName, string currency, double price, string orderId)
        {
            CustomEvent("PurchaseStartSuccess", ("SKU", sku), ("pack_name", packName),
                (AFInAppEvents.CURRENCY, currency), ("price", price), ("TRANSACTION_ID", orderId));
        }

        public void PurchaseStartFailed(string sku, string packName, string reason)
        {
            CustomEvent("PurchaseStartFailed", ("SKU", sku), ("pack_name", packName), ("reason", reason));
        }

        public void PurchaseSuccessResult(string sku, string packName, string currency, double price, string orderId)
        {
            CustomEvent("PurchaseSuccessResult", ("SKU", sku), ("pack_name", packName),
                (AFInAppEvents.CURRENCY, currency), ("price", price), ("TRANSACTION_ID", orderId));
        }

        public void PurchaseFailedResult(string sku, string packName, string currency, double price, string orderId, string reason)
        {
            CustomEvent("PurchaseFailedResult", ("SKU", sku), ("pack_name", packName),
                (AFInAppEvents.CURRENCY, currency), ("price", price), ("TRANSACTION_ID", orderId), ("reason", reason));
        }

        public void PurchaseComplete(string sku, string packName, string currency, double price, string orderId)
        {
            CustomEvent(AFInAppEvents.PURCHASE, ("SKU", sku), ("pack_name", packName),
                (AFInAppEvents.CURRENCY, currency), (AFInAppEvents.REVENUE, price.ToString("0.#####", CultureInfo.InvariantCulture)),
                (AFInAppEvents.QUANTITY, "1"), ("TRANSACTION_ID", orderId));
        }
    }
}
#endif
