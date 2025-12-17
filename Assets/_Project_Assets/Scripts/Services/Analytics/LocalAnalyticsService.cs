using System.Collections.Generic;
using Scripts.Data;
using Scripts.Data.Saves;
using Scripts.Services.Persistence;

namespace Scripts.Services.Analytics
{
    public class LocalAnalyticsService : IAnalyticsService
    {
        private readonly IPersistentService _persistentService;

        public LocalAnalyticsService(IPersistentService persistentService)
        {
            _persistentService = persistentService;
        }

        public void SendEvent(AnalyticsEventType eventTypeName, Dictionary<string, string> data) =>
            SendEvent(eventTypeName.ToString(), data);

        private void SendEvent(string eventName, Dictionary<string, string> data)
        {
            var eventsData = _persistentService.Load<SaveLocalAnalyticsEventsData>();
            foreach (var pair in data)
                eventsData.LocalFile += $"{eventName}={pair.Key};{pair.Value}\n";

            _persistentService.Save(eventsData);
        }
    }
}