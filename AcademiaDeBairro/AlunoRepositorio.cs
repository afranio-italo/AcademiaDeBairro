using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace AcademiaDeBairro
{
    // Responsável por gravar e ler a lista de alunos em JSON (alunos.json)
    public static class AlunoRepositorio
    {
        private static readonly string Arquivo =
            Path.Combine(Application.StartupPath, "alunos.json");

        private static readonly JsonSerializerOptions Opcoes =
            new JsonSerializerOptions { WriteIndented = true };

        public static List<Aluno> Carregar()
        {
            if (!File.Exists(Arquivo))
                return new List<Aluno>();

            string json = File.ReadAllText(Arquivo);
            if (string.IsNullOrWhiteSpace(json))
                return new List<Aluno>();

            List<Aluno> lista = JsonSerializer.Deserialize<List<Aluno>>(json);
            return lista ?? new List<Aluno>();
        }

        public static void Salvar(List<Aluno> alunos)
        {
            string json = JsonSerializer.Serialize(alunos, Opcoes);
            File.WriteAllText(Arquivo, json);
        }
    }
}
