using System;
using System.Collections.Generic;

namespace Scripts.Services.Analytics
{
    public class LocalAnalyticsService : IAnalyticsService, IDisposable
    {
        private const string EventLineSeparator = "\n";
        private string LocalFile = "PathToFile";

        public void SendEvent(string eventName, Dictionary<string, string> data)
        {
            var builder = new System.Text.StringBuilder(LocalFile ?? string.Empty);
            foreach (var parameter in data)
            {
                var eventLine = $"{eventName}={parameter.Key};{parameter.Value}{EventLineSeparator}";
                builder.Append(eventLine);
            }
            
            // TODO: implement save to file 
        }

        public void Dispose()
        {
        }
    }
}