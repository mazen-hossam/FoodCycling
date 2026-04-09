namespace Food_Cycling.Models.ViewModels;

public class FormFieldViewModel
{
    public string Label { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Placeholder { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string Type { get; set; } = "text";
    public bool IsRequired { get; set; }
    public string? HelpText { get; set; }
}
