using Lupusec2Mqtt.Lupusec;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Lupusec2Mqtt.Mqtt.Homeassistant.Model
{
    public class Query
    {
        public string Name { get; }

        public string ValueTopic { get; }

        /// <summary>
        /// Reads the current value from the panel's response. Returns null when the value is unknown
        /// (missing from the response or not parsable); the last published value is then kept.
        /// </summary>
        public Func<ILogger, ILupusecService, Task<string>> GetValue { get; }

        public Query(string name, string valueTopic, Func<ILogger, ILupusecService, Task<string>> getValue)
        {
            Name = name;
            ValueTopic = EscapeTopic(valueTopic);
            GetValue = getValue;
        }

        private string EscapeTopic(string topic)
        {
            return topic.Replace(":", "_");
        }
    }
}
