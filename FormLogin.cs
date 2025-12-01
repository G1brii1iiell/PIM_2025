using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Ajuda.AI
{
    public partial class Formlogin : Form
    {
        private const string con = @"Data Source=DESKTOP-LUIZGAB\SQLEXPRESS02;Initial Catalog=AjudaAIDb;Integrated Security=True";
        private string ConnectionString = con;

        public Formlogin()
        {
            InitializeComponent();
        }

        private void BtnEntrer_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();

                    string query = @"
                        SELECT u.Id, p.Nome
                        FROM UsuarioLogin u
                        INNER JOIN Pessoa p ON u.UsuarioId = p.Id
                        WHERE p.Email = @Email AND u.Senha = @Senha";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Senha", senha);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string nome = reader.GetString(1);
                                MessageBox.Show($"Bem-vindo, {nome}");
                                LimparCampos();

                                reader.Close();


                                // Aqui você pode abrir a tela principal do sistema
                                // var mainForm = new FormPrincipal();
                                // mainForm.Show();
                                // this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("E-mail ou senha incorretos!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            txtEmail.Text = "";
            txtSenha.Text = "";
            txtEmail.Focus();
        }
    }
}
