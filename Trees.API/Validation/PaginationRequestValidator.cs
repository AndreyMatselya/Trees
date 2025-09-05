using FluentValidation;
using Trees.API.Models;
using Trees.Common;

namespace Trees.API.Validation
{
    public class PaginationRequestValidator : AbstractValidator<PaginationRequest>
    {
        public PaginationRequestValidator()
        {
            RuleFor(x => x.Skip)
                .GreaterThanOrEqualTo(0).WithMessage("Skip must be greater than or equal to 0");

            RuleFor(x => x.Take)
                .GreaterThan(0).WithMessage("Take must be greater than 0")
                .LessThanOrEqualTo(Constants.MaxPageSize).WithMessage($"Take must be less than or equal to {Constants.MaxPageSize}");
        }
    }
}
