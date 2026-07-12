using ClashTico.Domain.Entities;

namespace ClashTico.Domain.DomainServices
{
    public class DeckValidationService
    {
        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string Message { get; set; }
            public bool HasWarning { get; set; }
            public string Warning { get; set; }
        }

        public ValidationResult Validate(Deck deck)
        {
            var result = new ValidationResult { IsValid = true, Message = "OK" };
            if (deck == null)
            {
                result.IsValid = false;
                result.Message = "El mazo no existe.";
                return result;
            }
            if (deck.CardIds == null || deck.CardIds.Count == 0)
            {
                result.IsValid = false;
                result.Message = "El mazo está vacío.";
                return result;
            }
            if (deck.CardIds.Count < 8)
            {
                result.IsValid = false;
                result.Message = $"El mazo necesita 8 cartas (tiene {deck.CardIds.Count}).";
                return result;
            }
            if (deck.CardIds.Count > 8)
            {
                result.IsValid = false;
                result.Message = $"El mazo tiene más de 8 cartas ({deck.CardIds.Count}).";
                return result;
            }
            return result;
        }
    }
}
