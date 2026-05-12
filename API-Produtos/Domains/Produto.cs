using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_Produtos.Domains
{
    public class Produto
    {
        // Anotação -> Key
        // Serve para dizer que esse atributo é uma chave primária no banco de dados
        [Key]
        public int Id { get; set; }
        // Anotação -> Required
        // Todos os campos precisam ser obrigatórios
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string Marca { get; set; } = string.Empty;

        // decimal(10,2) -> Podemos ter até 10 números armazenados, sendo eles 2 números depois da vírgula
        [Column(TypeName = "decimal(10,2)")]
        public decimal Preco { get; set; }

        public int quantidadeEstoque { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
