using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Web.Domain.Entidades.Padrão
{
    public abstract class Base
    {
        public string Id { get; set; }
        public Situacao Status { get; set; }
    }
}
