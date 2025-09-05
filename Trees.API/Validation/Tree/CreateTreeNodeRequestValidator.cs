using FluentValidation;
using Trees.API.Models.Tree;
using Trees.Common;

namespace Trees.API.Validation.Tree
{
    public class CreateTreeNodeRequestValidator : AbstractValidator<CreateTreeNodeRequest>
    {
        public CreateTreeNodeRequestValidator()
        {
            RuleFor(x => x.TreeName)
                .NotEmpty().WithMessage("Tree name is required")
                .MaximumLength(Constants.MaxTreeNameLength).WithMessage($"Tree name must not exceed {Constants.MaxTreeNameLength} characters");

            RuleFor(x => x.ParentNodeId)
                .GreaterThan(0).WithMessage("Parent node Id must be a positive number");

            RuleFor(x => x.NodeName)
                .NotEmpty().WithMessage("Node name is required")
                .MaximumLength(Constants.MaxNodeNameLength).WithMessage($"Node name must not exceed {Constants.MaxNodeNameLength} characters");
        }
    }
}
