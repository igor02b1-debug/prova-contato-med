using Prova_contato_business.DTO;
using Prova_contato_business.Exeption;
using Prova_contato_business.Services.Interface;
using prova_contato_domain.Interface;
using prova_contato_domain.Models;

namespace Prova_contato_business.Services
{
    public class ContatoService : IContatoService
    {
        private readonly IContatoRepository _repository;

        public ContatoService(IContatoRepository repository)
        {
            _repository = repository;
        }

        public async Task<ContatoDto> CriarAsync(RegistrarContatoDto dto)
        {

            var contato = Contato.Criar(dto.NomeContato, dto.DataNascimento, dto.Sexo);

            await _repository.AdicionarAsync(contato);
            await _repository.SalvarAsync();

            return MapearParaDto(contato);
        }

        public async Task<ContatoDto> AtualizarAsync(int id, RegistrarContatoDto dto)
        {
            var contato = await _repository.ObterPorIdAsync(x => x.Id == id && x.Ativo);

            if (contato == null)
                throw new NotFoundException($"Contato com ID {id} não encontrado ou inativo.");

            contato.AtualizarDados(dto.NomeContato, dto.DataNascimento, dto.Sexo);

            await _repository.SalvarAsync();

            return MapearParaDto(contato);
        }

        public async Task DesativarAsync(int id)
        {
            var contato = await _repository.ObterPorIdAsync(x => x.Id == id && x.Ativo);

            if (contato == null)
                throw new NotFoundException($"Contato com ID {id} não encontrado ou inativo.");

            contato.Desativar(); 

            await _repository.SalvarAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var contato = await _repository.ObterPorIdAsync(x => x.Id == id && x.Ativo);

            if (contato == null)
                throw new NotFoundException($"Contato com ID {id} não encontrado ou inativo.");

            await _repository.RemoverAsync(contato);
            await _repository.SalvarAsync();
        }

        public async Task<ContatoDto> ObterPorIdAsync(int id)
        {
            var contato = await _repository.ObterPorIdAsync(x => x.Id == id && x.Ativo);

            if (contato == null)
                throw new NotFoundException($"Contato com ID {id} não encontrado ou inativo.");

            return MapearParaDto(contato);
        }

        public async Task<List<ContatoDto>> ListarAtivosAsync()
        {
            var contatos = await _repository.ListarAtivosAsync(x => x.Ativo);

            if (contatos == null) return new List<ContatoDto>();

            return contatos.Select(MapearParaDto).ToList();
        }

        private ContatoDto MapearParaDto(Contato contato)
        {
            return new ContatoDto
            {
                Id = contato.Id,
                NomeContato = contato.NomeContato,
                DataNascimento = contato.DataNascimento,
                Sexo = contato.Sexo,
                Ativo = contato.Ativo,
                Idade = contato.Idade 
            };
        }
    }
}
