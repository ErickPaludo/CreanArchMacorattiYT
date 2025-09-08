using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades.Padrão;

namespace Web.Domain.Entidades
{
    public sealed class Conta : Base
    {
        public string? Titulo { get; set; }
        public int DiaFechamentoFatura { get; set; }
        public int DiaVencimento { get; set; }
    }
}
