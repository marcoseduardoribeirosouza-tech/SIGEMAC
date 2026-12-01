
using sigemac.Configs;
using sigemac.Models;
using System.Data;

namespace sigemac.DAO
{
    public class EntregadorDAO
    {
        private readonly Conexao _conexao;

        public EntregadorDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Entregador> Listar()
        {
            var lista = new List<Entregador>();

            using var con = _conexao.GetConnection();

            string sql = "SELECT * FROM entregador";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                var entregador = new Entregador();

                entregador.Id = leitor.GetInt32("id_entr");
                entregador.Nome = DAOHelper.GetString(leitor, "nome_entr");
                entregador.Telefone = DAOHelper.GetString(leitor, "telefone_entr");
                entregador.CNH = DAOHelper.GetString(leitor, "cnh_entr");
                entregador.Descricao = DAOHelper.GetString(leitor, "descricao_entr");
                entregador.DataCadastro = leitor.GetDateTime("data_cadastro_entr");

                if (!leitor.IsDBNull(leitor.GetOrdinal("data_nasc_entr")))
                {
                    entregador.DataNascimento = leitor.GetDateTime("data_nasc_entr");
                }

                lista.Add(entregador);
            }

            return lista;
        }

        public void Inserir(Entregador entregador)
        {
            try
            {
                using var con = _conexao.GetConnection();

                string sql = @"INSERT INTO entregador
                    (nome_entr, telefone_entr, cnh_entr,
                     data_cadastro_entr, descricao_entr)
                    VALUES
                    (@nome, @telefone, @CNH, @dataCadastro, @descricao);";

                using var comando = con.CreateCommand();
                comando.CommandText = sql;

                comando.Parameters.AddWithValue("@nome", entregador.Nome);
                comando.Parameters.AddWithValue("@telefone", entregador.Telefone);
                comando.Parameters.AddWithValue("@CNH", entregador.CNH);
                comando.Parameters.AddWithValue("@dataCadastro", entregador.DataCadastro);
                comando.Parameters.AddWithValue("@descricao", entregador.Descricao);

                comando.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
        }

        // Busca um entregador pelo ID
        public Entregador? ObterPorId(int id)
        {
            var lista = Listar();

            return lista.Find(entregador => entregador.Id == id);
        }


		public void Atualizar(Entregador entregador)
		{
            try
            {
                using var con = _conexao.GetConnection();
                string sql = @"
                    UPDATE entregador
                    SET nome_entr = @nome,
                        cnh_entr = @CNH,
                        telefone_entr = @telefone,
                        data_cadastro_entr = @dataCadastro,
                        descricao_entr = @descricao
                    WHERE id_entr = @id;
                ";
                using var comando = con.CreateCommand();
                comando.CommandText = sql;
                comando.Parameters.AddWithValue("@nome", entregador.Nome);
                comando.Parameters.AddWithValue("@telefone", entregador.Telefone);
                comando.Parameters.AddWithValue("@CNH", entregador.CNH);
                comando.Parameters.AddWithValue("@dataCadastro", entregador.DataCadastro);
                comando.Parameters.AddWithValue("@descricao", entregador.Descricao);
				comando.Parameters.AddWithValue("@id", entregador.Id);
				comando.ExecuteNonQuery();
			}
			catch
			{
				throw;
			}
		}

		// Exclui um entregador pelo ID
		public void Excluir(int id)
        {
            using var con = _conexao.GetConnection();

            // Verifica se existem registros vinculados ao entregador
            string sqlVerificar = @"
                SELECT COUNT(*)
                FROM registro
                WHERE id_entr_fk = @id;
            ";

            using var comandoVerificar = con.CreateCommand();
            comandoVerificar.CommandText = sqlVerificar;
            comandoVerificar.Parameters.AddWithValue("@id", id);

            int quantidade = Convert.ToInt32(
                comandoVerificar.ExecuteScalar()
            );

            if (quantidade > 0)
            {
                throw new InvalidOperationException(
                    "Não é possível excluir este entregador, pois ele possui registros vinculados."
                );
            }

            // Realiza a exclusão
            string sqlExcluir = @"
                DELETE FROM entregador
                WHERE id_entr = @id;
            ";

            using var comandoExcluir = con.CreateCommand();
            comandoExcluir.CommandText = sqlExcluir;
            comandoExcluir.Parameters.AddWithValue("@id", id);

            int linhasAfetadas = comandoExcluir.ExecuteNonQuery();

            if (linhasAfetadas == 0)
            {
                throw new InvalidOperationException(
                    "Entregador não encontrado."
                );
            }
        }
    }
}
