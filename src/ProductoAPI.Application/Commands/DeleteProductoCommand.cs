using MediatR;

namespace ProductoAPI.Application.Commands;

public class DeleteProductoCommand : IRequest<bool>
{
    public int Id { get; set; }
}

