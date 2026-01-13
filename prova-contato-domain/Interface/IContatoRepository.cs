using prova_contato_domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace prova_contato_domain.Interface
{
    public interface IContatoRepository
    {
        Task AdicionarAsync(Contato contato);
        Task<List<Contato>> ListarAtivosAsync(Expression<Func<Contato, bool>> filtro = null);
        Task<Contato> ObterPorIdAsync(Expression<Func<Contato, bool>> filtro = null);
        Task AtualizarAsync(Contato contato);
        Task RemoverAsync(Contato contato);
        Task<int> SalvarAsync();
    }
}
