namespace Unimart.ViewModels.Admin.Forms;

public class AdminTextInputViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }

    public string Type { get; set; } = "text";

    public bool Required { get; set; }

    public string? Placeholder { get; set; }

    public string? Autocomplete { get; set; }

    public string? Min { get; set; }

    public string? Max { get; set; }

    public string? Step { get; set; }

    public string ContainerClass { get; set; } = "block";

    public string? InputClass { get; set; }

    public string? HelpText { get; set; }
}

public class AdminSelectInputViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }

    public bool Required { get; set; }

    public string ContainerClass { get; set; } = "block";

    public string? SelectClass { get; set; }

    public string? HelpText { get; set; }

    public IReadOnlyList<AdminSelectOptionViewModel> Options { get; set; } = [];
}

public class AdminSelectOptionViewModel
{
    public string Value { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}

public class AdminTextareaInputViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }

    public bool Required { get; set; }

    public string? Placeholder { get; set; }

    public string? HelpText { get; set; }

    public int Rows { get; set; } = 4;

    public string ContainerClass { get; set; } = "block";

    public string? TextareaClass { get; set; }
}

public class AdminRichTextareaInputViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }

    public bool Required { get; set; }

    public string? Placeholder { get; set; }

    public string? HelpText { get; set; }

    public int Rows { get; set; } = 3;

    public string ContainerClass { get; set; } = "block";

    public string? TextareaClass { get; set; }
}

public class AdminCheckboxInputViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Value { get; set; } = "true";

    public bool Checked { get; set; }

    public bool IncludeFalseValue { get; set; } = true;

    public string ContainerClass { get; set; } = "flex items-center gap-2 text-[13px] font-semibold text-ink-700";
}

public class AdminRadioGroupViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }

    public string ContainerClass { get; set; } = "block";

    public string OptionGridClass { get; set; } = "mt-2 grid gap-3 sm:grid-cols-3";

    public string? OptionDataAttributeName { get; set; }

    public IReadOnlyList<AdminSelectOptionViewModel> Options { get; set; } = [];
}

public class AdminFormActionsViewModel
{
    public string FormId { get; set; } = string.Empty;

    public string CancelUrl { get; set; } = string.Empty;

    public string SaveText { get; set; } = "Save Changes";

    public string CancelText { get; set; } = "Cancel";

    public string Icon { get; set; } = "save";
}
