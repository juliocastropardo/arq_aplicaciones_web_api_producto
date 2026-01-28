using Grpc.Core;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Repositories;
using ProductoAPI.gRPC.API.Protos;
using static ProductoAPI.gRPC.API.Protos.ProductoService;

namespace ProductoAPI.gRPC.API.Services;

public class ProductoService : ProductoServiceBase
{
    private readonly IProductoRepository _repository;
    private readonly ILogger<ProductoService> _logger;

    public ProductoService(IProductoRepository repository, ILogger<ProductoService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public override async Task<GetAllProductosResponse> GetAllProductos(
        GetAllProductosRequest request,
        ServerCallContext context)
    {
        try
        {
            var productos = await _repository.GetAllAsync(context.CancellationToken);
            
            var response = new GetAllProductosResponse();
            response.Productos.AddRange(productos.Select(p => new ProductoResponse
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = (double)p.Precio
            }));

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener todos los productos");
            throw new RpcException(new Status(StatusCode.Internal, $"Error al obtener productos: {ex.Message}"));
        }
    }

    public override async Task<ProductoResponse> GetProductoById(
        GetProductoByIdRequest request,
        ServerCallContext context)
    {
        try
        {
            var producto = await _repository.GetByIdAsync(request.Id, context.CancellationToken);
            
            if (producto == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Producto con ID {request.Id} no encontrado"));
            }

            return new ProductoResponse
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Precio = (double)producto.Precio
            };
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener producto con ID {ProductId}", request.Id);
            throw new RpcException(new Status(StatusCode.Internal, $"Error al obtener producto: {ex.Message}"));
        }
    }

    public override async Task<ProductoResponse> CreateProducto(
        CreateProductoRequest request,
        ServerCallContext context)
    {
        try
        {
            var producto = new Producto
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Precio = (decimal)request.Precio
            };

            var createdProducto = await _repository.CreateAsync(producto, context.CancellationToken);

            return new ProductoResponse
            {
                Id = createdProducto.Id,
                Nombre = createdProducto.Nombre,
                Descripcion = createdProducto.Descripcion,
                Precio = (double)createdProducto.Precio
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear producto");
            throw new RpcException(new Status(StatusCode.Internal, $"Error al crear producto: {ex.Message}"));
        }
    }

    public override async Task<ProductoResponse> UpdateProducto(
        UpdateProductoRequest request,
        ServerCallContext context)
    {
        try
        {
            var producto = await _repository.GetByIdAsync(request.Id, context.CancellationToken);
            
            if (producto == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Producto con ID {request.Id} no encontrado"));
            }

            producto.Nombre = request.Nombre;
            producto.Descripcion = request.Descripcion;
            producto.Precio = (decimal)request.Precio;

            var updatedProducto = await _repository.UpdateAsync(producto, context.CancellationToken);

            return new ProductoResponse
            {
                Id = updatedProducto.Id,
                Nombre = updatedProducto.Nombre,
                Descripcion = updatedProducto.Descripcion,
                Precio = (double)updatedProducto.Precio
            };
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar producto con ID {ProductId}", request.Id);
            throw new RpcException(new Status(StatusCode.Internal, $"Error al actualizar producto: {ex.Message}"));
        }
    }

    public override async Task<DeleteProductoResponse> DeleteProducto(
        DeleteProductoRequest request,
        ServerCallContext context)
    {
        try
        {
            var result = await _repository.DeleteAsync(request.Id, context.CancellationToken);
            
            if (!result)
            {
                return new DeleteProductoResponse
                {
                    Success = false,
                    Message = $"Producto con ID {request.Id} no encontrado"
                };
            }

            return new DeleteProductoResponse
            {
                Success = true,
                Message = $"Producto con ID {request.Id} eliminado exitosamente"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar producto con ID {ProductId}", request.Id);
            throw new RpcException(new Status(StatusCode.Internal, $"Error al eliminar producto: {ex.Message}"));
        }
    }
}
