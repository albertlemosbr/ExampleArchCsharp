namespace ExclusiveApi.Domain.Entities.Banners;

public class Banner
{
    public int Id { get; private set; }
    public string? Position { get; private set; }
    public string? MobileUrl { get; private set; }
    public string? DesktopUrl { get; private set; }
    public string? DesktopTargetUrl { get; private set; }
    public string? MobileTargetUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public string? CampaignName { get; private set; }

    private Banner() { } // EF precisa disso

    public Banner(
        string? position,
        string? mobileUrl,
        string? desktopUrl,
        string? desktopTargetUrl,
        string? mobileTargetUrl,
        string? campaignName)
    {
        Position = position;
        MobileUrl = mobileUrl;
        DesktopUrl = desktopUrl;
        DesktopTargetUrl = desktopTargetUrl;
        MobileTargetUrl = mobileTargetUrl;
        CampaignName = campaignName;
        CreatedAt = DateTime.UtcNow;
    }
}