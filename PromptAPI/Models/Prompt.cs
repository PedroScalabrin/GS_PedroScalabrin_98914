namespace PromptAPI.Models
{
    public class Prompt
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Conteudo { get; set; }
        public DateTime DataCriacao { get; set; }
        public string Categoria { get; set; }
        public bool Ativo { get; set; }
    }
}
