namespace Food_Cycling.Models.Entities;

public class RestaurantDocument
{
    public int DocumentID { get; set; }
    public int RestaurantID { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string FileURL { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public string VerificationStatus { get; set; } = string.Empty;
    public DateTime? VerifiedAt { get; set; }

    public Restaurant? Restaurant { get; set; }
}
