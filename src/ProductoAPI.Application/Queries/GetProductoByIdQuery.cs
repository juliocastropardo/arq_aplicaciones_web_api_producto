using MediatR;
using ProductoAPI.Domain.Entities;

namespace ProductoAPI.Application.Queries;

public class GetProductoByIdQuery : IRequest<Producto?>
{
    public int Id { get; set; }
}

