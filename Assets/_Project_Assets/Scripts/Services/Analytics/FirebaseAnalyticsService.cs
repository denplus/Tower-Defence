using System;
using System.Collections.Generic;
using Scripts.Data;
using Scripts.Services.Interfaces;

namespace Scripts.Services.Analytics
{
    public class FirebaseAnalyticsService : IAnalyticsService, IDisposable
    {
        public FirebaseAnalyticsService()
        {
        }

        public void SendEvent(AnalyticsEventType eventTypeName, Dictionary<string, string> data) =>
            SendEvent(eventTypeName.ToString(), data);

        private void SendEvent(string eventName, Dictionary<string, string> data)
        {
            // send event to Firebase
        }

        public void Dispose()
        {
        }
    }
}