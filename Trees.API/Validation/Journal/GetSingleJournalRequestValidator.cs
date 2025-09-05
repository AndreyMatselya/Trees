using FluentValidation;
using Trees.API.Models.Journal;

namespace Trees.API.Validation.Journal
{
    public class GetSingleJournalRequestValidator : AbstractValidator<GetSingleJournalRequest>
    {
        public GetSingleJournalRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Journal Id must be a positive number");
        }
    }
}
