namespace Projeto_do_semestre.Models
{
    public class Insumo
    {
        public int IdInsumo { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string UnidadeMedida { get; set; } = string.Empty;

        public decimal QuantidadeEstoque { get; set; }

        public decimal EstoqueMinimo { get; set; }

        public decimal CustoUnitario { get; set; }

        public string Status
        {
            get
            {
                if (QuantidadeEstoque < EstoqueMinimo)
                    return "Em Falta";

                if (QuantidadeEstoque == EstoqueMinimo)
                    return "Normalizado";

                return "Em Excesso";
            }
        }
    }
}
