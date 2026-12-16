// Opens a web address in the default browser. Every link opens through here, so each handles a
// browser that can't be opened the same way.

using System.ComponentModel;
using System.Diagnostics;

namespace MocchiMacro
{
    public static class WebLink
    {
        public static void Open(string url)
        {
            try
            {
                // UseShellExecute hands the address to Windows, which opens it in the default
                // browser. It's already the default on .NET Framework; setting it keeps that from
                // being something the code quietly relies on.
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true })?.Dispose();
            }
            // Windows couldn't open the address, such as when no default browser is set. Nothing
            // happens then, as when the update check can't reach GitHub, rather than WinForms'
            // crash dialog coming up mid-tournament.
            catch (Win32Exception)
            {
            }
        }
    }
}
