using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prova_contato_domain.Models
{
    public abstract class Entity
    {
        public int Id { get; protected set; }

        protected Entity()
        {

        }
    }
}
