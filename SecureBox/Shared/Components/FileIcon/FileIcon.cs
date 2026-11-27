using Avalonia;
using Avalonia.Controls.Primitives;
using SecureBox.Methods;

namespace SecureBox.Components.FileIcon;

/// <summary>
/// Icon of an item of the vault. The <see cref="Kind"/> is worked out from the
/// <see cref="Type"/> and the <see cref="Extension"/>, and the theme picks the
/// symbol and colour of each kind.
/// </summary>
public class FileIcon : TemplatedControl
{
    public static readonly StyledProperty<string> ExtensionProperty = AvaloniaProperty.Register<
        FileIcon,
        string
    >(nameof(Extension));

    public string Extension
    {
        get => GetValue(ExtensionProperty);
        set => SetValue(ExtensionProperty, value);
    }

    public static readonly StyledProperty<string> TypeProperty = AvaloniaProperty.Register<
        FileIcon,
        string
    >(nameof(Type));

    public string Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public static readonly DirectProperty<FileIcon, FileIconKind> KindProperty =
        AvaloniaProperty.RegisterDirect<FileIcon, FileIconKind>(nameof(Kind), o => o.Kind);

    private FileIconKind _kind = FileIconKind.File;

    /// <summary>
    /// What the item is, used by the theme to choose the symbol
    /// </summary>
    public FileIconKind Kind
    {
        get => _kind;
        private set => SetAndRaise(KindProperty, ref _kind, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ExtensionProperty || change.Property == TypeProperty)
            Kind = GetKind(Type, Extension);
    }

    private static readonly Dictionary<string, FileIconKind> KindsByExtension = new(
        StringComparer.OrdinalIgnoreCase
    )
    {
        [Encryption.SecretExtension] = FileIconKind.Secret,

        [".jpg"] = FileIconKind.Image,
        [".jpeg"] = FileIconKind.Image,
        [".png"] = FileIconKind.Image,
        [".gif"] = FileIconKind.Image,
        [".bmp"] = FileIconKind.Image,
        [".webp"] = FileIconKind.Image,
        [".svg"] = FileIconKind.Image,
        [".tif"] = FileIconKind.Image,
        [".tiff"] = FileIconKind.Image,
        [".heic"] = FileIconKind.Image,
        [".ico"] = FileIconKind.Image,

        [".pdf"] = FileIconKind.Pdf,

        [".mp3"] = FileIconKind.Audio,
        [".wav"] = FileIconKind.Audio,
        [".flac"] = FileIconKind.Audio,
        [".ogg"] = FileIconKind.Audio,
        [".m4a"] = FileIconKind.Audio,
        [".aac"] = FileIconKind.Audio,

        [".mp4"] = FileIconKind.Video,
        [".mkv"] = FileIconKind.Video,
        [".mov"] = FileIconKind.Video,
        [".avi"] = FileIconKind.Video,
        [".webm"] = FileIconKind.Video,
        [".wmv"] = FileIconKind.Video,

        [".zip"] = FileIconKind.Archive,
        [".7z"] = FileIconKind.Archive,
        [".rar"] = FileIconKind.Archive,
        [".tar"] = FileIconKind.Archive,
        [".gz"] = FileIconKind.Archive,
        [".bz2"] = FileIconKind.Archive,

        [".cs"] = FileIconKind.Code,
        [".js"] = FileIconKind.Code,
        [".ts"] = FileIconKind.Code,
        [".py"] = FileIconKind.Code,
        [".json"] = FileIconKind.Code,
        [".xml"] = FileIconKind.Code,
        [".yml"] = FileIconKind.Code,
        [".yaml"] = FileIconKind.Code,
        [".html"] = FileIconKind.Code,
        [".css"] = FileIconKind.Code,
        [".sh"] = FileIconKind.Code,
        [".ps1"] = FileIconKind.Code,
        [".sql"] = FileIconKind.Code,

        [".pem"] = FileIconKind.Key,
        [".key"] = FileIconKind.Key,
        [".pub"] = FileIconKind.Key,
        [".crt"] = FileIconKind.Key,
        [".cer"] = FileIconKind.Key,
        [".pfx"] = FileIconKind.Key,
        [".p12"] = FileIconKind.Key,
        [".ppk"] = FileIconKind.Key,
        [".kdbx"] = FileIconKind.Key,

        [".txt"] = FileIconKind.Text,
        [".md"] = FileIconKind.Text,
        [".log"] = FileIconKind.Text,
        [".rtf"] = FileIconKind.Text,
        [".doc"] = FileIconKind.Text,
        [".docx"] = FileIconKind.Text,
        [".odt"] = FileIconKind.Text,

        [".csv"] = FileIconKind.Spreadsheet,
        [".xls"] = FileIconKind.Spreadsheet,
        [".xlsx"] = FileIconKind.Spreadsheet,
        [".ods"] = FileIconKind.Spreadsheet,

        [".ppt"] = FileIconKind.Presentation,
        [".pptx"] = FileIconKind.Presentation,
        [".odp"] = FileIconKind.Presentation,
    };

    public static FileIconKind GetKind(string? type, string? extension)
    {
        if (type == "Folder")
            return FileIconKind.Folder;

        if (!string.IsNullOrEmpty(extension) && KindsByExtension.TryGetValue(extension, out var kind))
            return kind;

        return FileIconKind.File;
    }
}

public enum FileIconKind
{
    File,
    Folder,
    Secret,
    Image,
    Pdf,
    Audio,
    Video,
    Archive,
    Code,
    Key,
    Text,
    Spreadsheet,
    Presentation,
}
