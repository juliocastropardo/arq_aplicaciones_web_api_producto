using MediatR;
using ProductoAPI.Application.Queries;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Repositories;

namespace ProductoAPI.Application.Queries;

public class GetAllProductosQueryHandler : IRequestHandler<GetAllProductosQuery, IEnumerable<Producto>>
{
    private readonly IProductoRepository _repository;

    public GetAllProductosQueryHandler(IProductoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Producto>> Handle(GetAllProductosQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}

