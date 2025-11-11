using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNIPScore.Conexao
{
    internal class ConexaoUsuario : ConexaoDataBase
    {
        ConexaoNota conexaoNota = new ConexaoNota();

        public bool Login(string ra, string senha)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "SELECT * FROM Usuario WHERE RA = @ra AND Senha = @senha;";
                    command.Parameters.AddWithValue("@ra", ra);
                    command.Parameters.AddWithValue("@senha", senha);
                    dr = command.ExecuteReader();
                    if (dr.HasRows)
                        return true;
                    else
                        return false;
                }
            }
        }

        public bool Cadastro(string nome, string ra, string senha)
        {
            if (VerificarRA(ra))
                return false;

            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "INSERT INTO Usuario (Nome, RA, Senha, Nota) VALUES (@nome, @ra, @senha, 0);";
                    command.Parameters.AddWithValue("@nome", nome);
                    command.Parameters.AddWithValue("@ra", ra);
                    command.Parameters.AddWithValue("@senha", senha);
                    int linhasAfetadas = command.ExecuteNonQuery();
                    if (linhasAfetadas > 0)
                    {
                        conexaoNota.CadastrarNotaPIM(ra);
                        return true;
                    }
                        
                    else
                        return false;
                }
            }
        }

        public bool  VerificarRA(string ra)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "SELECT * FROM Usuario WHERE RA = @ra;";
                    command.Parameters.AddWithValue("@ra", ra);
                    dr = command.ExecuteReader();
                    if (dr.HasRows)
                        return true;
                    else
                        return false;
                }
            }
        }

        public bool AlterarSenha(string ra, string senhaNova)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "UPDATE Usuario SET Senha = @senhaNova WHERE RA = @ra;";
                    command.Parameters.AddWithValue("@ra", ra);
                    command.Parameters.AddWithValue("@senhaNova", senhaNova);
                    int linhasAfetadas = command.ExecuteNonQuery();
                    if (linhasAfetadas > 0)
                        return true;
                    else
                        return false;
                }
            }
        }

    }
}
