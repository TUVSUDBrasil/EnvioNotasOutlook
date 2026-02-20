using System.Collections.Generic;
using System.Linq;

namespace EnvioNotasOutlook.Models
{
    public class NotaFiscalEnvio
    {
        // Identificação da nota
        public string NumeroNota { get; set; }

        // Caminhos dos arquivos PDF
        public string CaminhoBoleto { get; set; }
        public string CaminhoNotaFiscal { get; set; }
        public string CaminhoRps { get; set; }
        public string CaminhoDemonstrativo { get; set; }

        // Lista de emails encontrados no RPS
        public List<string> EmailsEncontrados { get; set; } = new List<string>();

        // Controle de validação
        public bool ArquivosCompletos { get; set; }

        // Mensagens de erro / observação
        public string Observacao { get; set; }

        /// <summary>
        /// Indica se a nota está apta para criação do email no Outlook
        /// </summary>
        public bool PodeCriarEmail =>
            ArquivosCompletos &&
            EmailsEncontrados.Any();
    }
}
