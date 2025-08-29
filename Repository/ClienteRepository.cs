using DB;
using DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class ClienteRepository : IRepository<Cliente>
    {
        private readonly PosContext _context;

        public ClienteRepository(PosContext context)
        {
            _context = context;
        }

        public async Task<Cliente> Create(Cliente entity)
        {
            _context.Clientes.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Cliente> Delete(int id)
        {
            Cliente cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                return cliente;
            }
            return null;
        }

        public async Task<List<Cliente>> GetAll()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task<Cliente> GetByID(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task<Cliente> Update(Cliente entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        //public Cliente Create(Cliente entity)
        //{
        //    Cliente cliente = new Cliente();
        //    cliente.Nombres = entity.Nombres;
        //    cliente.Apellidos = entity.Apellidos;
        //    cliente.Telefono = entity.Telefono;
        //    cliente.Direccion = entity.Direccion;
        //    _context.Add(cliente);
        //    _context.SaveChanges();
        //    return cliente;
        //}

        //public Cliente Delete(int id)
        //{
        //    Cliente cliente = _context.Clientes.Find(id);
        //    _context.Clientes.Remove(cliente);
        //    _context.SaveChanges();
        //    return cliente;
        //}

        //public List<Cliente> GetAll()
        //{
        //    List<Cliente> clientes = _context.Clientes.ToList();
        //    return clientes;
        //}

        //public Cliente GetByID(int id)
        //{
        //    Cliente cliente = _context.Clientes.Find(id);
        //    return cliente;
        //}

        //public Cliente Update(Cliente entity)
        //{
        //    //Cliente cliente = _context.Clientes.Find(entity.ClienteID);
        //    _context.Update(entity);
        //    _context.SaveChanges();
        //    return entity;
        //}
    }
}
