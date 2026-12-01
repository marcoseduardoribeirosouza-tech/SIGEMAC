
using sigemac.Configs;
using sigemac.Models;

namespace sigemac.DAO
{
    public class RegistroDAO
    {
        private readonly Conexao _conexao;

        public RegistroDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Registro> Listar()
        {
            var lista = new List<Registro>();

            using var con = _conexao.GetConnection();

            string sql = "SELECT * FROM registro " +
                "left join Cliente on (registro.id_cli_fk = cliente.id_cli) " +
                "left join Venda on (registro.id_vend_fk = venda.id_vend) " +
                "left join Entregador on (registro.id_entr_fk = entregador.id_entr) " +
                "left join Produto on (venda.id_pro_fk = produto.id_pro) " +
                "left join Fornecedor on (produto.id_forn_fk = fornecedor.id_forn)";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                var registro = new Registro();

                registro.Id = leitor.GetInt32("id_reg");
                registro.Status = DAOHelper.GetString(leitor, "status_reg");

                // Cliente
                var cliente = new Cliente();

                if (!DAOHelper.IsNull(leitor, "id_cli"))
                {
                    cliente.Id = leitor.GetInt32("id_cli");
                    cliente.Nome = DAOHelper.GetString(leitor, "nome_cli");
                    cliente.Cpf = DAOHelper.GetString(leitor, "cpf_cli");
                    cliente.Email = DAOHelper.GetString(leitor, "email_cli");
                    cliente.Telefone = DAOHelper.GetString(leitor, "telefone_cli");
                }

                registro.Cliente = cliente;

                // Entregador
                var entregador = new Entregador();

                if (!DAOHelper.IsNull(leitor, "id_entr"))
                {
                    entregador.Id = leitor.GetInt32("id_entr");
                    entregador.Nome = DAOHelper.GetString(leitor, "nome_entr");
                    entregador.Telefone = DAOHelper.GetString(leitor, "telefone_entr");
                    entregador.CNH = DAOHelper.GetString(leitor, "cnh_entr");
                    entregador.Descricao = DAOHelper.GetString(leitor, "descricao_entr");

                    entregador.DataNascimento =
                        DAOHelper.GetDateTime(leitor, "data_nasc_entr").GetValueOrDefault();

                    entregador.DataCadastro =
                        DAOHelper.GetDateTime(leitor, "data_cadastro_entr").GetValueOrDefault();
                }

                registro.Entregador = entregador;

                // Produto
                var produto = new Produto();

                if (!DAOHelper.IsNull(leitor, "id_pro"))
                {
                    produto.Id = leitor.GetInt32("id_pro");
                    produto.Nome = DAOHelper.GetString(leitor, "nome_pro");

                    if (!DAOHelper.IsNull(leitor, "quantidade_pro"))
                        produto.Quantidade = leitor.GetInt32("quantidade_pro");

                    if (!DAOHelper.IsNull(leitor, "preco_pro"))
                        produto.Preco = leitor.GetDecimal("preco_pro");

                    produto.Descricao = DAOHelper.GetString(leitor, "descricao_pro");
                }

                registro.Produto = produto;

                // Fornecedor
                var fornecedor = new Fornecedor();

                if (!DAOHelper.IsNull(leitor, "id_forn"))
                {
                    fornecedor.Id = leitor.GetInt32("id_forn");
                    fornecedor.Nome = DAOHelper.GetString(leitor, "nome_forn");
                    fornecedor.Cnpj = DAOHelper.GetString(leitor, "cnpj_forn");
                    fornecedor.Telefone = DAOHelper.GetString(leitor, "telefone_forn");
                    fornecedor.Email = DAOHelper.GetString(leitor, "email_forn");
                }

                registro.Fornecedor = fornecedor;
                produto.Fornecedor = fornecedor;

                // Venda
                var venda = new Venda();

                if (!DAOHelper.IsNull(leitor, "id_vend"))
                {
                    venda.Id = leitor.GetInt32("id_vend");

                    if (!DAOHelper.IsNull(leitor, "data_registro_vend"))
                    {
                        venda.DataRegistro = DateOnly.FromDateTime(
                            leitor.GetDateTime("data_registro_vend")
                        );
                    }

                    venda.Descricao = DAOHelper.GetString(leitor, "descricao_vend");
                }

                venda.Cliente = cliente;
                venda.Produto = produto;
                venda.Entregador = entregador;

                registro.Venda = venda;

                lista.Add(registro);
            }

            return lista;
        }
    }
}
