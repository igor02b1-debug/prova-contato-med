using prova_contato_domain.Models;

namespace Testes
{
    public class UnitTest1
    {
        [Fact(DisplayName = "Deve criar contato com sucesso quando dados são válidos")]
        public void Criar_ComDadosValidos_DeveRetornarContato()
        {
            // Arrange
            var nome = "João Silva";
            var dataNascimento = DateTime.Today.AddYears(-20);
            char? sexo = 'M';

            // Act
            var contato = Contato.Criar(nome, dataNascimento, sexo);

            // Assert
            Assert.NotNull(contato);
            Assert.Equal(nome, contato.NomeContato);
            Assert.Equal(dataNascimento, contato.DataNascimento);
            Assert.Equal(sexo, contato.Sexo);
            Assert.True(contato.Ativo);
            Assert.Equal(20, contato.Idade);
        }

        [Fact(DisplayName = "Não deve criar contato menor de 18 anos")]
        public void Criar_MenorDeIdade_DeveLancarException()
        {
            // Arrange
            var nome = "Menor de Idade";
            var dataNascimento = DateTime.Today.AddYears(-17);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                Contato.Criar(nome, dataNascimento, 'M'));

            Assert.Contains("O contato deve ser maior de idade", ex.Message);
        }

        [Fact(DisplayName = "Não deve criar contato com idade igual a 0")]
        public void Criar_IdadeZero_DeveLancarExceptionEspecifica()
        {
            // Arrange
            var nome = "Bebê";

            var dataNascimento = DateTime.Today.AddMonths(-1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                Contato.Criar(nome, dataNascimento, 'F'));

            Assert.Contains("A idade não pode ser igual a zero", ex.Message);
        }

        [Fact(DisplayName = "Não deve criar contato com data de nascimento futura")]
        public void Criar_DataFutura_DeveLancarException()
        {
            // Arrange
            var nome = "Igor de lima";
            var dataNascimento = DateTime.Today.AddDays(1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                Contato.Criar(nome, dataNascimento, 'M'));

            Assert.Contains("A data de nascimento não pode ser maior que a data de hoje", ex.Message);
        }

        [Theory(DisplayName = "Não deve criar contato com sexo inválido")]
        [InlineData('X')]
        [InlineData('a')]
        public void Criar_SexoInvalido_DeveLancarException(char sexoInvalido)
        {
            // Arrange
            var nome = "Teste Sexo";
            var dataNascimento = DateTime.Today.AddYears(-20);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                Contato.Criar(nome, dataNascimento, sexoInvalido));

            Assert.Contains("Sexo deve ser 'M' ou 'F'", ex.Message);
        }

        [Fact(DisplayName = "Deve permitir criar contato com sexo nulo")]
        public void Criar_SexoNulo_DevePermitir()
        {
            // Arrange
            var nome = "Sem Sexo Definido";
            var dataNascimento = DateTime.Today.AddYears(-30);

            // Act
            var contato = Contato.Criar(nome, dataNascimento, null);

            // Assert
            Assert.Null(contato.Sexo);
        }

        [Fact(DisplayName = "Deve atualizar dados com sucesso")]
        public void AtualizarDados_Validos_DeveAlterarPropriedades()
        {
            // Arrange
            var contato = Contato.Criar("Antigo", DateTime.Today.AddYears(-20), 'M');
            var novoNome = "Novo Nome";
            var novaData = DateTime.Today.AddYears(-25);
            var novoSexo = 'F';

            // Act
            contato.AtualizarDados(novoNome, novaData, novoSexo);

            // Assert
            Assert.Equal(novoNome, contato.NomeContato);
            Assert.Equal(novaData, contato.DataNascimento);
            Assert.Equal(novoSexo, contato.Sexo);
            Assert.Equal(25, contato.Idade);
        }


        [Fact(DisplayName = "Não deve permitir atualizar para uma data que torne o contato menor de idade")]
        public void AtualizarDados_TornandoMenorDeIdade_DeveFalhar()
        {
            // Arrange
            var contato = Contato.Criar("Adulto", DateTime.Today.AddYears(-20), 'M');

            var novaDataInvalida = DateTime.Today.AddYears(-10);
        }


        [Fact(DisplayName = "Deve desativar um contato ativo")]
        public void Desativar_ContatoAtivo_DeveTornarInativo()
        {
            // Arrange
            var contato = Contato.Criar("Ativo", DateTime.Today.AddYears(-20), 'M');
            Assert.True(contato.Ativo);

            // Act
            contato.Desativar();

            // Assert
            Assert.False(contato.Ativo);
        }

        [Fact(DisplayName = "Desativar contato já inativo não deve gerar erro")]
        public void Desativar_ContatoJaInativo_NaoFazNada()
        {
            // Arrange
            var contato = Contato.Criar("Ativo", DateTime.Today.AddYears(-20), 'M');
            contato.Desativar(); 
            Assert.False(contato.Ativo);

            // Act
            contato.Desativar(); 

            // Assert
            Assert.False(contato.Ativo);
        }

        [Fact(DisplayName = "Deve calcular idade corretamente se aniversário ainda não ocorreu este ano")]
        public void Idade_AniversarioNaoOcorreu_DeveDescontarUmAno()
        {
            // Arrange
            var hoje = DateTime.Today;
            var dataNascimento = hoje.AddYears(-20).AddDays(1); 

            // Act

            var contato = Contato.Criar("Teste Idade", dataNascimento, 'M');

            // Assert
            Assert.Equal(19, contato.Idade);
        }
    }
}