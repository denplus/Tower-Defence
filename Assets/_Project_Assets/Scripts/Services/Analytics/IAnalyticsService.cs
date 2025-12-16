using System.Collections.Generic;
using Scripts.Data;

namespace Scripts.Services.Analytics
{
    public interface IAnalyticsService
    {
        void SendEvent(AnalyticsEventType eventTypeName, Dictionary<string, string> data);
    }
}