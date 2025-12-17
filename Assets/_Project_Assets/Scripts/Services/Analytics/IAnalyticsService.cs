using System.Collections.Generic;

namespace Scripts.Services.Analytics
{
    public interface IAnalyticsService
    {
        void SendEvent(string eventName, Dictionary<string, string> data);
    }
}