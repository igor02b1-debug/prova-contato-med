using Microsoft.EntityFrameworkCore;
using prova_contato_data.Context;
using prova_contato_domain.Interface;
using prova_contato_domain.Models;
using System.Linq.Expressions;


namespace prova_contato_data.Repositories
{
    public class ContatoRepository : IContatoRepository
    {
        private readonly AppDbContext _context;

        public ContatoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Contato contato)
        {
            await _context.Contatos.AddAsync(contato);
        }

        public Task AtualizarAsync(Contato contato)
        {
            _context.Contatos.Update(contato);
            return Task.CompletedTask;
        }

        public Task RemoverAsync(Contato contato)
        {
            _context.Contatos.Remove(contato);
            return Task.CompletedTask;
        }

        public async Task<Contato> ObterPorIdAsync(Expression<Func<Contato, bool>> filtro = null)
        {
            IQueryable<Contato> query = _context.Contatos;

            if (filtro != null)
                query = query.Where(filtro);

            return await query
                .FirstOrDefaultAsync();
        }

        public async Task<List<Contato>> ListarAtivosAsync(Expression<Func<Contato, bool>> filtro = null)
        {
            IQueryable<Contato> query = _context.Contatos;

            if (filtro != null)
                query = query.Where(filtro);

            return await query
                .OrderBy(c => c.NomeContato)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> SalvarAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
