using DB;
using DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class CategoriaRepository : IRepository<Categoria>
    {
        private readonly PosContext _context;

        public CategoriaRepository(PosContext context)
        {
            _context = context;
        }

        public async Task<Categoria> Create(Categoria entity)
        {
            _context.Categorias.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Categoria> Delete(int id)
        {
            Categoria categoria = await _context.Categorias.FindAsync(id);
            if (categoria != null)
            {
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();
                return categoria;
            }
            return null;
        }

        public async Task<List<Categoria>> GetAll()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria> GetByID(int id)
        {
            return await _context.Categorias.FindAsync(id);
        }

        public async Task<Categoria> Update(Categoria entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        //public Categoria Create(Categoria entity)
        //{
        //    Categoria categoria = new Categoria();
        //    categoria.Nombres = entity.Nombres;
        //    categoria.Apellidos = entity.Apellidos;
        //    categoria.Telefono = entity.Telefono;
        //    categoria.Direccion = entity.Direccion;
        //    _context.Add(categoria);
        //    _context.SaveChanges();
        //    return categoria;
        //}

        //public Categoria Delete(int id)
        //{
        //    Categoria categoria = _context.Categorias.Find(id);
        //    _context.Categorias.Remove(categoria);
        //    _context.SaveChanges();
        //    return categoria;
        //}

        //public List<Categoria> GetAll()
        //{
        //    List<Categoria> categorias = _context.Categorias.ToList();
        //    return categorias;
        //}

        //public Categoria GetByID(int id)
        //{
        //    Categoria categoria = _context.Categorias.Find(id);
        //    return categoria;
        //}

        //public Categoria Update(Categoria entity)
        //{
        //    //Categoria categoria = _context.Categorias.Find(entity.CategoriaID);
        //    _context.Update(entity);
        //    _context.SaveChanges();
        //    return entity;
        //}
    }
}
