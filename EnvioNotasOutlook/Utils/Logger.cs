using System;
using System.IO;
using System.Text;

namespace EnvioNotasOutlook
{
    public static class Logger
    {
        private static readonly object _lock = new object();

        private static string PastaLogs =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        private static string ArquivoLog =>
            Path.Combine(PastaLogs, $"log_{DateTime.Now:yyyyMMdd}.txt");

        public static void Log(string mensagem)
        {
            Escrever("INFO", mensagem);
        }

        public static void LogErro(string mensagem)
        {
            Escrever("ERRO", mensagem);
        }

        public static void LogExcecao(Exception ex)
        {
            Escrever("EXCEPTION", ex.ToString());
        }

        private static void Escrever(string tipo, string mensagem)
        {
            try
            {
                lock (_lock)
                {
                    if (!Directory.Exists(PastaLogs))
                        Directory.CreateDirectory(PastaLogs);

                    using (var writer = new StreamWriter(ArquivoLog, true, Encoding.UTF8))
                    {
                        writer.WriteLine($"{DateTime.Now:dd/MM/yyyy HH:mm:ss} [{tipo}] {mensagem}");
                    }
                }
            }
            catch
            {
                // Nunca deixar o log quebrar a aplicação
            }
        }
    }
}
