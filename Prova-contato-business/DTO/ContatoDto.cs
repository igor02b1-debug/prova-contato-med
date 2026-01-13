using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova_contato_business.DTO
{
    public class ContatoDto
    {
        public int Id { get; set; }

        required
        public string NomeContato { get; set; }

        required
        public DateTime DataNascimento { get; set; }

        required
        public char? Sexo { get; set; }

        public bool Ativo { get; set; }
        public int Idade { get; set; }
    }
}
