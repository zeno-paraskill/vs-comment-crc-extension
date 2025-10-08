using Microsoft.VisualStudio.Imaging;
using Microsoft.VisualStudio.Imaging.Interop;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace comment_crc
{
    /// <summary>
    /// Command handler
    /// </summary>
    internal sealed class comment_crc_commands
    {
        /// <summary>
        /// Command ID.
        /// </summary>
        public const int CommandId = 0x0100;
        public const int verify_command_id = 0x0101;
        public const int CreateInlineCommandId = 0x0102;
        public const int RenewInlineCommandId = 0x0103;
        public const int create_block_CommandId = 0x0104;
        public const int renew_block_CommandId = 0x0105;

        /// <summary>
        /// Command menu group (command set GUID).
        /// </summary>
        public static readonly Guid CommandSet = new Guid("9301ceb6-479c-4387-9d9a-9010d2f586a8");

        /// <summary>
        /// VS Package that provides this command, not null.
        /// </summary>
        private readonly AsyncPackage package;

        /// <summary>
        /// Initializes a new instance of the <see cref="comment_crc_commands"/> class.
        /// Adds our command handlers for menu (commands must exist in the command table file)
        /// </summary>
        /// <param name="package">Owner package, not null.</param>
        /// <param name="commandService">Command service to add command to, not null.</param>
        private comment_crc_commands(AsyncPackage package, OleMenuCommandService commandService)
        {
            this.package = package ?? throw new ArgumentNullException(nameof(package));
            commandService = commandService ?? throw new ArgumentNullException(nameof(commandService));

            var menuCommandID = new CommandID(CommandSet, CommandId);
            var menuItem = new MenuCommand(this.Execute, menuCommandID);
            commandService.AddCommand(menuItem);

            var verify_cmd_id = new CommandID(CommandSet, verify_command_id);
            var verify_menu_item = new MenuCommand(this.ExecuteVerify, verify_cmd_id);
            commandService.AddCommand(verify_menu_item);

            var create_inline_cmd_id = new CommandID(CommandSet, CreateInlineCommandId);
            var create_inline_menu_item = new MenuCommand(this.ExecuteCreateInline, create_inline_cmd_id);
            commandService.AddCommand(create_inline_menu_item);

            var renew_inline_cmd_id = new CommandID(CommandSet, RenewInlineCommandId);
            var renew_inline_menu_item = new MenuCommand(this.ExecuteRenewInline, renew_inline_cmd_id);
            commandService.AddCommand(renew_inline_menu_item);

            var create_block_cmd_id = new CommandID(CommandSet, create_block_CommandId);
            var create_block_menu_item = new MenuCommand(this.Execute_create_block, create_block_cmd_id);
            commandService.AddCommand(create_block_menu_item);

            var renew_block_cmd_id = new CommandID(CommandSet, renew_block_CommandId);
            var renew_block_menu_item = new MenuCommand(this.Execute_renew_block, renew_block_cmd_id);
            commandService.AddCommand(renew_block_menu_item);
        }

        /// <summary>
        /// Gets the instance of the command.
        /// </summary>
        public static comment_crc_commands Instance
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the service provider from the owner package.
        /// </summary>
        private Microsoft.VisualStudio.Shell.IAsyncServiceProvider ServiceProvider
        {
            get
            {
                return this.package;
            }
        }

        /// <summary>
        /// Initializes the singleton instance of the command.
        /// </summary>
        /// <param name="package">Owner package, not null.</param>
        public static async Task InitializeAsync(AsyncPackage package)
        {
            // Switch to the main thread - the call to AddCommand in HelloCommand's constructor requires
            // the UI thread.
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);

            OleMenuCommandService commandService = await package.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
            Instance = new comment_crc_commands(package, commandService);
        }

        /// <summary>
        /// This function is the callback used to execute the command when the menu item is clicked.
        /// See the constructor to see how the menu item is associated with this function using
        /// OleMenuCommandService service and MenuCommand class.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event args.</param>
        private void Execute(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            string message = string.Format(CultureInfo.CurrentCulture, "Inside {0}.MenuItemCallback()", this.GetType().FullName);
            string title = "HelloCommand";

            // Show a message box to prove we were here
            VsShellUtilities.ShowMessageBox(
                this.package,
                message,
                title,
                OLEMSGICON.OLEMSGICON_INFO,
                OLEMSGBUTTON.OLEMSGBUTTON_OK,
                OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
        }



        private string GetActiveFilePath()
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            // Use the package instance to get DTE
            var dte = (EnvDTE.DTE)Microsoft.VisualStudio.Shell.Package.GetGlobalService(typeof(EnvDTE.DTE));
            return dte?.ActiveDocument?.FullName;
        }




        string exePath = @"C:\Users\Zeno\Documents\projects 2\comment crc\comment_crc.exe";







        private void ShowToast(string message, OLEMSGICON iconType = OLEMSGICON.OLEMSGICON_INFO)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            // Get the InfoBar factory
            var infoBarFactory = Package.GetGlobalService(typeof(SVsInfoBarUIFactory)) as IVsInfoBarUIFactory;
            if (infoBarFactory == null)
                return;

            // Prepare text span
            var textSpans = new InfoBarTextSpan[] { new InfoBarTextSpan(message) };
            var actionItems = new List<InfoBarActionItem>();

            // Select icon based on type
            ImageMoniker moniker;
            switch (iconType)
            {
                case OLEMSGICON.OLEMSGICON_CRITICAL:
                    moniker = KnownMonikers.StatusError;
                    break;
                case OLEMSGICON.OLEMSGICON_WARNING:
                    moniker = KnownMonikers.StatusWarning;
                    break;
                default:
                    moniker = KnownMonikers.StatusInformation;
                    break;
            }

            // Create InfoBar model
            var model = new InfoBarModel(textSpans, actionItems, moniker, true);

            // Get shell UI hierarchy root (the main window)
            var shell = Package.GetGlobalService(typeof(SVsShell)) as IVsShell;
            if (shell is IVsWindowFrame frame)
            {
                var infoBarHost = frame as IVsInfoBarHost;
                if (infoBarHost != null)
                {
                    var infoBarUIElement = infoBarFactory.CreateInfoBar(model);
                    infoBarHost.AddInfoBar(infoBarUIElement);
                    return;
                }
            }

            // Fallback: write to status bar if InfoBar not available
            var status = (IVsStatusbar)Package.GetGlobalService(typeof(SVsStatusbar));
            status?.SetText(message);
        }


        private void ExecuteVerify(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            string filePath = GetActiveFilePath();
            if (string.IsNullOrEmpty(filePath))
            {
                VsShellUtilities.ShowMessageBox(
                    this.package,
                    "No active document detected.",
                    "Verify Comment CRC",
                    OLEMSGICON.OLEMSGICON_WARNING,
                    OLEMSGBUTTON.OLEMSGBUTTON_OK,
                    OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
                return;
            }

            // Launch your CRC tool

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = $"verify_file \"{filePath}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = System.IO.Path.GetDirectoryName(filePath)
                };

                using (var process = Process.Start(psi))
                {
                    string stdout = process.StandardOutput.ReadToEnd();
                    string stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    string message = "";
                    if (!string.IsNullOrWhiteSpace(stdout))
                        message += stdout.Trim();
                    if (!string.IsNullOrWhiteSpace(stderr))
                        message += "\n\nErrors:\n" + stderr.Trim();

                    if (string.IsNullOrWhiteSpace(message))
                        message = "CRC verification completed (no output).";

                    ShowToast(message,process.ExitCode == 0 ? OLEMSGICON.OLEMSGICON_INFO : OLEMSGICON.OLEMSGICON_WARNING);

                }
            }
            catch (Exception ex)
            {
                VsShellUtilities.ShowMessageBox(
                    this.package,
                    $"Error running comment_crc.exe:\n{ex.Message}",
                    "Verify Comment CRC",
                    OLEMSGICON.OLEMSGICON_CRITICAL,
                    OLEMSGBUTTON.OLEMSGBUTTON_OK,
                    OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
            }
        }




        private void ExecuteCreateInline(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            var dte = (EnvDTE.DTE)Package.GetGlobalService(typeof(EnvDTE.DTE));
            string filePath = dte?.ActiveDocument?.FullName;
            int lineNumber = ((EnvDTE.TextSelection)dte.ActiveDocument.Selection).ActivePoint.Line;


            if (string.IsNullOrEmpty(filePath))
            {
                VsShellUtilities.ShowMessageBox(
                    this.package,
                    "No active document detected.",
                    "Create Inline Comment CRC",
                    OLEMSGICON.OLEMSGICON_WARNING,
                    OLEMSGBUTTON.OLEMSGBUTTON_OK,
                    OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
                return;
            }

            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = $"create_inline_comment_crc \"{filePath}\" {lineNumber}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = System.IO.Path.GetDirectoryName(filePath)
                };

                using (var process = System.Diagnostics.Process.Start(psi))
                {
                    string stdout = process.StandardOutput.ReadToEnd();
                    string stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    string message = string.IsNullOrWhiteSpace(stdout) ? "(no output)" : stdout.Trim();
                    if (!string.IsNullOrWhiteSpace(stderr))
                        message += "\n\nErrors:\n" + stderr.Trim();

                    ShowToast(message, process.ExitCode == 0 ? OLEMSGICON.OLEMSGICON_INFO : OLEMSGICON.OLEMSGICON_WARNING);

                }
            }
            catch (Exception ex)
            {
                VsShellUtilities.ShowMessageBox(
                    this.package,
                    $"Error running comment_crc.exe:\n{ex.Message}",
                    "Create Inline Comment CRC",
                    OLEMSGICON.OLEMSGICON_CRITICAL,
                    OLEMSGBUTTON.OLEMSGBUTTON_OK,
                    OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
            }
        }


        private void ExecuteRenewInline(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            var dte = (EnvDTE.DTE)Microsoft.VisualStudio.Shell.Package.GetGlobalService(typeof(EnvDTE.DTE));
            string filePath = dte?.ActiveDocument?.FullName;

            if (string.IsNullOrEmpty(filePath))
            {
                // Toast (non-modal) — assumes ShowToast exists as in prior snippets
                ShowToast("No active document detected.", OLEMSGICON.OLEMSGICON_WARNING);
                return;
            }

            int lineNumber = -1;
            try
            {
                var sel = (EnvDTE.TextSelection)dte.ActiveDocument.Selection;
                lineNumber = sel.ActivePoint.Line; // 1-based
            }
            catch
            {
                lineNumber = -1;
            }

            string args = $"renew_inline_comment_crc \"{filePath}\" {lineNumber}";

            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = System.IO.Path.GetDirectoryName(filePath)
                };

                using (var process = System.Diagnostics.Process.Start(psi))
                {
                    string stdout = process.StandardOutput.ReadToEnd();
                    string stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    // Log full details to your Output pane (assumes WriteOutput helper from earlier)
                    string message = string.IsNullOrWhiteSpace(stdout) ? "(no output)" : stdout.Trim();
                    if (!string.IsNullOrWhiteSpace(stderr))
                        message += "\n\nErrors:\n" + stderr.Trim();

                    ShowToast(message, process.ExitCode == 0 ? OLEMSGICON.OLEMSGICON_INFO : OLEMSGICON.OLEMSGICON_WARNING);

                    // Optional: reload the file from disk if your tool modified it
                    // try { dte.ExecuteCommand("File.ReloadFromDisk"); } catch { /* ignore */ }
                }
            }
            catch (Exception ex)
            {
                VsShellUtilities.ShowMessageBox(
                    this.package,
                    $"Error running comment_crc.exe:\n{ex.Message}",
                    "Renew Inline Comment CRC",
                    OLEMSGICON.OLEMSGICON_CRITICAL,
                    OLEMSGBUTTON.OLEMSGBUTTON_OK,
                    OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
            }
        }



        private void Execute_create_block(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            var dte = (EnvDTE.DTE)Microsoft.VisualStudio.Shell.Package.GetGlobalService(typeof(EnvDTE.DTE));
            string filePath = dte?.ActiveDocument?.FullName;

            if (string.IsNullOrEmpty(filePath))
            {
                // Toast (non-modal) — assumes ShowToast exists as in prior snippets
                ShowToast("No active document detected.", OLEMSGICON.OLEMSGICON_WARNING);
                return;
            }

            int lineNumber = -1;
            try
            {
                var sel = (EnvDTE.TextSelection)dte.ActiveDocument.Selection;
                lineNumber = sel.ActivePoint.Line; // 1-based
            }
            catch
            {
                lineNumber = -1;
            }

            string args = $"create_block_comment_crc  \"{filePath}\" {lineNumber}";

            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = System.IO.Path.GetDirectoryName(filePath)
                };

                using (var process = System.Diagnostics.Process.Start(psi))
                {
                    string stdout = process.StandardOutput.ReadToEnd();
                    string stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    // Log full details to your Output pane (assumes WriteOutput helper from earlier)
                    string message = string.IsNullOrWhiteSpace(stdout) ? "(no output)" : stdout.Trim();
                    if (!string.IsNullOrWhiteSpace(stderr))
                        message += "\n\nErrors:\n" + stderr.Trim();

                    ShowToast(message, process.ExitCode == 0 ? OLEMSGICON.OLEMSGICON_INFO : OLEMSGICON.OLEMSGICON_WARNING);

                    // Optional: reload the file from disk if your tool modified it
                    // try { dte.ExecuteCommand("File.ReloadFromDisk"); } catch { /* ignore */ }
                }
            }
            catch (Exception ex)
            {
                VsShellUtilities.ShowMessageBox(
                    this.package,
                    $"Error running comment_crc.exe:\n{ex.Message}",
                    "Create Block Comment CRC",
                    OLEMSGICON.OLEMSGICON_CRITICAL,
                    OLEMSGBUTTON.OLEMSGBUTTON_OK,
                    OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
            }
        }


        private void Execute_renew_block(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            var dte = (EnvDTE.DTE)Microsoft.VisualStudio.Shell.Package.GetGlobalService(typeof(EnvDTE.DTE));
            string filePath = dte?.ActiveDocument?.FullName;

            if (string.IsNullOrEmpty(filePath))
            {
                // Toast (non-modal) — assumes ShowToast exists as in prior snippets
                ShowToast("No active document detected.", OLEMSGICON.OLEMSGICON_WARNING);
                return;
            }

            int lineNumber = -1;
            try
            {
                var sel = (EnvDTE.TextSelection)dte.ActiveDocument.Selection;
                lineNumber = sel.ActivePoint.Line; // 1-based
            }
            catch
            {
                lineNumber = -1;
            }

            string args = $"renew_block_comment_crc  \"{filePath}\" {lineNumber}";

            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = System.IO.Path.GetDirectoryName(filePath)
                };

                using (var process = System.Diagnostics.Process.Start(psi))
                {
                    string stdout = process.StandardOutput.ReadToEnd();
                    string stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    // Log full details to your Output pane (assumes WriteOutput helper from earlier)
                    string message = string.IsNullOrWhiteSpace(stdout) ? "(no output)" : stdout.Trim();
                    if (!string.IsNullOrWhiteSpace(stderr))
                        message += "\n\nErrors:\n" + stderr.Trim();

                    ShowToast(message, process.ExitCode == 0 ? OLEMSGICON.OLEMSGICON_INFO : OLEMSGICON.OLEMSGICON_WARNING);

                    // Optional: reload the file from disk if your tool modified it
                    // try { dte.ExecuteCommand("File.ReloadFromDisk"); } catch { /* ignore */ }
                }
            }
            catch (Exception ex)
            {
                VsShellUtilities.ShowMessageBox(
                    this.package,
                    $"Error running comment_crc.exe:\n{ex.Message}",
                    "Renew Block Comment CRC",
                    OLEMSGICON.OLEMSGICON_CRITICAL,
                    OLEMSGBUTTON.OLEMSGBUTTON_OK,
                    OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
            }
        }







    }
}
