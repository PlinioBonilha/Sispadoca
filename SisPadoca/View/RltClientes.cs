using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SisPadoca.Controller;
using SisPadoca.Model;

namespace SisPadoca.View
{
    public partial class RltClientes : Form
    {
        private readonly ClienteController _controller = new ClienteController();
        public RltClientes()
        {
            InitializeComponent();
        }

        private void RltClientes_Load(object sender, EventArgs e)
        {
            string erro;
            if (!new Conexao().Testar(out erro))
            {
                MessageBox.Show("Falha na conexão:\n" + erro, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            CarregarGrid();
        }
        private void CarregarGrid()
        {
            dgvClientes.DataSource = _controller.Listar();
        }

        private void BtnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um cliente para editar.");
                return;
            }

            string cpf = dgvClientes.SelectedRows[0]
                .Cells["CPF"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(cpf))
            {
                MessageBox.Show("Não foi possível obter o CPF.");
                return;
            }

            FrmEditarClientes frm = new FrmEditarClientes(cpf);
            frm.ShowDialog();

            dgvClientes.DataSource = _controller.Listar();
        }

        private void LimparCampos(Control container)
        {
            foreach (Control c in container.Controls)
            {
                switch (c)
                {
                    case TextBox txt:
                        txt.Clear();
                        break;
                    case MaskedTextBox msk:
                        msk.Clear();
                        break;
                    case ComboBox cmb:
                        cmb.SelectedIndex = -1;
                        break;
                    case CheckBox chk:
                        chk.Checked = false;
                        break;
                    case DateTimePicker dtp:
                        dtp.Value = DateTime.Today;
                        break;
                }
                // Percorre controles dentro de Panel, GroupBox, TabPage etc.
                if (c.HasChildren)
                    LimparCampos(c);
            }

            /*private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                var cliente = new Cliente();

                if (e.RowIndex < 0) return;
                var linha = dgvClientes.Rows[e.RowIndex];

                if (linha != null)
                {
                    MtbCPF.Text = linha.Cells["cpf"].Value?.ToString() ?? "";
                    TxbNome.Text = linha.Cells["nome"].Value?.ToString() ?? "";
                    CmbSexo.SelectedItem = linha.Cells["sexo"].Value?.ToString();

                    if (linha.Cells["data_nasc"].Value != null && linha.Cells["data_nasc"].Value != DBNull.Value)
                        DtpDataNasc.Value = Convert.ToDateTime(linha.Cells["data_nasc"].Value);

                    MtbCelular.Text = linha.Cells["celular"].Value?.ToString() ?? "";
                    TxbEmail.Text = linha.Cells["email"].Value?.ToString() ?? "";
                    MtbCEP.Text = linha.Cells["cep"].Value?.ToString() ?? "";
                    CmbCidades.Text = linha.Cells["cidade"].Value?.ToString() ?? "";
                    CmbEstado.Text = linha.Cells["estado"].Value?.ToString() ?? "";
                }
            } */
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um cliente para excluir!",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Excluir este cliente?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string cpf = dgvClientes.SelectedRows[0].Cells["CPF"].Value?.ToString();

            if (string.IsNullOrEmpty(cpf))
            {
                MessageBox.Show("Não foi possível obter o CPF do cliente.");
                return;
            }

            string erro = _controller.Excluir(cpf);

            if (erro != null)
            {
                MessageBox.Show(erro);
                return;
            }

            CarregarGrid();

            MessageBox.Show("Cliente excluído com sucesso!");
        }
    }
}
