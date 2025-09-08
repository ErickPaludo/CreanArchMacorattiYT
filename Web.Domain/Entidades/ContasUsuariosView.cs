using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Web.Domain.Entidades
{
    public class ContasUsuariosView
    {
        public string IdConta { get; set; }
        public string? Nome { get; set; }
        public string? TituloConta { get; set; }
        public AcessosConta AcessoConta { get; set; }
        public Situacao SituacaoConta { get; set; }
        public Situacao SituacaoUsuario { get; set; }
        public int DiaFechamentoFatura { get; set; }
        public int DiaVencimentoFatura { get; set; }
    }
}
