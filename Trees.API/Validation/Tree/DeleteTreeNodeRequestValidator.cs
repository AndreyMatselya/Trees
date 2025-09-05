using FluentValidation;
using Trees.API.Models.Tree;
using Trees.Common;

namespace Trees.API.Validation.Tree
{
    public class DeleteTreeNodeRequestValidator : AbstractValidator<DeleteTreeNodeRequest>
    {
        public DeleteTreeNodeRequestValidator()
        {
            RuleFor(x => x.TreeName)
                .NotEmpty().WithMessage("Tree name is required")
                .MaximumLength(Constants.MaxTreeNameLength).WithMessage($"Tree name must not exceed {Constants.MaxTreeNameLength} characters");

            RuleFor(x => x.NodeId)
                .GreaterThan(0).WithMessage("Node Id must be a positive number");
        }
    }
}
