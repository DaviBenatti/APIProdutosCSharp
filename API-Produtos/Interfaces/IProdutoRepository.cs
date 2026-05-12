using API_Produtos.Domains;
using Microsoft.OpenApi.Models;

namespace API_Produtos.Interfaces
{
    public interface IProdutoRepository
    {
        List<Produto> Listar();

        Produto BuscarPorId(int id);

        void Cadastrar(Produto produto);

        void Atualizar(int id, Produto produto);

        void Deletar(int id);
    }
}
