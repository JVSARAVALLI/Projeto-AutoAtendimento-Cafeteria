using Microsoft.Data.Sqlite;
using Projeto_do_semestre.Data;
using Projeto_do_semestre.Models;

namespace Projeto_do_semestre.Dao
{
    public class InsumoDao
    {
        public List<Insumo> ListarTodos()
        {
            var lista = new List<Insumo>();

            using var conexao = Banco.ObterConexao();
            conexao.Open();

            var sql = @"
                SELECT
                    id_insumo,
                    nome,
                    unidade_medida,
                    quantidade_estoque,
                    estoque_minimo,
                    custo_unitario
                FROM INSUMOS
                ORDER BY nome;";

            using var cmd = new SqliteCommand(sql, conexao);
            using var leitor = cmd.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(new Insumo
                {
                    IdInsumo = leitor.GetInt32(0),
                    Nome = leitor.GetString(1),
                    UnidadeMedida = leitor.GetString(2),
                    QuantidadeEstoque = leitor.GetDecimal(3),
                    EstoqueMinimo = leitor.GetDecimal(4),
                    CustoUnitario = leitor.GetDecimal(5)
                });
            }

            return lista;
        }
    }
}
