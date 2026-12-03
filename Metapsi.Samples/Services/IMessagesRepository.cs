using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Metapsi.Samples;

public interface IMessagesRepository
{
    public class Message
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Content { get; set; }
    }

    Task SaveMessage(Message message);
    Task<IEnumerable<Message>> LoadMessages(string userId);
}

public class MessagesRepository : IMessagesRepository
{
    private readonly ConcurrentDictionary<string, ConcurrentQueue<IMessagesRepository.Message>> messages = new();

    public async Task<IEnumerable<IMessagesRepository.Message>> LoadMessages(string userId)
    {
        if (messages.TryGetValue(userId, out var userMessages))
        {
            return userMessages;
        }
        return new List<IMessagesRepository.Message>();
    }

    public async Task SaveMessage(IMessagesRepository.Message message)
    {
        messages.GetOrAdd(message.UserId, userId => new ConcurrentQueue<IMessagesRepository.Message>()).Enqueue(message);
    }
}
