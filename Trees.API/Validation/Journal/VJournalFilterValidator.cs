using FluentValidation;
using Trees.API.Models.Journal;

namespace Trees.API.Validation.Journal
{
    public class VJournalFilterValidator : AbstractValidator<VJournalFilter>
    {
        public VJournalFilterValidator()
        {
            RuleFor(x => x.From)
                .LessThanOrEqualTo(x => x.To)
                .When(x => x.From.HasValue && x.To.HasValue)
                .WithMessage("From date must be less than or equal to To date");

            RuleFor(x => x.Search)
                .MaximumLength(50).WithMessage("Search text must not exceed 50 characters");
        }
    }
}
