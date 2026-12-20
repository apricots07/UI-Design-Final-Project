using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Copies this project into the GitHub Desktop folder so it can be committed.
/// Tools ▸ The Last Patient ▸ Sync To GitHub Folder
/// Mirrors Assets, Packages and ProjectSettings (files that were removed here are
/// removed there too) and copies README.md, .gitignore and the Video folder.
/// The .git folder in the target is never touched, so everything can be undone in Git.
/// </summary>
public static class SyncToGitHubFolder
{
    private const string PrefKey = "TheLastPatient.GitHubFolder";
    private static readonly string[] MirroredFolders = { "Assets", "Packages", "ProjectSettings", "Video" };
    private static readonly string[] RootFiles = { "README.md", ".gitignore" };

    [MenuItem("Tools/The Last Patient/Sync To GitHub Folder")]
    public static void Sync()
    {
        string source = Directory.GetParent(Application.dataPath).FullName;
        string defaultTarget = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments),
            "GitHub", "UI Design Final Project");
        string target = EditorPrefs.GetString(PrefKey, defaultTarget);

        if (!Directory.Exists(Path.Combine(target, ".git")))
        {
            target = EditorUtility.OpenFolderPanel("Select your GitHub repository folder", target, "");
            if (string.IsNullOrEmpty(target)) return;
            if (!Directory.Exists(Path.Combine(target, ".git")))
            {
                EditorUtility.DisplayDialog("Sync To GitHub Folder", "That folder has no .git folder, so it is not a Git repository.", "OK");
                return;
            }
        }

        if (!EditorUtility.DisplayDialog("Sync To GitHub Folder",
                "Copy this project to:\n" + target + "\n\nFiles removed from this project are removed there too (you can undo it in GitHub Desktop).",
                "Sync", "Cancel"))
            return;

        EditorPrefs.SetString(PrefKey, target);
        AssetDatabase.SaveAssets();

        int copied = 0, removed = 0;
        foreach (string folder in MirroredFolders)
            Mirror(Path.Combine(source, folder), Path.Combine(target, folder), ref copied, ref removed);

        foreach (string file in RootFiles)
        {
            string from = Path.Combine(source, file);
            if (File.Exists(from) && CopyIfChanged(from, Path.Combine(target, file))) copied++;
        }

        string message = $"Done. {copied} file(s) copied, {removed} file(s) removed.\nNow open GitHub Desktop, write a commit message and press Commit, then Push origin.";
        Debug.Log("[Sync] " + message);
        EditorUtility.DisplayDialog("Sync To GitHub Folder", message, "OK");
    }

    private static void Mirror(string from, string to, ref int copied, ref int removed)
    {
        if (!Directory.Exists(from)) return;
        Directory.CreateDirectory(to);

        var keep = new HashSet<string>();
        foreach (string file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
        {
            string relative = file.Substring(from.Length + 1);
            keep.Add(relative.ToLowerInvariant());
            if (CopyIfChanged(file, Path.Combine(to, relative))) copied++;
        }

        foreach (string file in Directory.GetFiles(to, "*", SearchOption.AllDirectories))
        {
            string relative = file.Substring(to.Length + 1);
            if (keep.Contains(relative.ToLowerInvariant())) continue;
            File.SetAttributes(file, FileAttributes.Normal);
            File.Delete(file);
            removed++;
        }

        // Remove folders that are now empty (deepest first).
        var dirs = new List<string>(Directory.GetDirectories(to, "*", SearchOption.AllDirectories));
        dirs.Sort((a, b) => b.Length.CompareTo(a.Length));
        foreach (string dir in dirs)
            if (Directory.GetFileSystemEntries(dir).Length == 0) Directory.Delete(dir);
    }

    private static bool CopyIfChanged(string from, string to)
    {
        var src = new FileInfo(from);
        var dst = new FileInfo(to);
        if (dst.Exists && dst.Length == src.Length && SameBytes(File.ReadAllBytes(to), File.ReadAllBytes(from)))
            return false;

        Directory.CreateDirectory(Path.GetDirectoryName(to));
        File.Copy(from, to, true);
        return true;
    }

    private static bool SameBytes(byte[] a, byte[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (a[i] != b[i]) return false;
        return true;
    }
}
