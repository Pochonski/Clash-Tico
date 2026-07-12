using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Repositories;

namespace ClashTico.Infrastructure.Persistence
{
    public class JsonFileDeckRepository : IDeckRepository
    {
        private readonly string _filePath;

        public JsonFileDeckRepository(string filePath = null)
        {
            _filePath = filePath ?? Path.Combine(
                UnityEngine.Application.persistentDataPath, "clash_tico_decks.json");
        }

        public List<Deck> LoadAll()
        {
            try
            {
                if (!File.Exists(_filePath)) return DefaultDecks();
                var json = File.ReadAllText(_filePath);
                var decks = JsonUtility.FromJson<DeckListWrapper>(json);
                return decks?.decks ?? DefaultDecks();
            }
            catch (Exception)
            {
                return DefaultDecks();
            }
        }

        public void Save(Deck deck)
        {
            if (deck == null) return;
            var all = LoadAll();
            var existing = all.FindIndex(d => d.Id == deck.Id);
            if (existing >= 0) all[existing] = deck; else all.Add(deck);
            SaveAll(all);
        }

        public void SaveAll(IEnumerable<Deck> decks)
        {
            try
            {
                var list = new List<Deck>(decks ?? Array.Empty<Deck>());
                var wrapper = new DeckListWrapper { decks = list };
                var json = JsonUtility.ToJson(wrapper, prettyPrint: true);
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[JsonFileDeckRepository] Failed to save: {e}");
            }
        }

        public void Delete(string deckId)
        {
            var all = LoadAll();
            all.RemoveAll(d => d.Id == deckId);
            SaveAll(all);
        }

        private List<Deck> DefaultDecks()
        {
            return new List<Deck>
            {
                new Deck(Guid.NewGuid(), "Mazo Inicial", new[]
                {
                    "la_llorona", "la_cegua", "el_cadejo", "el_pisiuicas",
                    "el_duende", "la_mona", "la_muerte", "la_bruja"
                })
            };
        }

        [Serializable]
        private class DeckListWrapper
        {
            public List<Deck> decks;
        }
    }
}
