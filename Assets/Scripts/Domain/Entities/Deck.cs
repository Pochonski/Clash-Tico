using System;
using System.Collections.Generic;

namespace ClashTico.Domain.Entities
{
    [Serializable]
    public class Deck
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public List<string> CardIds { get; private set; }

        public Deck()
        {
            Id = Guid.NewGuid().ToString();
            Name = "Untitled";
            CardIds = new List<string>();
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = CreatedAt;
        }

        public Deck(string id, string name, IEnumerable<string> cardIds)
        {
            Id = string.IsNullOrEmpty(id) ? Guid.NewGuid().ToString() : id;
            Name = name ?? "Untitled";
            CardIds = new List<string>(cardIds ?? Array.Empty<string>());
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = CreatedAt;
        }

        public Deck(Guid id, string name, IEnumerable<string> cardIds)
            : this(id.ToString(), name, cardIds)
        {
        }

        public void UpdateName(string name) { Name = name; UpdatedAt = DateTime.UtcNow; }
        public void UpdateCards(IEnumerable<string> cardIds)
        {
            CardIds = new List<string>(cardIds ?? Array.Empty<string>());
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
