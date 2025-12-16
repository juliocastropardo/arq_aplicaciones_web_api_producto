using Microsoft.EntityFrameworkCore;
using ProductoAPI.Domain.Entities;
using ProductoAPI.Domain.Repositories;
using ProductoAPI.Infrastructure.Data;

namespace ProductoAPI.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly ApplicationDbContext _context;

    public ProductoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Productos.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<Producto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Productos.ToListAsync(cancellationToken);
    }

    public async Task<Producto> CreateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync(cancellationToken);
        return producto;
    }

    public async Task<Producto> UpdateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        _context.Productos.Update(producto);
        await _context.SaveChangesAsync(cancellationToken);
        return producto;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var producto = await _context.Productos.FindAsync(new object[] { id }, cancellationToken);
        if (producto == null)
        {
            return false;
        }

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Productos.AnyAsync(p => p.Id == id, cancellationToken);
    }
}

