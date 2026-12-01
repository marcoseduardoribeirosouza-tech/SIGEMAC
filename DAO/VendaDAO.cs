
using sigemac.Configs;
using sigemac.Models;

namespace sigemac.DAO
{
    public class VendaDAO
    {
        private readonly Conexao _conexao;

        public VendaDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Venda> Listar()
        {
            try
            {
                var lista = new List<Venda>();

                using var con = _conexao.GetConnection();

                string sql = @"
                    SELECT * FROM venda
                    LEFT JOIN Cliente ON (id_cli_fk = id_cli)
                    LEFT JOIN produto ON (id_pro_fk = id_pro)
                    LEFT JOIN entregador ON (id_entr_fk = id_entr)
                    LEFT JOIN endereco ON (id_end_fk = id_end)
                    LEFT JOIN cidade ON (id_cid_fk = id_cid)
                    LEFT JOIN estado ON (id_est_fk = id_est)
                    LEFT JOIN fornecedor ON (id_forn_fk = id_forn);
                ";

                using var comando = con.CreateCommand();
                comando.CommandText = sql;

                using var leitor = comando.ExecuteReader();

                while (leitor.Read())
                {
                    var venda = new Venda();

                    venda.Id = leitor.GetInt32("id_vend");

                    var dataRegistro = DAOHelper.GetDateTime(leitor, "data_registro_vend");

                    if (dataRegistro.HasValue)
                    {
                        venda.DataRegistro = DateOnly.FromDateTime(dataRegistro.Value);
                    }
                    else
                    {
                        venda.DataRegistro = null;
                    }

                    venda.Descricao = DAOHelper.GetString(leitor, "descricao_vend");

                    #region cliente

                    if (!DAOHelper.IsNull(leitor, "id_cli"))
                    {
                        var cliente = new Cliente();

                        cliente.Id = leitor.GetInt32("id_cli");
                        cliente.Nome = DAOHelper.GetString(leitor, "nome_cli");
                        cliente.Email = DAOHelper.GetString(leitor, "email_cli");
                        cliente.Telefone = DAOHelper.GetString(leitor, "telefone_cli");
                        cliente.Observacao = DAOHelper.GetString(leitor, "observacao_cli");
                        cliente.Cpf = DAOHelper.GetString(leitor, "cpf_cli");

                        if (!DAOHelper.IsNull(leitor, "id_end"))
                        {
                            var endereco = new Endereco();

                            endereco.Id = leitor.GetInt32("id_end");

                            endereco.Numero = DAOHelper.IsNull(leitor, "numero_end")
                                ? 0 : leitor.GetInt32("numero_end");

                            endereco.Logradouro = DAOHelper.GetString(leitor, "logradouro_end");
                            endereco.Bairro = DAOHelper.GetString(leitor, "bairro_end");

                            if (!DAOHelper.IsNull(leitor, "id_cid"))
                            {
                                var cidade = new Cidade();

                                cidade.Id = leitor.GetInt32("id_cid");
                                cidade.Nome = DAOHelper.GetString(leitor, "nome_cid");

                                if (!DAOHelper.IsNull(leitor, "id_est"))
                                {
                                    var estado = new Estado();

                                    estado.Id = leitor.GetInt32("id_est");
                                    estado.Nome = DAOHelper.GetString(leitor, "nome_est");
                                    estado.Sigla = DAOHelper.GetString(leitor, "sigla_est");

                                    cidade.Estado = estado;
                                }

                                endereco.Cidade = cidade;
                            }

                            cliente.Endereco = endereco;
                        }

                        venda.Cliente = cliente;
                    }

                    #endregion cliente

                    #region produto

                    if (!DAOHelper.IsNull(leitor, "id_pro"))
                    {
                        var produto = new Produto();

                        produto.Id = leitor.GetInt32("id_pro");
                        produto.Nome = DAOHelper.GetString(leitor, "nome_pro");

                        produto.Quantidade = DAOHelper.IsNull(leitor, "quantidade_pro")
                            ? 0 : leitor.GetInt32("quantidade_pro");

                        produto.Preco = DAOHelper.IsNull(leitor, "preco_pro")
                            ? 0 : leitor.GetDecimal("preco_pro");

                        produto.Descricao = DAOHelper.GetString(leitor, "descricao_pro");

                        if (!DAOHelper.IsNull(leitor, "id_forn"))
                        {
                            var fornecedor = new Fornecedor();

                            fornecedor.Id = leitor.GetInt32("id_forn");
                            fornecedor.Nome = DAOHelper.GetString(leitor, "nome_forn");

                            produto.Fornecedor = fornecedor;
                        }

                        venda.Produto = produto;
                    }

                    #endregion produto

                    #region entregador

                    if (!DAOHelper.IsNull(leitor, "id_entr"))
                    {
                        var entregador = new Entregador();

                        entregador.Id = leitor.GetInt32("id_entr");
                        entregador.Nome = DAOHelper.GetString(leitor, "nome_entr");
                        entregador.Telefone = DAOHelper.GetString(leitor, "telefone_entr");
                        entregador.CNH = DAOHelper.GetString(leitor, "cnh_entr");
                        entregador.Descricao = DAOHelper.GetString(leitor, "descricao_entr");

                        var dataNascimento = DAOHelper.GetDateTime(leitor, "data_nasc_entr");

                        entregador.DataNascimento = dataNascimento ?? DateTime.MinValue;

                        var dataCadastro = DAOHelper.GetDateTime(leitor, "data_cadastro_entr");

                        entregador.DataCadastro = dataCadastro ?? DateTime.MinValue;

                        venda.Entregador = entregador;
                    }

                    #endregion entregador

                    lista.Add(venda);
                }

                return lista;
            }
            catch
            {
                throw;
            }
        }

        public void Inserir(Venda venda)
        {
            try
            {
                using var con = _conexao.GetConnection();

                string sql = @"INSERT INTO venda
                (id_vend, data_registro_vend, descricao_vend, id_cli_fk, id_pro_fk, id_entr_fk)
                VALUES
                (@id, @dataRegistro, @descricao, @cliente, @produto, @entregador)";

                using var comando = con.CreateCommand();
                comando.CommandText = sql;

                comando.Parameters.AddWithValue("@id", venda.Id);
                comando.Parameters.AddWithValue("@dataRegistro", venda.DataRegistro!.Value.ToDateTime(TimeOnly.MinValue));
                comando.Parameters.AddWithValue("@descricao", venda.Descricao);
                comando.Parameters.AddWithValue("@cliente", venda.Cliente.Id);
                comando.Parameters.AddWithValue("@produto", venda.Produto.Id);
                comando.Parameters.AddWithValue("@entregador", venda.Entregador.Id);

                comando.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
        }

        public void Atualizar(Venda venda)
        {
            try
            {
                using var con = _conexao.GetConnection();

                string sql = @"UPDATE venda
                       SET data_registro_vend = @dataRegistro,
                           descricao_vend = @descricao,
                           id_cli_fk = @cliente,
                           id_pro_fk = @produto,
                           id_entr_fk = @entregador
                       WHERE id_vend = @id";

                using var comando = con.CreateCommand();
                comando.CommandText = sql;

                comando.Parameters.AddWithValue("@dataRegistro",
                    venda.DataRegistro!.Value.ToDateTime(TimeOnly.MinValue));

                comando.Parameters.AddWithValue("@descricao", venda.Descricao);
                comando.Parameters.AddWithValue("@cliente", venda.Cliente.Id);
                comando.Parameters.AddWithValue("@produto", venda.Produto.Id);
                comando.Parameters.AddWithValue("@entregador", venda.Entregador.Id);
                comando.Parameters.AddWithValue("@id", venda.Id);

                comando.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
        }

        // Exclui uma venda pelo ID
        public void Excluir(int id)
        {
            try
            {
                using var con = _conexao.GetConnection();
                using var transacao = con.BeginTransaction();

                try
                {
                    // Exclui os registros vinculados à venda
                    string sqlRegistro = @"
                        DELETE FROM registro
                        WHERE id_vend_fk = @id";

                    using var comandoRegistro = con.CreateCommand();
                    comandoRegistro.Transaction = transacao;
                    comandoRegistro.CommandText = sqlRegistro;
                    comandoRegistro.Parameters.AddWithValue("@id", id);

                    comandoRegistro.ExecuteNonQuery();

                    // Exclui a venda
                    string sqlVenda = @"
                        DELETE FROM venda
                        WHERE id_vend = @id";

                    using var comandoVenda = con.CreateCommand();
                    comandoVenda.Transaction = transacao;
                    comandoVenda.CommandText = sqlVenda;
                    comandoVenda.Parameters.AddWithValue("@id", id);

                    comandoVenda.ExecuteNonQuery();

                    transacao.Commit();
                }
                catch
                {
                    transacao.Rollback();
                    throw;
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
