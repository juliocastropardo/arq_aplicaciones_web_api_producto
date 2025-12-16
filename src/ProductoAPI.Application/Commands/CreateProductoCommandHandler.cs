using MediatR;
using ProductoAPI.Application.Commands;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Repositories;

namespace ProductoAPI.Application.Commands;

public class CreateProductoCommandHandler : IRequestHandler<CreateProductoCommand, Producto>
{
    private readonly IProductoRepository _repository;

    public CreateProductoCommandHandler(IProductoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Producto> Handle(CreateProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = new Producto
        {
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Precio = request.Precio
        };

        return await _repository.CreateAsync(producto, cancellationToken);
    }
}

