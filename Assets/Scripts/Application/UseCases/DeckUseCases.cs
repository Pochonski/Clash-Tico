using System.Collections.Generic;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Repositories;

namespace ClashTico.Application.UseCases
{
    public class SaveDeckUseCase
    {
        private readonly IDeckRepository _repo;
        public SaveDeckUseCase(IDeckRepository repo) { _repo = repo; }
        public void Execute(Deck deck) => _repo.Save(deck);
    }

    public class LoadDecksUseCase
    {
        private readonly IDeckRepository _repo;
        public LoadDecksUseCase(IDeckRepository repo) { _repo = repo; }
        public List<Deck> Execute() => _repo.LoadAll();
    }

    public class DeleteDeckUseCase
    {
        private readonly IDeckRepository _repo;
        public DeleteDeckUseCase(IDeckRepository repo) { _repo = repo; }
        public void Execute(System.Guid deckId) => _repo.Delete(deckId);
    }
}
