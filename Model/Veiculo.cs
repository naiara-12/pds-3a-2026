using System.ComponentModel.DataAnnotations;

namespace AppWebExemplo.Model
{
    public class Veiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A placa é obrigatória.")]
        [StringLength(8, ErrorMessage = "A placa deve ter no máximo 8 caracteres.")]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "A marca é obrigatória.")]
        [StringLength(100, ErrorMessage = "A marca deve ter no máximo 100 caracteres.")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "O modelo é obrigatório.")]
        [StringLength(100, ErrorMessage = "O modelo deve ter no máximo 100 caracteres.")]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O ano é obrigatório.")]
        [Range(1900, 2100, ErrorMessage = "Informe um ano entre 1900 e 2100.")]
        public int? Ano { get; set; }

        [Required(ErrorMessage = "A cor é obrigatória.")]
        [StringLength(50, ErrorMessage = "A cor deve ter no máximo 50 caracteres.")]
        public string Cor { get; set; } = string.Empty;

        [Required(ErrorMessage = "O combustível é obrigatório.")]
        [StringLength(30, ErrorMessage = "O combustível deve ter no máximo 30 caracteres.")]
        public string Combustivel { get; set; } = "Flex";

        [Required(ErrorMessage = "A quilometragem é obrigatória.")]
        [Range(0, 9999999, ErrorMessage = "A quilometragem deve estar entre 0 e 9.999.999.")]
        public int? Quilometragem { get; set; }

        [Required(ErrorMessage = "O valor é obrigatório.")]
        [Range(0.01, 99999999.99, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal? Valor { get; set; }
    }
}