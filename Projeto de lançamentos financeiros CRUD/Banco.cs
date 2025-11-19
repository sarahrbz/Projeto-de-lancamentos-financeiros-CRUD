using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Projeto_de_lançamentos_financeiros_CRUD
{
    internal class Banco
    {
        private string stringConexao = "Data Source=localhost; Initial Catalog=bancoprojeto; User ID=usuarionovo; Password=senha; TrustServerCertificate=True; Encrypt=True; Language=Portuguese";

        private SqlConnection cn;
        private void conexao()
        {
            cn = new SqlConnection(stringConexao);
        }

        public SqlConnection abrirConexao()
        {
            try
            {
                conexao();
                cn.Open();

                return cn;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void fecharConexao()
        {
            try
            {
                cn.Close();
            }
            catch (Exception ex)
            {
            }
        }
        public DataTable executarConsulta(string sql)
        {
            try
            {
                abrirConexao();

                SqlCommand cmd = new SqlCommand(sql, cn);


                SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao consultar: " + ex.Message);
                return null;
            }
            finally
            {
                fecharConexao();
            }
        }
    }
}
