using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Projeto_de_lançamentos_financeiros_CRUD
{
    internal class Lancamentos
    {
        public int id { get; set; }
        public decimal valor;
        public string descricao;
        public DateTime data_lançamento;
        public string tipo;



        public bool salvarLancamento()
        {
            Banco bd = new Banco();
            SqlConnection cn = bd.abrirConexao();
            SqlTransaction tran = cn.BeginTransaction();
            SqlCommand cmd = new SqlCommand();

            cmd.Connection = cn;
            cmd.Transaction = tran;
            cmd.CommandType = CommandType.Text;

            cmd.CommandText = "insert into lancamentos " + "values (@valor, @descricao, @data_lancamento, @tipo)";
            cmd.Parameters.AddWithValue("@valor", valor);
            cmd.Parameters.AddWithValue("@descricao", descricao);
            cmd.Parameters.AddWithValue("@data_lancamento", data_lançamento);
            cmd.Parameters.AddWithValue("@tipo", tipo);


            try
            {
                cmd.ExecuteNonQuery();
                tran.Commit();
                return true;
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return false;
            }
            finally
            {
                bd.fecharConexao();
            }
        }

        public bool excluirLancamento()
        {
            Banco bd = new Banco();
            SqlConnection cn = bd.abrirConexao();
            SqlTransaction tran = cn.BeginTransaction();
            SqlCommand cmd = new SqlCommand();

            cmd.Connection = cn;
            cmd.Transaction = tran;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from lancamentos where id = @id";

            cmd.Parameters.Add("@id", SqlDbType.Int);
            cmd.Parameters[0].Value = id;

            try
            {
                cmd.ExecuteNonQuery();
                tran.Commit();
                return true;
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return false;
            }
            finally
            {
                bd.fecharConexao();
            }
        }

        public bool editarLancamento()
        {
            Banco bd = new Banco();

            try
            {
                SqlConnection cn = bd.abrirConexao();

                SqlCommand cmd = new SqlCommand("UPDATE lancamentos SET valor = @valor, descricao = @descricao, tipo = @tipo, data_lançamento = @data WHERE id = @id", cn);

                cmd.Parameters.AddWithValue("@valor", valor);
                cmd.Parameters.AddWithValue("@descricao", descricao);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@data", data_lançamento);
                cmd.Parameters.AddWithValue("@id", id);

                int linhasAfetadas = cmd.ExecuteNonQuery();

                return linhasAfetadas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
                return false;
            }


        }

        public DataTable consultaLancamento(string filtro)
        {
            Banco bd = new Banco();
            DataTable tabela = new DataTable();

            try
            {
                SqlConnection cn = bd.abrirConexao();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;

                // Monta o SQL dependendo do filtro
                if (filtro == "Todos")
                {
                    cmd.CommandText = "SELECT * FROM lancamentos";
                }
                else
                {
                    cmd.CommandText = "SELECT * FROM lancamentos WHERE tipo = @filtro";
                    cmd.Parameters.AddWithValue("@filtro", filtro);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabela);

                return tabela;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao consultar: " + ex.Message);
                return null;
            }
            finally
            {
                bd.fecharConexao();
            }
        }

        public DataTable consultalancamentoporid(int id)
        {
            Banco bd = new Banco();
            DataTable tabela = new DataTable();

            try
            {
                SqlConnection cn = bd.abrirConexao();
                SqlCommand cmd = new SqlCommand();

                cmd.Connection = cn;
                cmd.CommandText = "SELECT * FROM lancamentos WHERE id = @id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabela);

                return tabela;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao consultar: " + ex.Message);
                return null;
            }
            finally
            {
                bd.fecharConexao();
            }
        }
    }
}
