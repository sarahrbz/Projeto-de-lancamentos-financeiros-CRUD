using System.Data;

namespace Projeto_de_lançamentos_financeiros_CRUD
{
    public partial class Form1 : Form
    {
        decimal saldo;
        string tipoSelecionado = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void AtualizarSaldo()
        {
            Banco bd = new Banco(); // conexão com o banco
            string sql = "select * from lancamentos"; //prepara a query SQL para recuperar todos os lançamentos.
            DataTable dt = bd.executarConsulta(sql); //faz a consulta e recebe os dados em uma Tabela

            decimal saldoTotal = 0;

            foreach (DataRow linha in dt.Rows) // percorre cada linha 
            {
                string tipo = linha["tipo"].ToString(); // pega o campo tipo (se é credito ou debito)
                decimal valor = Convert.ToDecimal(linha["valor"]); // converte valor em decimal

                if (tipo == "Crédito")
                    saldoTotal += valor;
                else if (tipo == "Débito")
                    saldoTotal -= valor;
            }

            lblSaldo.Text = "Saldo atual: R$ " + saldoTotal.ToString("N2");
        }


        private void btncredito_Click(object sender, EventArgs e)
        {
            tipoSelecionado = "Crédito"; // tipoSelecionado foi criado para ajudar no 2º botão de filtro :)

            decimal valor;

            if (!decimal.TryParse(txbValor.Text, out valor))
            {
                MessageBox.Show("Digite um valor válido!");
                return;
            }

            string descricao = txbdescricao.Text;
            DateTime data = dtpData.Value;

            Lancamentos lanc = new Lancamentos(); // cria obj. Lançamento
            lanc.valor = valor; // atribui propriedades 
            lanc.descricao = descricao;
            lanc.data_lançamento = data;
            lanc.tipo = tipoSelecionado;
            bool retorno = lanc.salvarLancamento();

            MessageBox.Show("Crédito lançado com sucesso!");

            AtualizarSaldo();

            

            txbValor.Text = (" ");
            txbdescricao.Text = (" ");
            
        }

        private void btndebito_Click(object sender, EventArgs e)
        {
            tipoSelecionado = "Débito";

            
            decimal valor;

            if (!decimal.TryParse(txbValor.Text, out valor))
            {
                MessageBox.Show("Digite um valor válido!");
                return;
            }

            string descricao = txbdescricao.Text;
            DateTime data = dtpData.Value;

            Lancamentos lanc = new Lancamentos();
            lanc.valor = valor;
            lanc.descricao = descricao;
            lanc.data_lançamento = data;
            lanc.tipo = tipoSelecionado;

            bool retorno = lanc.salvarLancamento();

            MessageBox.Show("Débito lançado com sucesso!");

            AtualizarSaldo();

            

            txbValor.Text = (" ");
            txbdescricao.Text = (" ");
            
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
             
            Banco bd = new Banco();
            string sql = "select * from lancamentos";//Busca todos os lançamentos
            DataTable dt = bd.executarConsulta(sql); 

            // Mostra os dados na tabela da tela
            dataGridView1.DataSource = dt;

            AtualizarSaldo();

            

        }

        private void btnFiltro_Click(object sender, EventArgs e)
        {
            Lancamentos lanc = new Lancamentos();
            string filtro = cbFiltro.Text; //pega o filtro selecionado no combo-box

            DataTable resultado = lanc.consultaLancamento(filtro); // retorna lançamentos de acordo com o tipo

            if (resultado != null) // se retornar algo, a consulta continua
            {
                dataGridView1.DataSource = resultado;

                decimal total = 0;

                foreach (DataRow linha in resultado.Rows)
                {
                    decimal valor = Convert.ToDecimal(linha["valor"]);
                    string tipo = linha["tipo"].ToString(); // pega o campo tipo

                    if (filtro == "Crédito" && tipo == "Crédito")
                        total += valor;

                    else if (filtro == "Débito" && tipo == "Débito")
                        total -= valor;   // débitos diminuem o saldo

                    else if (filtro == "Todos")
                    {
                        if (tipo == "Crédito")
                            total += valor;
                        else if (tipo == "Débito")
                            total -= valor;
                    }
                }

                // exibe o total de acordo com o filtro
                if (filtro == "Crédito")
                    lblSaldo.Text = "Total de Créditos: R$ " + total.ToString("N2");

                else if (filtro == "Débito")
                    lblSaldo.Text = "Total de Débitos: R$ " + total.ToString("N2");

                else
                    lblSaldo.Text = "Saldo atual filtrado: R$ " + total.ToString("N2");
            }
        }

        private void btnFiltro2_Click(object sender, EventArgs e)
        {
            // Valida o ID
            if (!int.TryParse(txbID.Text, out int id))
            {
                MessageBox.Show("ID inválido.");
                return;
            }

            Lancamentos lanc = new Lancamentos();

            // Busca o lançamento pelo ID
            DataTable dt = lanc.consultalancamentoporid(id);

            // Se não encontrou nada
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Nenhum lançamento encontrado com esse ID.");
                return;
            }

            // Mostra no grid
            dataGridView1.DataSource = dt;

            // Preenche os campos para edição
            DataRow row = dt.Rows[0];

            txbdescricao.Text = row["descricao"].ToString();
            txbValor.Text = row["valor"].ToString();
            dtpData.Value = Convert.ToDateTime(row["data_lançamento"]);

            string tipo = row["tipo"].ToString();

            if (tipo == "Crédito")
                tipoSelecionado = "Crédito";
            else
                tipoSelecionado = "Débito";
        }


        private void btnAlterar_Click(object sender, EventArgs e)
        {
            //valida o ID
            if (!int.TryParse(txbID.Text, out int id))
            {
                MessageBox.Show("ID inválido!");
                return;
            }

            //valida o valor
            if (!decimal.TryParse(txbValor.Text, out decimal valor))
            {
                MessageBox.Show("Valor inválido!");
                return;
            }

            Lancamentos lanc = new Lancamentos();
            lanc.id = id;
            lanc.valor = valor;
            lanc.descricao = txbdescricao.Text;
            lanc.tipo = tipoSelecionado;  // vem do botão crédito/débito
            lanc.data_lançamento = dtpData.Value;

            bool retorno = lanc.editarLancamento();

            if (retorno)
            {
                MessageBox.Show("Lançamento atualizado com sucesso!");
                AtualizarSaldo();
            }
             
            else
            {
                MessageBox.Show("Erro ao atualizar!");
            }
                
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txbID.Text))
            {
                MessageBox.Show("Informe o ID que deseja excluir!");
                return;
            }

            // Confirmação de exclusão
            if (MessageBox.Show("Deseja realmente excluir este lançamento?",
                                "Confirmar Exclusão",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            // Instancia o objeto e envia o ID
            Lancamentos lanc = new Lancamentos();
            lanc.id = int.Parse(txbID.Text);

            // Executa o método excluir
            bool retorno = lanc.excluirLancamento();

            if (retorno)
            {
                MessageBox.Show("Lançamento excluído com sucesso!");

                // Atualizar grid 
                dataGridView1.DataSource = lanc.consultaLancamento("Todos");

                //atualiza saldo
                AtualizarSaldo();

                // Limpa os campos 
                txbID.Clear();
                txbValor.Clear();
                txbdescricao.Clear();
            }
            else
            {
                MessageBox.Show("Erro ao excluir o lançamento!");
            }
        }
    }
}
