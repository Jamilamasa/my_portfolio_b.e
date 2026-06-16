namespace MyPortfolio.Backend.Portfolio;

public static class PortfolioSection
{
    public static readonly IReadOnlyDictionary<string, string> Paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["nav"] = "navItems",
        ["hero"] = "heroContent",
        ["about"] = "gridItems",
        ["projects"] = "projects",
        ["testimonials"] = "testimonials",
        ["experience"] = "workExperience",
        ["social"] = "socialMedia"
    };
}
