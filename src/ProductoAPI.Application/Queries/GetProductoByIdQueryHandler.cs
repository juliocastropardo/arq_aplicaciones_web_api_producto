using MediatR;
using ProductoAPI.Application.Queries;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Repositories;

namespace ProductoAPI.Application.Queries;

public class GetProductoByIdQueryHandler : IRequestHandler<GetProductoByIdQuery, Producto?>
{
    private readonly IProductoRepository _repository;

    public GetProductoByIdQueryHandler(IProductoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Producto?> Handle(GetProductoByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(request.Id, cancellationToken);
    }
}

