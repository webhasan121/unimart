namespace Unimart.ViewModels.Admin.Forms;

public class AdminThumbnailUploadViewModel
{
    public string Label { get; set; } = "Thumbnail";

    public string FileName { get; set; } = string.Empty;

    public string? ExistingUrlName { get; set; }

    public string? ExistingUrl { get; set; }

    public string InputId { get; set; } = "thumb-input";

    public string PreviewId { get; set; } = "thumb-preview";

    public string IconId { get; set; } = "thumb-icon";

    public string Accept { get; set; } = ".png,.jpg,.jpeg,.webp";

    public string? HelpText { get; set; }
}

public class AdminDropzoneUploadViewModel
{
    public string Label { get; set; } = "Media";

    public string FileName { get; set; } = string.Empty;

    public string? ExistingUrlsName { get; set; }

    public string? ExistingUrls { get; set; }

    public bool Multiple { get; set; } = true;

    public string Accept { get; set; } = "image/*";

    public string Title { get; set; } = "Drop files here or click to upload.";

    public string Subtitle { get; set; } = "Upload up to 10 files";

    public string PreviewId { get; set; } = "media-preview";

    public string? HelpText { get; set; }
}
