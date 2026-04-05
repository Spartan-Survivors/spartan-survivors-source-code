using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace SpartanSurvivors.Tool.Utilities
{
    public class ToolUtilities
    {
        public static void CopyAll(DirectoryInfo source, DirectoryInfo target, List<string> exceptions)
        {
            try
            {
                // Check if the target directory exists
                if (Directory.Exists(target.FullName) == false)
                    Directory.CreateDirectory(target.FullName);

                // Copy all the files into the new directory
                foreach (FileInfo fi in source.GetFiles())
                {
                    if (!exceptions.Contains(fi.Name))
                        fi.CopyTo(Path.Combine(target.ToString(), fi.Name), true);
                }

                // Copy all the sub directories using recursion
                foreach (DirectoryInfo diSourceDir in source.GetDirectories())
                {
                    DirectoryInfo nextTargetDir = target.CreateSubdirectory(diSourceDir.Name);
                    CopyAll(diSourceDir, nextTargetDir, exceptions);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
    }
}
