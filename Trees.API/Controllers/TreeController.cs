using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trees.API.Mapping;
using Trees.API.Models.Tree;
using Trees.Application.Commands.Tree;
using Trees.Application.Queries.Tree;

namespace Trees.API.Controllers
{
    [ApiController]
    public class TreeController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost("api.user.tree.get")]
        public async Task<MNode> Get([FromQuery] GetTreeRequest request)
        {
            var tree = await _mediator.Send(new GetTreeQuery(request.TreeName));

            if (tree != null)
                return tree.FlattenedNodes.ToHierarchical()!;

            await _mediator.Send(new CreateTreeCommand(request.TreeName));

            tree = await _mediator.Send(new GetTreeQuery(request.TreeName));

            return tree!.FlattenedNodes.ToHierarchical()!;
        }


        [HttpPost("api.user.tree.node.create")]
        public async Task<ActionResult> Create([FromQuery] CreateTreeNodeRequest request)
        {
            await _mediator.Send(new CreateNodeCommand(request.NodeName, request.ParentNodeId, request.TreeName));
            return Ok();
        }

        [HttpPost("api.user.tree.node.delete")]
        public async Task<ActionResult> Delete([FromQuery] DeleteTreeNodeRequest request)
        {
            await _mediator.Send(new DeleteNodeCommand(request.TreeName, request.NodeId));
            return Ok();
        }

        [HttpPost("api.user.tree.node.rename")]
        public async Task<ActionResult> Rename([FromQuery] RenameTreeNodeRequest request)
        {
            await _mediator.Send(new RenameNodeCommand(request.TreeName, request.NodeId, request.NewNodeName));
            return Ok();
        }
    }
}
