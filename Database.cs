using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AjudaAI
{
    public class Database
    {
        public int Inserir(PessoaEnt ObjecPessoa)
        {
           using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=AjudaAI;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
                conn.Open();
                SqlCommand comando = new SqlCommand
                {
                    Connection = conn,
                    CommandText = "INSERT INTO Pessoa (Nome, Senha, Email) VALUES (@Nome, @Senha, @Email)"
                };
                comando.Parameters.AddWithValue("@Nome", ObjecPessoa.Nome);
                comando.Parameters.AddWithValue("@Senha", ObjecPessoa.Senha);
                comando.Parameters.AddWithValue("@Email", ObjecPessoa.Email);
                int resultado = comando.ExecuteNonQuery();
                return resultado;
            }
        }
    }
}
