using sigemac.Configs;
using sigemac.Models;

namespace sigemac.DAO
{
    public class ProdutoDAO
    {
        private readonly Conexao _conexao;

        public ProdutoDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Produto> Listar()
        {
            var lista = new List<Produto>();

            using var con = _conexao.GetConnection();

            string sql = "SELECT * FROM produto inner join fornecedor on (id_forn_fk = id_forn);";
            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                var produto = new Produto();

                produto.Id = leitor.GetInt32("id_pro");
                produto.Nome = leitor.GetString("nome_pro");
                produto.Quantidade = leitor.GetInt32("quantidade_pro");
                produto.Preco = leitor.GetDecimal("preco_pro");
                produto.Descricao = leitor.GetString("descricao_pro");

                var fornecedor = new Fornecedor();

                fornecedor.Id = leitor.GetInt32("id_forn");
                fornecedor.Nome = leitor.GetString("nome_forn");

                produto.Fornecedor = fornecedor;

                lista.Add(produto);
            }

            return lista;
        }

        public void Inserir(Produto produto)
        {
            using var con = _conexao.GetConnection();

            string sql = "INSERT INTO produto (nome_pro, quantidade_pro, preco_pro, descricao_pro) VALUES (@nome, @quantidade, @preco, @descricao)";
            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            comando.Parameters.AddWithValue("@nome", produto.Nome);
            comando.Parameters.AddWithValue("@quantidade", produto.Quantidade);
            comando.Parameters.AddWithValue("@preco", produto.Preco);
            comando.Parameters.AddWithValue("@descricao", produto.Descricao);

            comando.ExecuteNonQuery();
        }

        public void Atualizar(Produto produto)
        {
            using var con = _conexao.GetConnection();

            string sql = @"UPDATE produto
                           SET nome_pro = @nome,
                               quantidade_pro = @quantidade,
                               preco_pro = @preco,
                               descricao_pro = @descricao
                           WHERE id_pro = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            comando.Parameters.AddWithValue("@nome", produto.Nome);
            comando.Parameters.AddWithValue("@quantidade", produto.Quantidade);
            comando.Parameters.AddWithValue("@preco", produto.Preco);
            comando.Parameters.AddWithValue("@descricao", produto.Descricao);
            comando.Parameters.AddWithValue("@id", produto.Id);

            comando.ExecuteNonQuery();
        }

        public void Excluir(int id)
        {
            using var con = _conexao.GetConnection();

            using var transacao = con.BeginTransaction();

            try
            {
                string sqlRegistro = @"DELETE FROM registro
                                       WHERE id_pro_fk = @id";

                using var comandoRegistro = con.CreateCommand();
                comandoRegistro.CommandText = sqlRegistro;
                comandoRegistro.Transaction = transacao;
                comandoRegistro.Parameters.AddWithValue("@id", id);

                comandoRegistro.ExecuteNonQuery();


                string sqlVenda = @"DELETE FROM venda
                                    WHERE id_pro_fk = @id";

                using var comandoVenda = con.CreateCommand();
                comandoVenda.CommandText = sqlVenda;
                comandoVenda.Transaction = transacao;
                comandoVenda.Parameters.AddWithValue("@id", id);

                comandoVenda.ExecuteNonQuery();


                string sqlProduto = @"DELETE FROM produto
                                      WHERE id_pro = @id";

                using var comandoProduto = con.CreateCommand();
                comandoProduto.CommandText = sqlProduto;
                comandoProduto.Transaction = transacao;
                comandoProduto.Parameters.AddWithValue("@id", id);

                comandoProduto.ExecuteNonQuery();

                transacao.Commit();
            }
            catch
            {
                transacao.Rollback();
                throw;
            }
        }
    }
}