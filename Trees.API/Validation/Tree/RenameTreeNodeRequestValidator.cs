using FluentValidation;
using Trees.API.Models.Tree;
using Trees.Common;

namespace Trees.API.Validation.Tree
{
    public class RenameTreeNodeRequestValidator : AbstractValidator<RenameTreeNodeRequest>
    {
        public RenameTreeNodeRequestValidator()
        {
            RuleFor(x => x.TreeName)
                .NotEmpty().WithMessage("Tree name is required")
                .MaximumLength(Constants.MaxTreeNameLength).WithMessage($"Tree name must not exceed {Constants.MaxTreeNameLength} characters");

            RuleFor(x => x.NodeId)
                .GreaterThan(0).WithMessage("Node Id must be a positive number");

            RuleFor(x => x.NewNodeName)
                .NotEmpty().WithMessage("New node name is required")
                .MaximumLength(Constants.MaxNodeNameLength).WithMessage($"Node name must not exceed {Constants.MaxNodeNameLength} characters");
        }
    }
}
