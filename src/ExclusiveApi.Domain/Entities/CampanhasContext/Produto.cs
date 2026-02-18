using ExclusiveApi.Domain.Base;

namespace ExclusiveApi.Domain.Entities.CampanhasContext;

public class Produto : Auditable, IEntity
{
    public int Id { get; set; }
    public string? Sku { get; set; }
    public string? Name { get; set; }
    public string? NomeProdutoComCodigo { get; set; }
    public double PesoBruto { get; set; }
    public string? ImagemUrl { get; set; }

    public ICollection<ProdutosCampanhas>? ProdutosCampanhas { get; set; } = new List<ProdutosCampanhas>();
    public string? Sabor { get; set; }
    public string? Indicacao { get; set; }
    public string? Marca { get; set; }
    public string? PesoLiquido { get; set; }
    public string? Especie { get; set; }
    public string? LinhaProduto { get; set; }
    public string? TipoProduto { get; set; }
    public string? CondicaoClinica { get; set; }
    public string? Raca { get; set; }
}