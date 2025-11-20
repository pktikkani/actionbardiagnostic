using System;
using System.Runtime.InteropServices;

namespace ActionBarDiagnostic
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("================================================================================");
            Console.WriteLine("  File Explorer Action Bar Diagnostic Tool");
            Console.WriteLine("================================================================================");
            Console.WriteLine();
            Console.WriteLine("Purpose: Find the control class name for the File Explorer action bar");
            Console.WriteLine();
            Console.WriteLine("Instructions:");
            Console.WriteLine("  1. Open a File Explorer window");
            Console.WriteLine("  2. This tool will enumerate ALL child controls");
            Console.WriteLine("  3. Look for a control with:");
            Console.WriteLine("     - Class name containing 'Desktop', 'Bridge', 'UI', or 'Content'");
            Console.WriteLine("     - VISIBLE status");
            Console.WriteLine("     - Located near the top of the window");
            Console.WriteLine();
            Console.WriteLine("Current known class name: Microsoft.UI.Content.DesktopChildSiteBridge");
            Console.WriteLine();
            Console.WriteLine("Scanning for File Explorer windows...");
            Console.WriteLine("================================================================================");
            Console.WriteLine();

            bool foundExplorer = false;

            WindowsAPI.EnumWindows((hwnd, lParam) =>
            {
                if (WindowsAPI.IsExplorerWindow(hwnd))
                {
                    foundExplorer = true;
                    string title = WindowsAPI.GetWindowTitle(hwnd);

                    Console.WriteLine($"\n╔══════════════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine($"║ FOUND: {title.PadRight(70)}║");
                    Console.WriteLine($"║ HWND: 0x{hwnd.ToInt64():X}".PadRight(79) + "║");
                    Console.WriteLine($"╚══════════════════════════════════════════════════════════════════════════════╝");
                    Console.WriteLine();
                    Console.WriteLine("Enumerating ALL child controls (depth 3):\n");

                    EnumerateAllControls(hwnd, 0, 3);

                    Console.WriteLine("\n" + new string('─', 80));
                    Console.WriteLine();
                }

                return true;
            }, IntPtr.Zero);

            if (!foundExplorer)
            {
                Console.WriteLine("❌ No File Explorer windows found!");
                Console.WriteLine("   Please open File Explorer and run this tool again.");
            }
            else
            {
                Console.WriteLine("\n✓ Scan complete!");
                Console.WriteLine("\nLook for controls with these characteristics:");
                Console.WriteLine("  • Class name: Microsoft.UI.Content.DesktopChildSiteBridge (or similar)");
                Console.WriteLine("  • Status: VISIBLE");
                Console.WriteLine("  • Position: Near top of window hierarchy");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void EnumerateAllControls(IntPtr parent, int level, int maxDepth)
        {
            if (level > maxDepth) return;

            string indent = new string(' ', level * 2);
            int controlCount = 0;

            WindowsAPI.EnumChildWindows(parent, (hwnd, lParam) =>
            {
                controlCount++;
                var className = WindowsAPI.GetWindowClassName(hwnd);
                var text = WindowsAPI.GetWindowTitle(hwnd);
                bool visible = WindowsAPI.IsWindowVisible(hwnd);

                // Highlight potential action bar controls
                bool isPotentialMatch = className.Contains("Desktop") ||
                                       className.Contains("Bridge") ||
                                       className.Contains("UI") ||
                                       className.Contains("Content");

                string marker = isPotentialMatch && visible ? ">>> " : "    ";
                string status = visible ? "VISIBLE" : "HIDDEN";
                string statusColor = visible ? status : status;

                string display = $"{marker}{indent}├─ [{controlCount}] {className}";

                if (!string.IsNullOrEmpty(text) && text != "[No Title]")
                {
                    display += $" [Text: {text}]";
                }

                display += $" ({statusColor})";

                // Highlight potential matches
                if (isPotentialMatch && visible)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(display);
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine(display);
                }

                // Recursively enumerate children
                if (level < maxDepth)
                {
                    EnumerateAllControls(hwnd, level + 1, maxDepth);
                }

                return true;
            }, IntPtr.Zero);
        }
    }

    static class WindowsAPI
    {
        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool EnumChildWindows(IntPtr hWndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        public static bool IsExplorerWindow(IntPtr hwnd)
        {
            var className = new System.Text.StringBuilder(256);
            GetClassName(hwnd, className, 256);
            return className.ToString() == "CabinetWClass";
        }

        public static string GetWindowClassName(IntPtr hwnd)
        {
            var sb = new System.Text.StringBuilder(256);
            GetClassName(hwnd, sb, 256);
            return sb.ToString();
        }

        public static string GetWindowTitle(IntPtr hwnd)
        {
            int length = GetWindowTextLength(hwnd);
            if (length == 0) return "[No Title]";

            var sb = new System.Text.StringBuilder(length + 1);
            GetWindowText(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }
    }
}
