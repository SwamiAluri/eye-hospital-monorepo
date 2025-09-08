using System;
using System.Text;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Newtonsoft.Json;

namespace Notifications.Function
{
    public class NotificationEventPublisher
    {
        private readonly string _serviceBusConnectionString;
        private readonly string _topicName;
        private readonly ServiceBusClient _client;
        private readonly ServiceBusSender _sender;

        public NotificationEventPublisher(string serviceBusConnectionString, string topicName)
        {
            _serviceBusConnectionString = serviceBusConnectionString;
            _topicName = topicName;
            _client = new ServiceBusClient(_serviceBusConnectionString);
            _sender = _client.CreateSender(_topicName);
        }

        public async Task PublishEventAsync(object evt, string eventType)
        {
            var payload = JsonConvert.SerializeObject(evt);
            var message = new ServiceBusMessage(Encoding.UTF8.GetBytes(payload))
            {
                Subject = eventType
            };
            await _sender.SendMessageAsync(message);
        }
    }
}
