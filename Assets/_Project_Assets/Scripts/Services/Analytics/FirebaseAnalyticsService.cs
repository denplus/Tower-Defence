using System;
using System.Collections.Generic;

namespace Scripts.Services.Analytics
{
    public class FirebaseAnalyticsService : IAnalyticsService, IDisposable
    {
        public void SendEvent(string eventName, Dictionary<string, string> data)
        {
            // TODO: implement send event to Firebase
        }

        public void Dispose()
        {
        }
    }
}