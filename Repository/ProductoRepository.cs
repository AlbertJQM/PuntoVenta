using DB;
using DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class ProductoRepository : IRepository<Producto>
    {
        private readonly PosContext _context;

        public ProductoRepository(PosContext context)
        {
            _context = context;
        }

        public async Task<Producto> Create(Producto entity)
        {
            _context.Productos.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Producto> Delete(int id)
        {
            Producto producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
                return producto;
            }
            return null;
        }

        public async Task<List<Producto>> GetAll()
        {
            return await _context.Productos.Include(c=>c.Categoria).ToListAsync();
        }

        public async Task<Producto> GetByID(int id)
        {
            //return await _context.Productos.FindAsync(id);
            return await _context.Productos.Include(c => c.Categoria).FirstOrDefaultAsync(p => p.ProductoID == id);
        }

        public async Task<Producto> Update(Producto entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        //public Producto Create(Producto entity)
        //{
        //    Producto producto = new Producto();
        //    producto.Nombres = entity.Nombres;
        //    producto.Apellidos = entity.Apellidos;
        //    producto.Telefono = entity.Telefono;
        //    producto.Direccion = entity.Direccion;
        //    _context.Add(producto);
        //    _context.SaveChanges();
        //    return producto;
        //}

        //public Producto Delete(int id)
        //{
        //    Producto producto = _context.Productos.Find(id);
        //    _context.Productos.Remove(producto);
        //    _context.SaveChanges();
        //    return producto;
        //}

        //public List<Producto> GetAll()
        //{
        //    List<Producto> productos = _context.Productos.ToList();
        //    return productos;
        //}

        //public Producto GetByID(int id)
        //{
        //    Producto producto = _context.Productos.Find(id);
        //    return producto;
        //}

        //public Producto Update(Producto entity)
        //{
        //    //Producto producto = _context.Productos.Find(entity.ProductoID);
        //    _context.Update(entity);
        //    _context.SaveChanges();
        //    return entity;
        //}
    }
}
