using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace EnvioNotasOutlook
{
    public partial class MainForm2 : Form
    {
        private List<NotaFiscalEnvio> notas = new List<NotaFiscalEnvio>();

        public MainForm2()
        {
            InitializeComponent();

            // Drag & Drop no grid
            dgvNotas.AllowDrop = true;
            dgvNotas.DragEnter += dgvNotas_DragEnter;
            dgvNotas.DragDrop += dgvNotas_DragDrop;
        }

        private void btnSelecionarPasta_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                string pasta = dlg.SelectedPath;
                var arquivos = Directory.GetFiles(pasta, "*.pdf");

                notas.Clear();

                var grupos = arquivos
                    .GroupBy(a => Path.GetFileName(a).Split('_')[0]);

                foreach (var grupo in grupos)
                {
                    var nota = new NotaFiscalEnvio
                    {
                        NumeroNota = grupo.Key
                    };

                    foreach (var arquivo in grupo)
                    {
                        var nome = Path.GetFileName(arquivo);

                        if (nome.Contains("_NotaFiscal"))
                            nota.NotaFiscal = arquivo;
                        else if (nome.Contains("_RPS"))
                            nota.RPS = arquivo;
                        else if (nome.Contains("_Demonstrativo_Amostras"))
                            nota.DemonstrativoAmostras = arquivo;
                        else if (nome.Contains("_Demonstrativo"))
                            nota.Demonstrativo = arquivo;
                        else if (nome.Contains("_Boleto"))
                            nota.Boleto = arquivo;
                    }

                    nota.Status =
                        (!string.IsNullOrEmpty(nota.NotaFiscal) &&
                         !string.IsNullOrEmpty(nota.RPS) &&
                         !string.IsNullOrEmpty(nota.Demonstrativo) &&
                         !string.IsNullOrEmpty(nota.DemonstrativoAmostras))
                        ? "OK"
                        : "Arquivos obrigatórios faltando";

                    nota.Emails = EmailExtractorService.ExtrairEmails(nota.RPS);

                    notas.Add(nota);
                }

                dgvNotas.DataSource = null;
                dgvNotas.DataSource = notas;

                GarantirColunaHistorico();
            }
        }

        // 🔹 Cria a coluna de histórico no grid
        private void GarantirColunaHistorico()
        {
            if (!dgvNotas.Columns.Contains("HistoricoEmail"))
            {
                dgvNotas.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "HistoricoEmail",
                    HeaderText = "Histórico de Email",
                    ReadOnly = true
                });
            }
        }

        // 🔹 Drag Enter
        private void dgvNotas_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        // 🔹 Drag Drop por linha
        private void dgvNotas_DragDrop(object sender, DragEventArgs e)
        {
            var arquivos = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (arquivos == null || arquivos.Length == 0)
                return;

            var arquivoHistorico = arquivos[0];

            var ext = Path.GetExtension(arquivoHistorico).ToLower();
            if (!new[] { ".pdf", ".msg", ".eml" }.Contains(ext))
            {
                MessageBox.Show("Formato de histórico não permitido.");
                return;
            }

            var ponto = dgvNotas.PointToClient(new Point(e.X, e.Y));
            var hit = dgvNotas.HitTest(ponto.X, ponto.Y);

            if (hit.RowIndex < 0)
                return;

            dgvNotas.Rows[hit.RowIndex]
                .Cells["HistoricoEmail"].Value = arquivoHistorico;
        }

        private void btnGerarEmails_Click(object sender, EventArgs e)
        {
            var notasOk = notas
                .Where(n => !string.IsNullOrWhiteSpace(n.Emails))
                .ToList();

            if (!notasOk.Any())
            {
                MessageBox.Show(
                    "Nenhuma nota válida para envio.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            foreach (var nota in notasOk)
            {
                // Recupera histórico do grid
                var linha = dgvNotas.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(r => r.DataBoundItem == nota);

                if (linha != null)
                {
                    nota.HistoricoEmail =
                        linha.Cells["HistoricoEmail"].Value?.ToString();
                }

                OutlookEmailService.CriarEmail(nota);
            }

            MessageBox.Show(
                $"{notasOk.Count} emails foram gerados no Outlook.",
                "Concluído",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
