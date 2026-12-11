#if UNITY_STANDALONE_WIN
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using ShellFileDialogs;

namespace SFB
{
    public class StandaloneFileBrowserWindows : IStandaloneFileBrowser
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        private static Filter[] ConvertFilters(ExtensionFilter[] extensions)
        {
            if (extensions == null || extensions.Length == 0)
            {
                return new[] { new Filter("All Files", "*") };
            }

            var list = new List<Filter>(extensions.Length);
            foreach (var ext in extensions)
            {
                var exts = (ext.Extensions == null || ext.Extensions.Length == 0)
                    ? new[] { "*" }
                    : ext.Extensions.Select(e => string.IsNullOrWhiteSpace(e) ? "*" : e.TrimStart('.')).ToArray();
                var name = string.IsNullOrEmpty(ext.Name) ? string.Join(", ", exts) : ext.Name;
                list.Add(new Filter(name, exts));
            }
            return list.ToArray();
        }

        public string[] OpenFilePanel(string title, string directory, ExtensionFilter[] extensions, bool multiselect)
        {
            var filters = ConvertFilters(extensions);
            if (multiselect)
            {
                var res = FileOpenDialog.ShowMultiSelectDialog(GetActiveWindow(), title, directory, null, filters, 0);
                return res != null ? res.ToArray() : Array.Empty<string>();
            }
            else
            {
                var res = FileOpenDialog.ShowSingleSelectDialog(GetActiveWindow(), title, directory, null, filters, 0);
                return string.IsNullOrEmpty(res) ? Array.Empty<string>() : new[] { res };
            }
        }

        public void OpenFilePanelAsync(string title, string directory, ExtensionFilter[] extensions, bool multiselect, Action<string[]> cb)
        {
            cb?.Invoke(OpenFilePanel(title, directory, extensions, multiselect));
        }

        public string[] OpenFolderPanel(string title, string directory, bool multiselect)
        {
            var res = FolderBrowserDialog.ShowDialog(GetActiveWindow(), title, directory);
            return string.IsNullOrEmpty(res) ? Array.Empty<string>() : new[] { res };
        }

        public void OpenFolderPanelAsync(string title, string directory, bool multiselect, Action<string[]> cb)
        {
            cb?.Invoke(OpenFolderPanel(title, directory, multiselect));
        }

        public string SaveFilePanel(string title, string directory, string defaultName, ExtensionFilter[] extensions)
        {
            var filters = ConvertFilters(extensions);
            var fileName = defaultName;
            if (!string.IsNullOrEmpty(fileName) && extensions != null && extensions.Length > 0
                && extensions[0].Extensions != null && extensions[0].Extensions.Length > 0)
            {
                var firstExt = extensions[0].Extensions[0]?.TrimStart('.');
                if (!string.IsNullOrEmpty(firstExt) && firstExt != "*" && !fileName.EndsWith("." + firstExt, StringComparison.OrdinalIgnoreCase))
                {
                    fileName += "." + firstExt;
                }
            }
            return FileSaveDialog.ShowDialog(GetActiveWindow(), title, directory, fileName, filters, 0) ?? string.Empty;
        }

        public void SaveFilePanelAsync(string title, string directory, string defaultName, ExtensionFilter[] extensions, Action<string> cb)
        {
            cb?.Invoke(SaveFilePanel(title, directory, defaultName, extensions));
        }
    }
}
#endif
