namespace SoundWave.WebUI.Models;

public class PagerViewModel
{
    public int Page { get; set; }
    public int TotalPages { get; set; }

    // Gösterilecek sayfa numaraları; null = "…" boşluğu
    public List<int?> Items { get; set; } = [];

    // Her linke eklenecek query değerleri (search, level)
    public Dictionary<string, string> RouteValues { get; set; } = [];

    public Dictionary<string, string> RouteFor(int page) =>
        new(RouteValues) { ["page"] = page.ToString() };
}
