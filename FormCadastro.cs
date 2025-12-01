using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Ajuda.AI
{
    public partial class FormCadastro : Form
    {
        private string ConnectionString = @"Data Source=DESKTOP-LUIZGAB\SQLEXPRESS02;Initial Catalog=AjudaAIDb;Integrated Security=True"; 

        public FormCadastro()
        {
            InitializeComponent();
        }

        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("E-mail inválido!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();

                    // Verifica se email já existe
                    string checkQuery = "SELECT COUNT(*) FROM Pessoa WHERE Email = @Email";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 100).Value = email;
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("E-mail já cadastrado!");
                            return;
                        }
                    }

                    // Insere usuário
                    string insertQuery = "INSERT INTO Pessoa (Nome, Email, Senha) VALUES (@Nome, @Email, @Senha)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.Add("@Nome", System.Data.SqlDbType.NVarChar, 100).Value = nome;
                        cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 100).Value = email;
                        cmd.Parameters.Add("@Senha", System.Data.SqlDbType.NVarChar, 50).Value = senha;

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cadastro realizado com sucesso!");
                        LimparCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            Close();
        }

        private void LimparCampos()
        {
            txtNome.Text = "";
            txtEmail.Text = "";
            txtSenha.Text = "";
            txtNome.Focus();
        }
    }
}
