using DB;
using DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class VentaRepository : IRepository<Venta>
    {
        private readonly PosContext _context;

        public VentaRepository(PosContext context)
        {
            _context = context;
        }

        public async Task<Venta> Create(Venta entity)
        {
            _context.Ventas.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Venta> Delete(int id)
        {
            Venta venta = await _context.Ventas.FindAsync(id);
            if (venta != null)
            {
                _context.Ventas.Remove(venta);
                await _context.SaveChangesAsync();
                return venta;
            }
            return null;
        }

        public async Task<List<Venta>> GetAll()
        {
            return await _context.Ventas.Include(cl => cl.Cliente).Include(c=>c.DetalleVenta).ThenInclude(dv => dv.Producto).ToListAsync();
        }

        public async Task<Venta> GetByID(int id)
        {
            //return await _context.Ventas.FindAsync(id);
            return await _context.Ventas.Include(cl => cl.Cliente).Include(v => v.DetalleVenta).ThenInclude(dv => dv.Producto).FirstOrDefaultAsync(v => v.VentaID == id);
        }

        public async Task<Venta> Update(Venta entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        //public Venta Create(Venta entity)
        //{
        //    Venta venta = new Venta();
        //    venta.Nombres = entity.Nombres;
        //    venta.Apellidos = entity.Apellidos;
        //    venta.Telefono = entity.Telefono;
        //    venta.Direccion = entity.Direccion;
        //    _context.Add(venta);
        //    _context.SaveChanges();
        //    return venta;
        //}

        //public Venta Delete(int id)
        //{
        //    Venta venta = _context.Ventas.Find(id);
        //    _context.Ventas.Remove(venta);
        //    _context.SaveChanges();
        //    return venta;
        //}

        //public List<Venta> GetAll()
        //{
        //    List<Venta> ventas = _context.Ventas.ToList();
        //    return ventas;
        //}

        //public Venta GetByID(int id)
        //{
        //    Venta venta = _context.Ventas.Find(id);
        //    return venta;
        //}

        //public Venta Update(Venta entity)
        //{
        //    //Venta venta = _context.Ventas.Find(entity.VentaID);
        //    _context.Update(entity);
        //    _context.SaveChanges();
        //    return entity;
        //}
    }
}
