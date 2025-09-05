using FluentValidation;
using Trees.API.Models.Tree;
using Trees.Common;

namespace Trees.API.Validation.Tree
{
    public class GetTreeRequestValidator : AbstractValidator<GetTreeRequest>
    {
        public GetTreeRequestValidator()
        {
            RuleFor(x => x.TreeName)
                .NotEmpty().WithMessage("Tree name is required")
                .MaximumLength(Constants.MaxTreeNameLength).WithMessage($"Tree name must not exceed {Constants.MaxTreeNameLength} characters");
        }
    }
}
