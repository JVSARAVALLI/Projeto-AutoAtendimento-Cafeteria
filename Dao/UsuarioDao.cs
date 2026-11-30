
using Microsoft.Data.Sqlite;
using Projeto_do_semestre.Data;
using Projeto_do_semestre.Models;

namespace Projeto_do_semestre.Dao
{
    public class UsuarioDao
    {
        // Lista todos os funcionários ativos,
        // excluindo os usuários que possuem cargo Cliente.
        public List<Usuario> ListarFuncionarios()
        {
            var lista = new List<Usuario>();

            using var conexao = Banco.ObterConexao();
            conexao.Open();

            var sql = @"
                SELECT
                    id_usuario,
                    nome,
                    email,
                    cargo,
                    cpf,
                    ativo,
                    data_cadastro
                FROM USUARIO
                WHERE cargo IS NOT NULL
                  AND cargo <> 'Cliente'
                  AND ativo = 1
                ORDER BY nome;
            ";

            using var comando = new SqliteCommand(sql, conexao);
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                var usuario = new Usuario
                {
                    IdUsuario = leitor.GetInt32(0),
                    Nome = leitor.GetString(1),
                    Email = leitor.GetString(2),
                    Cargo = leitor.GetString(3),

                    CPF = leitor.IsDBNull(4)
                        ? null
                        : leitor.GetString(4),

                    Ativo = leitor.GetInt32(5) == 1,

                    DataCadastro = leitor.IsDBNull(6)
                        ? DateTime.MinValue
                        : DateTime.Parse(leitor.GetString(6))
                };

                lista.Add(usuario);
            }

            return lista;
        }

        // Busca um funcionário pelo seu identificador.
        public Usuario? BuscarPorId(int id)
        {
            using var conexao = Banco.ObterConexao();
            conexao.Open();

            var sql = @"
                SELECT
                    id_usuario,
                    nome,
                    email,
                    cargo,
                    cpf,
                    ativo,
                    data_cadastro
                FROM USUARIO
                WHERE id_usuario = @id
                  AND cargo <> 'Cliente';
            ";

            using var comando = new SqliteCommand(sql, conexao);

            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();

            if (leitor.Read())
            {
                return new Usuario
                {
                    IdUsuario = leitor.GetInt32(0),
                    Nome = leitor.GetString(1),
                    Email = leitor.GetString(2),
                    Cargo = leitor.GetString(3),

                    CPF = leitor.IsDBNull(4)
                        ? null
                        : leitor.GetString(4),

                    Ativo = leitor.GetInt32(5) == 1,

                    DataCadastro = leitor.IsDBNull(6)
                        ? DateTime.MinValue
                        : DateTime.Parse(leitor.GetString(6))
                };
            }

            return null;
        }

        // Cadastra um novo funcionário
        public void CadastrarFuncionario(Usuario usuario)
        {
            using var conexao = Banco.ObterConexao();
            conexao.Open();

            var sql = @"
                INSERT INTO USUARIO
                (nome, email, senha, cargo, cpf, ativo, data_cadastro)
                VALUES
                (@nome, @email, @senha, @cargo, @cpf, 1, @dataCadastro);
            ";

            using var comando = new SqliteCommand(sql, conexao);

            comando.Parameters.AddWithValue("@nome", usuario.Nome);
            comando.Parameters.AddWithValue("@email", usuario.Email);
            comando.Parameters.AddWithValue("@senha", usuario.Senha);
            comando.Parameters.AddWithValue("@cargo", usuario.Cargo);
            comando.Parameters.AddWithValue("@cpf",
                (object?)usuario.CPF ?? DBNull.Value);
            comando.Parameters.AddWithValue("@dataCadastro",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            comando.ExecuteNonQuery();
        }

        // Atualiza os dados de um funcionário
        public void AtualizarFuncionario(Usuario usuario)
        {
            using var conexao = Banco.ObterConexao();
            conexao.Open();

            var sql = @"
                UPDATE USUARIO
                SET nome = @nome,
                    email = @email,
                    cargo = @cargo,
                    cpf = @cpf
                WHERE id_usuario = @id
                  AND cargo <> 'Cliente';
            ";

            using var comando = new SqliteCommand(sql, conexao);

            comando.Parameters.AddWithValue("@id", usuario.IdUsuario);
            comando.Parameters.AddWithValue("@nome", usuario.Nome);
            comando.Parameters.AddWithValue("@email", usuario.Email);
            comando.Parameters.AddWithValue("@cargo", usuario.Cargo);
            comando.Parameters.AddWithValue("@cpf",
                (object?)usuario.CPF ?? DBNull.Value);

            comando.ExecuteNonQuery();
        }

        // Desativa um funcionário (exclusão lógica)
        public void DesativarFuncionario(int id)
        {
            using var conexao = Banco.ObterConexao();
            conexao.Open();

            var sql = @"
                UPDATE USUARIO
                SET ativo = 0
                WHERE id_usuario = @id
                  AND cargo <> 'Cliente';
            ";

            using var comando = new SqliteCommand(sql, conexao);
            comando.Parameters.AddWithValue("@id", id);

            comando.ExecuteNonQuery();
        }

    }
}

