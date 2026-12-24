using System.IO;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;


namespace WPFLib.Utilities
{
    public static class Utils
    {
        public const int MOVEFILE_REPLACE_EXISTING = 0x1;

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool MoveFileEx(string lpExistingFileName, string lpNewFileName, int dwFlags);


        public static string? MakeRelativePath(this string targetPath, string basePath)
        {
            try
            {
                // Normalize both paths
                targetPath = Path.GetFullPath(targetPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                basePath = Path.GetFullPath(basePath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                // Check if paths are on the same drive
                if (Path.GetPathRoot(targetPath) != Path.GetPathRoot(basePath))
                {
                    throw new InvalidOperationException("Cannot create a relative path between paths on different drives.");
                }

                // Find the directory of the base path
                var baseDirectory = Path.GetDirectoryName(basePath);

                if (baseDirectory == null) return null;

                // Compute the relative path from the base directory to the target path
                string relativePath = Path.GetRelativePath(baseDirectory, targetPath);

                // Prepend a single ".." to the relative path
                return $"..{Path.DirectorySeparatorChar}{relativePath.Replace("..\\", "")}";
            }
            catch
            {
                // Catch any exception and return null
                return null;
            }


        }
        public static string? ShowSaveFile(List<string> extensions, string defaultFileName = "file", string title = "Save File")
        {
            if(extensions.Count == 0)
            {
                return null;
            }
            var sd = new SaveFileDialog
            {
                RestoreDirectory = true,
                FilterIndex = 1, //1-based index
                Filter = string.Join("|", extensions),
                Title = title,
                FileName = defaultFileName,
                CheckPathExists = true
            };
            return sd.ShowDialog() == true ? sd.FileName : null;
        }
        public static string? ShowOpenFile(List<string> extensions, string title = "Open File")
        {
            if (extensions.Count == 0)
            {
                return null;
            }
            var sd = new OpenFileDialog
            {
                RestoreDirectory = true,
                FilterIndex = 1, //1-based index
                Filter = string.Join("|", extensions),
                Title = title,
                CheckPathExists = true
            };
            return sd.ShowDialog() == true ? sd.FileName : null;
        }

        public static string? ShowOpenFolder(string title = "Select a Folder")
        {
            var fbd = new OpenFolderDialog
            {
                Title = title,
                Multiselect = false
            };
            return fbd.ShowDialog() == true ? fbd.FolderName : null;
        }

        public static bool HasWritePermission(string directoryPath)
        {
            try
            {
                var d = new DirectoryInfo(directoryPath);
                // Get the directory's access control list
                var directorySecurity = d.GetAccessControl();

                // Get the current user's identity
                var currentUser = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(currentUser);

                // Check if the user has write permission
                var rules = directorySecurity.GetAccessRules(true, true, typeof(SecurityIdentifier));
                foreach (FileSystemAccessRule rule in rules)
                {
                    if (rule.IdentityReference is not SecurityIdentifier sr) continue;
                    if (principal.IsInRole(sr))
                    {
                        if ((rule.FileSystemRights & FileSystemRights.WriteData) > 0)
                        {
                            if (rule.AccessControlType == AccessControlType.Allow)
                            {
                                return true; // Write permission is explicitly allowed
                            }
                            else if (rule.AccessControlType == AccessControlType.Deny)
                            {
                                return false; // Write permission is explicitly denied
                            }
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                return false; // Current user does not have access to the directory
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return false;
            }

            return false; // No write permission found
        }

        public static bool IsDirectoryWritable(string directoryPath)
        {
            try
            {
                // Create a temporary file in the directory
                string tempFilePath = Path.Combine(directoryPath, "test_write_permission.tmp");
                using (FileStream fs = File.Create(tempFilePath))
                {
                    fs.WriteByte(0); // Write a single byte to the file
                }

                // Delete the temporary file
                File.Delete(tempFilePath);
                return true; // Successfully wrote and deleted the file
            }
            catch (UnauthorizedAccessException)
            {
                return false; // No write permission
            }
            catch (IOException)
            {
                return false; // Could not write due to IO issues
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public static bool IsDirectoryTrulyWritable(string directoryPath)
        {
            // Check ACL for write permissions
            if (!HasWritePermission(directoryPath))
            {
                return false; // ACL indicates no write permission
            }

            // Perform a test write operation
            return IsDirectoryWritable(directoryPath);
        }

    }
}
