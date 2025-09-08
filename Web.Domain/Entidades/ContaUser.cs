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
        public Guid IdUsuario { get; set; }
        public User? User { get; set; }
        public Guid IdConta { get; set; }
        public Conta? Conta { get; set; }
        public AcessosConta Acesso { get; set; }
    }
}
