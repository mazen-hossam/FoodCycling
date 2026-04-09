namespace Food_Cycling.Models.Entities;

public class RecyclingCompany
{
    public int CompanyID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public ICollection<RecyclingRequest> RecyclingRequests { get; set; } = new List<RecyclingRequest>();
}
