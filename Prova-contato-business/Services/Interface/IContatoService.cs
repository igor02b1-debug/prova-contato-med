using Prova_contato_business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova_contato_business.Services.Interface
{
    public interface IContatoService
    {
        Task<ContatoDto> CriarAsync(RegistrarContatoDto dto);
        Task<ContatoDto> AtualizarAsync(int id, RegistrarContatoDto dto);
        Task DesativarAsync(int id);
        Task ExcluirAsync(int id);
        Task<ContatoDto> ObterPorIdAsync(int id);
        Task<List<ContatoDto>> ListarAtivosAsync();
    }

}
