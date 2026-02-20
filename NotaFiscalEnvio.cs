public class NotaFiscalEnvio
{
    public string NumeroNota { get; set; }
    public string NotaFiscal { get; set; }
    public string RPS { get; set; }
    public string Demonstrativo { get; set; }
    public string DemonstrativoAmostras { get; set; }
    public string Boleto { get; set; }
    public string Emails { get; set; }
    public string Status { get; set; }
    public string HistoricoEmail { get; set; } // Added property to fix CS1061
}