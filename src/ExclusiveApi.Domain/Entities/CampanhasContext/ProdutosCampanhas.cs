using ExclusiveApi.Domain.Base;

namespace ExclusiveApi.Domain.Entities.CampanhasContext;

public class ProdutosCampanhas : Auditable, IEntity
{
    public int Id { get; set; }
    public Produto Produto { get; set; } = null!;
    public Campanhas Campanha { get; set; } = null!;

    public int ProdutoId { get; set; }
    public int CampanhaId { get; set; }
}