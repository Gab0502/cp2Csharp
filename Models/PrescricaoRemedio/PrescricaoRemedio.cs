namespace PrescricaoRemedioModel { 
public class PrescricaoItem
{
    public string Id { get; set; }
    public string PrescricaoId { get; set; }
    public string RemedioId { get; set; }
    public int Qtd { get; set; }
}
}