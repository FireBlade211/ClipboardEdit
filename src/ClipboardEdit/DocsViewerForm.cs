using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAero.TaskDialog;
using System.Text.RegularExpressions;

namespace ClipboardEdit
{
    public partial class DocsViewerForm : Form
    {
        public DocsViewerForm()
        {
            InitializeComponent();
            label1.Text = string.Empty;
        }

        public bool AllowNavigate { get; set; }


#nullable enable
        private const string LearnHost = "learn.microsoft.com";

        private static Uri? NormalizeLearnUri(Uri? uri)
        {
            if (uri is null)
                return null;

            if (uri.IsAbsoluteUri &&
                uri.Scheme == Uri.UriSchemeHttps &&
                uri.Host.Equals(LearnHost, StringComparison.OrdinalIgnoreCase))
            {
                return uri;
            }

            // Handle about:/... URIs.
            if (!uri.IsAbsoluteUri ||
                !uri.Scheme.Equals("about", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Uri may interpret about:/path differently depending
            // on how it was constructed, so use OriginalString.
            var original = uri.OriginalString;

            const string prefix = "about:";

            if (!original.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return null;

            string path = original.Substring(prefix.Length);

            // Ensure the path starts with exactly one slash.
            path = "/" + path.TrimStart('/');

            // Remove an existing locale prefix, if present.
            string[] segments = path.TrimStart('/').Split('/');

            if (segments.Length > 1 &&
                Regex.IsMatch(
                    segments[0],
                    @"^[a-z]{2}-[a-z]{2}$",
                    RegexOptions.IgnoreCase))
            {
                path = "/" + string.Join("/", segments, 1, segments.Length - 1);
            }

            return new Uri($"https://{LearnHost}{path}");
        }

#nullable disable

        private void webBrowser1_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {
            if (AllowNavigate)
            {
                AllowNavigate = false;
                return;
            }

            if (e.Url != null && e.Url.Scheme == "about")
            {
                e.Cancel = true;

                var normal = NormalizeLearnUri(e.Url);
                if (normal != null)
                    Process.Start(normal.ToString());
            }
        }
    }
}
