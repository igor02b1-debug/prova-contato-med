using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova_contato_business.DTO
{
    public class RegistrarContatoDto
    {

        required
        public string NomeContato { get; set; }

        required
        public DateTime DataNascimento { get; set; }

        required
        public char? Sexo { get; set; }
    }
}
