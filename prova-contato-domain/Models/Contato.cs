using System.ComponentModel.DataAnnotations.Schema;

namespace prova_contato_domain.Models
{
    public class Contato : Entity
    {
        public string NomeContato { get; private set; }
        public DateTime DataNascimento { get; private set; }
        public char? Sexo { get; private set; }
        public bool Ativo { get; private set; }
        [NotMapped]
        public int Idade
        {
            get
            {
                var hoje = DateTime.Today;
                var idade = hoje.Year - DataNascimento.Year;
                if (DataNascimento.Date > hoje.AddYears(-idade))
                    idade--;

                return idade;
            }
        }

        protected Contato() { }

        private Contato(string nomeContato, DateTime dtNascimento, char? sexo)

        {
            NomeContato = nomeContato;
            DataNascimento = dtNascimento;
            Sexo = sexo;
            Ativo = true;
        }

        public static Contato Criar(string nomeContato, DateTime dtNascimento, char? sexo = null)
        {
            Validar(nomeContato, dtNascimento, sexo);

            var contato = new Contato(nomeContato, dtNascimento, sexo);

            ValidarIdade(contato.Idade);

            return contato;
        }

        private static void Validar(string nomeContato, DateTime dtNascimento, char? sexo)
        {

            if (dtNascimento > DateTime.Today)
                throw new ArgumentException("A data de nascimento não pode ser maior que a data de hoje.", nameof(dtNascimento));

            if (sexo.HasValue && sexo != 'M' && sexo != 'F')
                throw new ArgumentException("Sexo deve ser 'M' ou 'F'.", nameof(sexo));
        }

        private static void ValidarIdade(int idade)
        {

            if (idade == 0)
                throw new ArgumentException($"A idade não pode ser igual a zero. Idade atual: {idade} anos.");

            if (idade < 18)
                throw new ArgumentException($"O contato deve ser maior de idade. Idade atual: {idade} anos.");

        }

        public void AtualizarDados(string nomeContato, DateTime dtNascimento, char? sexo)
        {
            Validar(nomeContato, dtNascimento, sexo);

            NomeContato = nomeContato;
            DataNascimento = dtNascimento;
            Sexo = sexo;

            ValidarIdade(this.Idade);
        }

        public void Desativar()
        {
            if (!Ativo)
                return;

            Ativo = false;
        }
    }
}
