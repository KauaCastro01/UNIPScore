using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UNIPScore.Class;

namespace UNIPScore.Conexao
{
    internal class ConexaoNota : ConexaoDataBase
    {
        public bool CadastrarNota(string nome, string ra, decimal np1, decimal np2, decimal PIM)
        {
            if (VerificarCursoSeExiste(nome))
                return false;

            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "INSERT INTO Nota (RA, NomeCurso, NP1, NP2, PIM) VALUES (@ra,@nome, @np1, @np2, @pim);";
                    command.Parameters.AddWithValue("@ra", ra);
                    command.Parameters.AddWithValue("@nome", nome);
                    command.Parameters.AddWithValue("@np1", np1);
                    command.Parameters.AddWithValue("@np2", np2);
                    command.Parameters.AddWithValue("@pim", PIM);
                    int linhasAfetadas = command.ExecuteNonQuery();
                    if (linhasAfetadas > 0)
                        return true;
                    else
                        return false;
                }
            }
        }

        public bool CadastrarNotaPIM(string ra)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "INSERT INTO NotaPIM (RA, PIM) VALUES (@ra, 0);";
                    command.Parameters.AddWithValue("@ra", ra);
                    int linhasAfetadas = command.ExecuteNonQuery();
                    if (linhasAfetadas > 0)
                        return true;
                    else
                        return false;
                }
            }
        }

        public bool AtualizarNotaPIM(string ra, decimal PIM)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "UPDATE NotaPIM SET PIM = @PIM WHERE RA = @ra;";
                    command.Parameters.AddWithValue("@ra", ra);
                    command.Parameters.AddWithValue("@PIM", PIM);
                    int linhasAfetadas = command.ExecuteNonQuery();
                    if (linhasAfetadas > 0)
                        return true;
                    else
                        return false;
                }
            }
        }

        public decimal RetonarNotaPIM(string ra)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "SELECT * FROM NotaPIM WHERE RA = @ra;";
                    command.Parameters.AddWithValue("@ra", ra);
                    dr = command.ExecuteReader();
                    if (dr.Read())
                        return dr["PIM"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["PIM"]);
                    else
                        return 0;
                }
            }
        }

        public void RetonarTodasAsNotas(DataGridView dgv)
        {
            JsonConfig jsonConfig= new JsonConfig();
            UsuarioLogado user = jsonConfig.Carregar();
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    // Query corrigida
                    command.CommandText = "SELECT * FROM Nota WHERE RA = @ra;";
                    command.Parameters.AddWithValue("@ra", user.RA);

                    DataTable dt = new DataTable();
                    dt.Load(command.ExecuteReader());

                    dgv.DataSource = dt;
                    dgv.AutoResizeColumns();
                }
            }
        }

        public bool AtualizarNota(string nomeCursoAntigo, string nomeCursoNovo, decimal NP1Antigo, decimal NP1Novo, decimal NP2Antigo, decimal NP2Novo, decimal PIM)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "UPDATE Nota SET NomeCurso = @NomeCursoNovo, NP1 = @NP1Novo, NP2 = @NP2Novo, PIM  = @PIM WHERE NomeCurso = @NomeCursoAntigo AND NP1 = @NP1Antigo AND NP2 = @NP2Antigo;";
                    command.Parameters.AddWithValue("@NomeCursoAntigo", nomeCursoAntigo);
                    command.Parameters.AddWithValue("@NomeCursoNovo", nomeCursoNovo);
                    command.Parameters.AddWithValue("@NP1Antigo", NP1Antigo);
                    command.Parameters.AddWithValue("@NP1Novo", NP1Novo);
                    command.Parameters.AddWithValue("@NP2Antigo", NP2Antigo);
                    command.Parameters.AddWithValue("@NP2Novo", NP2Novo);
                    command.Parameters.AddWithValue("@PIM", PIM);
                    int linhasAfetadas = command.ExecuteNonQuery();
                    if (linhasAfetadas > 0)
                        return true;
                    else
                        return false;
                }
            }
        }

        private bool VerificarCursoSeExiste(string curso)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "SELECT * FROM Nota WHERE NomeCurso = @NomeCurso;";
                    command.Parameters.AddWithValue("@NomeCurso", curso);
                    dr = command.ExecuteReader();
                    if (dr.HasRows)
                        return true;
                    else
                        return false;
                }
            }
        }

        public List<MediaAluno> CalcularMedia()
        {
            JsonConfig jsonConfig = new JsonConfig();
            UsuarioLogado user = jsonConfig.Carregar();
            List<MediaAluno> medias = new List<MediaAluno>();

            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM Nota WHERE RA = @ra;";
                    command.Parameters.AddWithValue("@ra", user.RA);
                    dr = command.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            string nomeCurso = dr["NomeCurso"].ToString();
                            decimal np1 = dr["NP1"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["NP1"]);
                            decimal np2 = dr["NP2"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["NP2"]);
                            decimal PIM = dr["PIM"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["PIM"]);
                            decimal media = ((np1 * 4) + (np2 * 4) + (PIM * 2)) / 10;
                            MediaAluno mediaAluno = new MediaAluno
                            {
                                NomeCurso = nomeCurso,
                                Media = Math.Round(media, 2),
                                Situacao = SituacaoNota(media)
                            };
                            medias.Add(mediaAluno);
                        }
                    }
                    return medias;
                    
                }
            }
        }

        public void PopularDgvStatus(DataGridView dgv)
        {
            dgv.DataSource = null;
            dgv.DataSource = CalcularMedia();
            dgv.AutoResizeColumns();
        }

        public void PopularDgvNotaNecessaria(DataGridView dgv)
        {
            dgv.DataSource = null;
            dgv.DataSource = CalcularMediaNecessearia();
            dgv.AutoResizeColumns();
        }

        private string SituacaoNota(decimal media)
        {
            if (media >= 7)
                return "Aprovado";
            else if (media >= 5)
                return "Recuperação";
            else
                return "Reprovado";
        }

        public void ExcluirNota(string curso, decimal NP1, decimal NP2)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.Parameters.Clear();
                    command.CommandText = "DELETE FROM Nota WHERE NomeCurso = @NomeCurso AND NP1 = @NP1 AND NP2 = @NP2;";
                    command.Parameters.AddWithValue("@NomeCurso", curso);
                    command.Parameters.AddWithValue("@NP1", NP1);
                    command.Parameters.AddWithValue("@NP2", NP2);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<NotaNecessaria> CalcularMediaNecessearia()
        {
            JsonConfig jsonConfig = new JsonConfig();
            UsuarioLogado user = jsonConfig.Carregar();
            List<NotaNecessaria> notaNecessaria = new List<NotaNecessaria>();

            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM Nota WHERE RA = @ra;";
                    command.Parameters.AddWithValue("@ra", user.RA);
                    dr = command.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            string nomeCurso = dr["NomeCurso"].ToString();
                            decimal np1 = dr["NP1"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["NP1"]);
                            decimal np2 = dr["NP2"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["NP2"]);
                            decimal PIM = dr["PIM"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["PIM"]);
                            decimal media = ((np1 * 4) + (np2 * 4) + (PIM * 2)) / 10;
                            NotaNecessaria mediasNecessaria = new NotaNecessaria
                            {
                                NomeCurso = nomeCurso,
                                Media = Math.Round(media, 2),
                                Situacao = SituacaoNota(media),
                                MediaNecessaria = Math.Round(NotaNecessariaParaSerAprovado(media), 2),

                            };
                            notaNecessaria.Add(mediasNecessaria);
                        }
                    }
                    return notaNecessaria;

                }
            }
        }

        private decimal NotaNecessariaParaSerAprovado(decimal media)
        {
            if (media >= 7)
                return 0;
            else
                return 7 - media;
        }

    }
}
