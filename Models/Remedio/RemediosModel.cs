namespace RemediosModel
{
    public class Remedio
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public int Qnt { get; set; }
        public string Lote { get; set; }
        public DateTime Validade { get; set; }
        public decimal PrecoUnidade { get; set; }
    }
}