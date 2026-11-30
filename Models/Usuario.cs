namespace Projeto_do_semestre.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Senha { get; set; } = string.Empty;

        public string Cargo { get; set; } = string.Empty;

        public string? CPF { get; set; }

        public bool Ativo { get; set; } = true;

        public DateTime DataCadastro { get; set; }
    }
}
