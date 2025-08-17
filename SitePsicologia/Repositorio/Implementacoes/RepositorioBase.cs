using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SitePsicologia.Repositorio.Interfaces;
using System.Reflection.Metadata.Ecma335;

namespace SitePsicologia.Repositorio.Implementacoes
{
    public class RepositorioBase<T> : IRepositorioBase<T> where T : class
    {
        private readonly Context _context;

        public RepositorioBase(Context _context)
        {
            this._context = _context;
        }

        public void Adicionar(T entidade)
        {
            _context.AddAsync(entidade);
            _context.SaveChanges();
        }

        public async Task AdicionarAsync(T entidade)
        {
            await _context.Set<T>().AddAsync(entidade);
            await _context.SaveChangesAsync();
        }

        public void AdicionarVarios(IEnumerable<T> entidades)
        {
            _context.Set<T>().AddRange(entidades);
            _context.SaveChanges();
        }

        public async Task AdicionarVariosAsync(IEnumerable<T> entidades)
        {
            await _context.Set<T>().AddRangeAsync(entidades);
            await _context.SaveChangesAsync();
        }

        public void Atualizar(T entidade)
        {
            _context.Set<T>().Update(entidade);
            _context.SaveChanges();

        }

        public async Task AtualizarAsync(T entidade)
        {
            _context.Set<T>().Update(entidade);
            await _context.SaveChangesAsync();
        }

        public T BuscarPorId(int id)
        {
            return _context.Set<T>().Find(id);
        }

        public async Task<T> BuscarPorIdAsync(int id)
        {
            var entidade = await _context.Set<T>().FindAsync(id);

            if (entidade == null)
            {
                throw new KeyNotFoundException($"{typeof(T).Name} com o Id {id.ToString()} Não foi encontrado.");
            }

            return entidade;
        }

        public IEnumerable<T> BuscarTodos()
        {
            return _context.Set<T>().ToList();
        }

        public async Task<IEnumerable<T>> BuscarTodosAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public void Excluir(T entidade)
        {
            _context.Remove(entidade);
        }

        public void ExcluirVarios(IEnumerable<T> lista)
        {
            _context.RemoveRange(lista);
            _context.SaveChanges();

        }
    }
}
