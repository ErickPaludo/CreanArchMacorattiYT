using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades.Padrão;

namespace Web.Domain.Entidades
{
    public class ContaUser : Base
    {
        public string IdUsuario { get; set; }
        public string IdConta { get; set; }
        public AcessosConta Acesso { get; set; }
    }
}
