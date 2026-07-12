using System;
using System.Collections.Generic;

namespace ClashTico.Domain.Entities
{
    public class Deck
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public List<string> CardIds { get; private set; }

        public Deck(Guid id, string name, IEnumerable<string> cardIds)
        {
            Id = id;
            Name = name ?? "Untitled";
            CardIds = new List<string>(cardIds ?? Array.Empty<string>());
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = CreatedAt;
        }

        public void UpdateName(string name) { Name = name; UpdatedAt = DateTime.UtcNow; }
        public void UpdateCards(IEnumerable<string> cardIds)
        {
            CardIds = new List<string>(cardIds ?? Array.Empty<string>());
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
