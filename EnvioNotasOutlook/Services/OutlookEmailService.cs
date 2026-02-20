using Microsoft.Office.Interop.Outlook;
using System;
using System.IO;
using System.Windows.Forms;

namespace EnvioNotasOutlook
{

    public static class OutlookEmailService
    {
        public static void CriarEmail(NotaFiscalEnvio nota)
        {
            try
            {
                // 🔒 Validação defensiva
                if (nota == null)
                    throw new System.Exception("Nota é nula");

                if (string.IsNullOrEmpty(nota.NotaFiscal) || !File.Exists(nota.NotaFiscal))
                    throw new System.Exception("Nota Fiscal inválida");

                if (string.IsNullOrEmpty(nota.RPS) || !File.Exists(nota.RPS))
                    throw new System.Exception("RPS inválido");

                if (string.IsNullOrEmpty(nota.Demonstrativo) || !File.Exists(nota.Demonstrativo))
                    throw new System.Exception("Demonstrativo inválido");

                if (string.IsNullOrEmpty(nota.DemonstrativoAmostras) || !File.Exists(nota.DemonstrativoAmostras))
                    throw new System.Exception("Demonstrativo de Amostras inválido");

                // 📨 Inicializa Outlook
                var outlook = new Microsoft.Office.Interop.Outlook.Application();
                var mail = (MailItem)outlook.CreateItem(OlItemType.olMailItem);

                if (mail == null)
                    throw new System.Exception("Falha ao criar MailItem");

                // 📧 Destinatários
                mail.To = nota.Emails;
                mail.CC = string.Join(";", new[]
                {
                    "brunosilva.santos@tuvsud.com",
                    "monique.gentil@tuvsud.com",
                    "murilo.arruda@tuvsud.com",
                    "claudio.sousa@tuvsud.com",
                    "sfdkcliente@tuvsud.com"
                });

                mail.Subject = $"Nota Fiscal {nota.NumeroNota}";

                mail.Body = "";

                // 📎 Anexos obrigatórios (PDFs)
                mail.Attachments.Add(nota.NotaFiscal);
                mail.Attachments.Add(nota.RPS);
                mail.Attachments.Add(nota.Demonstrativo);
                mail.Attachments.Add(nota.DemonstrativoAmostras);

                // 📎 Opcional: Boleto
                if (!string.IsNullOrEmpty(nota.Boleto) && File.Exists(nota.Boleto))
                {
                    mail.Attachments.Add(nota.Boleto);
                }

                // 📎 Histórico de email (.msg / .eml / .pdf)
                if (!string.IsNullOrWhiteSpace(nota.HistoricoEmail) &&
                    File.Exists(nota.HistoricoEmail))
                {
                    var ext = Path.GetExtension(nota.HistoricoEmail).ToLowerInvariant();

                    if (ext == ".msg")
                    {
                        // ⭐ ESSENCIAL PARA .MSG
                        mail.Attachments.Add(
                            nota.HistoricoEmail,
                            OlAttachmentType.olEmbeddeditem,
                            Type.Missing,
                            Type.Missing
                        );
                    }
                    else
                    {
                        mail.Attachments.Add(
                            nota.HistoricoEmail,
                            OlAttachmentType.olByValue,
                            Type.Missing,
                            Type.Missing
                        );
                    }
                }

                // 🟢 Exibe (não envia)
                mail.Display();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao criar email da nota {nota?.NumeroNota}\n\n{ex.Message}",
                    "Erro Outlook",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
