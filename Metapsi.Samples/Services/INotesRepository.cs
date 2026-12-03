using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Metapsi.Samples;

public interface INotesRepository
{
    public class Note
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Content { get; set; }
    }

    Task SaveNote(Note note);
    Task<IEnumerable<Note>> LoadNotes(string userId);
}

public class NotesRepository : INotesRepository
{
    private readonly ConcurrentDictionary<string, ConcurrentQueue<INotesRepository.Note>> notes = new();

    public async Task<IEnumerable<INotesRepository.Note>> LoadNotes(string userId)
    {
        if (notes.TryGetValue(userId, out var userNotes))
        {
            return userNotes;
        }
        return new List<INotesRepository.Note>();
    }

    public async Task SaveNote(INotesRepository.Note note)
    {
        notes.GetOrAdd(note.UserId, userId => new ConcurrentQueue<INotesRepository.Note>()).Enqueue(note);
    }
}
