using System.ComponentModel.DataAnnotations;

namespace PromptAPI.DTOs
{
    public class PromptCreateDTO
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
        public string Titulo { get; set; }
        
        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
        public string Descricao { get; set; }
        
        [Required(ErrorMessage = "O conteúdo é obrigatório")]
        public string Conteudo { get; set; }
        
        [Required(ErrorMessage = "A categoria é obrigatória")]
        [StringLength(100, ErrorMessage = "A categoria deve ter no máximo 100 caracteres")]
        public string Categoria { get; set; }
    }

    public class PromptUpdateDTO
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
        public string Titulo { get; set; }
        
        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
        public string Descricao { get; set; }
        
        [Required(ErrorMessage = "O conteúdo é obrigatório")]
        public string Conteudo { get; set; }
        
        [Required(ErrorMessage = "A categoria é obrigatória")]
        [StringLength(100, ErrorMessage = "A categoria deve ter no máximo 100 caracteres")]
        public string Categoria { get; set; }
        
        public bool Ativo { get; set; }
    }

    public class PromptResponseDTO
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
