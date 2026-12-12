namespace UI.Contracts.Game
{
    public class GameCreateRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Developer { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public string CoverImageUrl { get; set; } = string.Empty;
        public string RequiredAccessLevel { get; set; } = string.Empty;
    }
}
