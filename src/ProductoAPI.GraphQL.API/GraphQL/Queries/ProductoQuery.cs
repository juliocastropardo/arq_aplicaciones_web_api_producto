using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Repositories;
using HotChocolate;

namespace ProductoAPI.GraphQL.API.GraphQL.Queries;

public class ProductoQuery
{
    /// <summary>
    /// Obtiene todos los productos
    /// </summary>
    public async Task<IEnumerable<Producto>> GetProductos(
        [Service] IProductoRepository repository,
        CancellationToken cancellationToken)
    {
        return await repository.GetAllAsync(cancellationToken);
    }

    /// <summary>
    /// Obtiene un producto por su ID
    /// </summary>
    public async Task<Producto?> GetProductoById(
        int id,
        [Service] IProductoRepository repository,
        CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken);
    }
}
