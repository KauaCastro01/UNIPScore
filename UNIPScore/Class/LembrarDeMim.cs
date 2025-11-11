using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNIPScore.Class
{
    internal class LembrarDeMim
    {
        public void Salvar(string ra, string senha, bool lembrarDeMim)
        {
            Properties.Settings.Default.RA = ra;
            Properties.Settings.Default.Senha = senha;
            Properties.Settings.Default.LembrarDeMim = lembrarDeMim;
            Properties.Settings.Default.Save();
        }

        public void Excluir()
        {
            Properties.Settings.Default.RA = "";
            Properties.Settings.Default.Senha = "";
            Properties.Settings.Default.LembrarDeMim = false;
            Properties.Settings.Default.Save();
        }

        public (string, string, bool) Carregar()
        {
            string ra = Properties.Settings.Default.RA;
            string senha = Properties.Settings.Default.Senha;
            bool lembrarDeMim = Properties.Settings.Default.LembrarDeMim;
            return (ra, senha, lembrarDeMim);
        }

        public void AtualizarSenha(string novaSenha)
        {
            Properties.Settings.Default.Senha = novaSenha;
            Properties.Settings.Default.Save();
        }
    }

    internal class JsonConfig
    {
        public string caminho = @"usuarioLogado.json";
        public void Salvar(string ra, string senha)
        {
            UsuarioLogado usuarioLogado = new UsuarioLogado
            {
                RA = ra,
                Senha = senha
            };

            string json = System.Text.Json.JsonSerializer.Serialize(usuarioLogado);
            System.IO.File.WriteAllText(caminho, json);
        }
        public UsuarioLogado Carregar()
        {
            string json = System.IO.File.ReadAllText(caminho);
            var usuarioLogado = System.Text.Json.JsonSerializer.Deserialize<UsuarioLogado>(json);
            return usuarioLogado;
        }
    }


}
