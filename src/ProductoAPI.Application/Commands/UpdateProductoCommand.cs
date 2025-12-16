using MediatR;
using ProductoAPI.Domain.Entities;

namespace ProductoAPI.Application.Commands;

public class UpdateProductoCommand : IRequest<Producto>
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}

