using Microsoft.Data.Sqlite;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNIPScore.Conexao
{
    public class ConexaoDataBase
    {
        public SqliteDataReader dr;

        public string GetDatabasePath()
        {
#if DEBUG
            string dbPath = Path.Combine("C:\\Projetos\\UNIPScore\\UNIPScore\\Data\\", "UNIPSCORE.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath));
#else
    string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    string appFolder = Path.Combine(folder, "UNIPScore", "Data");
    Directory.CreateDirectory(appFolder);

    string dbPath = Path.Combine(appFolder, "UNIPSCORE.db");

    if (!File.Exists(dbPath))
    {
        string origem = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "UNIPSCORE.db");
        if (File.Exists(origem))
            File.Copy(origem, dbPath);
    }
#endif

            return dbPath;
        }

        public SqliteConnection GetConnection()
        {
            Batteries.Init();
            string con = $"Data Source={GetDatabasePath()};";
            return new SqliteConnection(con);
        }
    }
}
