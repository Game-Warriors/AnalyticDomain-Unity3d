#if METRIX
using GameWarriors.AnalyticDomain.Abstraction;
using GameWarriors.AnalyticDomain.Constants;
using MetrixSDK;
using System.Collections;
using System.Threading.Tasks;

namespace Managements.Handlers.Analytics
{
    public class MetrixAnalyticHandler : IAnalyticHandler
    {
        public string AnalyticType => AnalyticProvider.Metrix;

        public MetrixAnalyticHandler(string apiKey)
        {
            if (!string.IsNullOrEmpty(apiKey))
                Metrix.Initialize(apiKey);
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
    }
}
#endif
