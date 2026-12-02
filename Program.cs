using System;
using System.Diagnostics;
using System.IO;
using System.Text;

try
{
    if (args.Length == 0)
    {
        Environment.ExitCode = 1;
        return;
    }

    string scriptPath = args[0];

    if (!File.Exists(scriptPath))
    {
        Environment.ExitCode = 2;
        return;
    }

    StringBuilder psArgs = new();

    psArgs.Append("-NoProfile ");
    psArgs.Append("-NonInteractive ");
    psArgs.Append("-ExecutionPolicy Bypass ");
    psArgs.Append("-WindowStyle Hidden ");
    psArgs.Append($"-File \"{scriptPath}\"");

    for (int i = 1; i < args.Length; i++)
    {
        psArgs.Append($" \"{args[i]}\"");
    }

    ProcessStartInfo psi = new()
    {
        FileName = "powershell.exe",
        Arguments = psArgs.ToString(),
        UseShellExecute = false,
        CreateNoWindow = true,
        WindowStyle = ProcessWindowStyle.Hidden
    };

    using Process? process = Process.Start(psi);

    if (process is null)
    {
        Environment.ExitCode = 3;
        return;
    }

    process.WaitForExit();

    // Original PowerShell Exit Code übernehmen
    Environment.ExitCode = process.ExitCode;
}
catch
{
    Environment.ExitCode = 4;
}