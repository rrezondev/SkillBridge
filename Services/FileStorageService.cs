namespace SkillBridge.Services;

public class FileStorageService
{
    private const long MaxCvBytes = 5 * 1024 * 1024; // 5 MB
    private const long MaxImageBytes = 2 * 1024 * 1024; // 2 MB

    private readonly IWebHostEnvironment _env;
    private readonly string _cvRoot;
    private readonly string _logoRoot;
    private readonly string _avatarRoot;

    public FileStorageService(IWebHostEnvironment env)
    {
        _env = env;
        // Store CVs outside wwwroot so unauthenticated users cannot access them via static URLs.
        _cvRoot = Path.Combine(_env.ContentRootPath, "Storage", "CVs");
        _logoRoot = Path.Combine(_env.WebRootPath, "uploads", "logos");
        _avatarRoot = Path.Combine(_env.WebRootPath, "uploads", "avatars");
    }

    public async Task<(bool Success, string? StoredFileName, string? Error)> SaveCvPdfAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return (false, null, "Ju lutemi zgjidhni një skedar PDF.");
        }

        if (file.Length > MaxCvBytes)
        {
            return (false, null, "Madhësia e CV-së nuk mund të kalojë 5 MB.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension != ".pdf")
        {
            return (false, null, "Lejohen vetëm skedarë në formatin PDF (.pdf).");
        }

        // Validate PDF magic header (%PDF-)
        using var stream = file.OpenReadStream();
        var header = new byte[5];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, 5));
        if (bytesRead < 5 ||
            header[0] != 0x25 || header[1] != 0x50 || header[2] != 0x44 || header[3] != 0x46 || header[4] != 0x2D)
        {
            return (false, null, "Skedari i ngarkuar nuk është një dokument PDF i vlefshëm.");
        }

        Directory.CreateDirectory(_cvRoot);
        var safeFileName = $"{Guid.NewGuid():N}.pdf";
        var fullPath = Path.Combine(_cvRoot, safeFileName);

        stream.Position = 0;
        await using var fileStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write);
        await stream.CopyToAsync(fileStream);

        return (true, safeFileName, null);
    }

    public string? GetCvFullPath(string? storedFileName)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
        {
            return null;
        }

        var safeName = Path.GetFileName(storedFileName);
        var fullPath = Path.Combine(_cvRoot, safeName);
        return File.Exists(fullPath) ? fullPath : null;
    }

    public void DeleteCv(string? storedFileName)
    {
        var fullPath = GetCvFullPath(storedFileName);
        if (fullPath != null)
        {
            File.Delete(fullPath);
        }
    }

    public Task<(bool Success, string? PublicPath, string? Error)> SaveCompanyLogoAsync(IFormFile file)
        => SaveImageAsync(file, _logoRoot, "/uploads/logos/", "Madhësia e logos nuk mund të kalojë 2 MB.");

    public void DeleteCompanyLogo(string? publicPath)
        => DeletePublicFile(publicPath, "/uploads/logos/", _logoRoot);

    public Task<(bool Success, string? PublicPath, string? Error)> SaveStudentPhotoAsync(IFormFile file)
        => SaveImageAsync(file, _avatarRoot, "/uploads/avatars/", "Madhësia e fotos nuk mund të kalojë 2 MB.");

    public void DeleteStudentPhoto(string? publicPath)
        => DeletePublicFile(publicPath, "/uploads/avatars/", _avatarRoot);

    private static async Task<(bool Success, string? PublicPath, string? Error)> SaveImageAsync(
        IFormFile file,
        string rootFolder,
        string publicPrefix,
        string sizeError)
    {
        if (file == null || file.Length == 0)
        {
            return (false, null, "Ju lutemi zgjidhni një imazh.");
        }

        if (file.Length > MaxImageBytes)
        {
            return (false, null, sizeError);
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        string[] allowedExtensions = [".png", ".jpg", ".jpeg", ".webp"];
        if (!allowedExtensions.Contains(extension))
        {
            return (false, null, "Lejohen vetëm imazhet PNG, JPG, JPEG ose WEBP.");
        }

        using var stream = file.OpenReadStream();
        var header = new byte[12];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, 12));
        if (!IsValidImageSignature(header, bytesRead, extension))
        {
            return (false, null, "Skedari i ngarkuar nuk është një imazh i vlefshëm.");
        }

        Directory.CreateDirectory(rootFolder);
        var safeFileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(rootFolder, safeFileName);

        stream.Position = 0;
        await using var fileStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write);
        await stream.CopyToAsync(fileStream);

        return (true, $"{publicPrefix}{safeFileName}", null);
    }

    private static void DeletePublicFile(string? publicPath, string publicPrefix, string rootFolder)
    {
        if (string.IsNullOrWhiteSpace(publicPath) || !publicPath.StartsWith(publicPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var safeName = Path.GetFileName(publicPath);
        var fullPath = Path.Combine(rootFolder, safeName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private static bool IsValidImageSignature(byte[] header, int bytesRead, string extension)
    {
        if (bytesRead < 4) return false;

        return extension switch
        {
            ".png" => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47,
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".webp" => bytesRead >= 12 &&
                       header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                       header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            _ => false
        };
    }
}
