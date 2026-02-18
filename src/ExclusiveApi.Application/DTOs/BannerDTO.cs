namespace ExclusiveApi.Application.DTOs;

public class BannerDTO
{
	public int Id { get; set; }
	public string? Position { get; set; }
	public string? MobileURL { get; set; }
	public string? DesktopURL { get; set; }
	public string? DesktopTargetURL { get; set; }
	public string? MobileTargetURL { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? UpdatedAt { get; set; }
	public string? CampaignName { get; set; }
}
