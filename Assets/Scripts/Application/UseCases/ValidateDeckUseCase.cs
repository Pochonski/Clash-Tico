using ClashTico.Domain.DomainServices;
using ClashTico.Domain.Entities;

namespace ClashTico.Application.UseCases
{
    public class ValidateDeckUseCase
    {
        private readonly DeckValidationService _validator;
        public ValidateDeckUseCase(DeckValidationService validator)
        {
            _validator = validator;
        }
        public DeckValidationService.ValidationResult Execute(Deck deck)
        {
            return _validator.Validate(deck);
        }
    }
}
