using Dapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades;
using Web.Domain.Interfaces;


namespace Web.Persistence
{
    public class RepositoryContasUsuarioView : IRepositoryContasUsuarioView
    {
        private readonly AppDbContext _context;
        public RepositoryContasUsuarioView(AppDbContext context)
        {
            _context = context;
        }   
        public async Task<List<ContasUsuariosView>> GetAll()
        {
            using var connection = _context.Database.GetDbConnection();
            var sql = $@"select 
c.id as IdConta,
us.PrimeiroNome || ' ' || us.SegundoNome as Nome,
c.Titulo as TituloConta,
cs.Acesso as AcessoConta, 
cs.Status as SituacaoUsuario,
c.Status as SituacaoConta, 
c.DiaVencimento as DiaVencimentoFatura,
c.DiaFechamentoFatura as DiaFechamentoFatura from Users us
inner join ContasUsuarios cs 
on cs.IdUsuario = us.Id 
inner join Contas c 
on c.Id = cs.IdConta";
            if(connection.State != System.Data.ConnectionState.Closed)
                await connection.OpenAsync();

            var result = await connection.QueryAsync<ContasUsuariosView>(sql);
            return result.AsList();
        }
    }
}
