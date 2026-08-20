namespace Unimart.ViewModels.Admin.Shared;

public class AdminButtonViewModel
{
    public string Text { get; set; } = string.Empty;
    public string Variant { get; set; } = "primary";
    public string? Icon { get; set; }
    public string? Href { get; set; }
    public string Type { get; set; } = "button";
    public string? Form { get; set; }
    public string? ConfirmMessage { get; set; }
    public string? AdditionalClasses { get; set; }
}
