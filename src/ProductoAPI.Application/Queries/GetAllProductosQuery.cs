using MediatR;
using ProductoAPI.Domain.Entities;

namespace ProductoAPI.Application.Queries;

public class GetAllProductosQuery : IRequest<IEnumerable<Producto>>
{
}

