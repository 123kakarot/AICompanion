using System.IO;
using System.Security;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Utility class for validating and securing file paths to prevent path traversal attacks.
/// Ensures all file operations stay within designated project boundaries.
/// </summary>
public static class PathValidator
{
    /// <summary>
    /// Validates and combines a base directory with a filename, ensuring the result stays within project bounds.
    /// </summary>
    /// <param name="baseDirectory">Base directory (e.g., "./Output")</param>
    /// <param name="fileName">Filename or relative path</param>
    /// <param name="logger">Optional logger for security warnings</param>
    /// <returns>Validated full path within base directory</returns>
    /// <exception cref="SecurityException">Thrown if path traversal is detected</exception>
    public static string GetSafePath(string baseDirectory, string fileName, ILogger? logger = null)
    {
        // Normalize base directory
        if (string.IsNullOrWhiteSpace(baseDirectory))
        {
            throw new ArgumentException("Base directory cannot be null or empty", nameof(baseDirectory));
        }

        // Remove any absolute path indicators from filename
        fileName = SanitizeFileName(fileName);

        // Get full paths
        var baseFullPath = Path.GetFullPath(baseDirectory);
        var combinedPath = Path.Combine(baseFullPath, fileName);
        var fullPath = Path.GetFullPath(combinedPath);

        // Security check: Ensure result is within base directory
        if (!fullPath.StartsWith(baseFullPath, StringComparison.OrdinalIgnoreCase))
        {
            var message = $"Path traversal attack blocked: '{fileName}' escapes base directory '{baseDirectory}'";
            logger?.LogWarning("{Message}", message);
            throw new SecurityException(message);
        }

        // Additional check: Block suspicious patterns
        if (ContainsSuspiciousPatterns(fileName))
        {
            var message = $"Suspicious path pattern blocked: '{fileName}'";
            logger?.LogWarning("{Message}", message);
            throw new SecurityException(message);
        }

        return fullPath;
    }

    /// <summary>
    /// Sanitizes a filename by removing absolute path indicators and dangerous characters.
    /// </summary>
    private static string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("Filename cannot be null or empty", nameof(fileName));
        }

        // Remove leading slashes and backslashes
        fileName = fileName.TrimStart('/', '\\');

        // Remove drive letters (C:\, D:\, etc.)
        fileName = Regex.Replace(fileName, @"^[A-Za-z]:\\", string.Empty);

        // Remove UNC paths (\\server\share)
        fileName = Regex.Replace(fileName, @"^\\\\", string.Empty);

        // Normalize path separators to current OS
        fileName = fileName.Replace('/', Path.DirectorySeparatorChar)
                           .Replace('\\', Path.DirectorySeparatorChar);

        return fileName;
    }

    /// <summary>
    /// Checks for suspicious patterns that might indicate path traversal or malicious intent.
    /// </summary>
    private static bool ContainsSuspiciousPatterns(string fileName)
    {
        var suspiciousPatterns = new[]
        {
            "..",          // Parent directory navigation
            "~",           // Home directory reference
            "$",           // Environment variable reference
            "%",           // Windows environment variable
        };

        // Check for suspicious patterns
        foreach (var pattern in suspiciousPatterns)
        {
            if (fileName.Contains(pattern, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        // Check for null bytes (path termination attack)
        if (fileName.Contains('\0'))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Validates that a path is within the project directory bounds.
    /// </summary>
    /// <param name="path">Path to validate</param>
    /// <param name="projectRoot">Project root directory</param>
    /// <returns>True if path is safe, false otherwise</returns>
    public static bool IsPathSafe(string path, string projectRoot)
    {
        try
        {
            var fullPath = Path.GetFullPath(path);
            var fullProjectRoot = Path.GetFullPath(projectRoot);
            return fullPath.StartsWith(fullProjectRoot, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}

/// <summary>
/// Exception thrown when a path security violation is detected.
/// </summary>
public class SecurityException : Exception
{
    public SecurityException(string message) : base(message) { }
}
