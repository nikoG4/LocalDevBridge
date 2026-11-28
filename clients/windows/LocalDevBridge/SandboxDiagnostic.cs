using System.Diagnostics;
using System.IO;

namespace LocalDevBridge;

internal static class SandboxDiagnostic
{
    // No remote inputs, no host paths mapped, no shell command on the host.
    private const string Configuration = """
        <Configuration>
          <VGpu>Disable</VGpu>
          <Networking>Disable</Networking>
          <AudioInput>Disable</AudioInput>
          <VideoInput>Disable</VideoInput>
          <ProtectedClient>Enable</ProtectedClient>
          <PrinterRedirection>Disable</PrinterRedirection>
          <ClipboardRedirection>Disable</ClipboardRedirection>
          <LogonCommand><Command>cmd.exe /k ver</Command></LogonCommand>
        </Configuration>
        """;

    public static void Launch()
    {
        var executable = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "WindowsSandbox.exe");
        if (!File.Exists(executable))
            throw new InvalidOperationException("Windows Sandbox is not installed or enabled.");

        var path = Path.Combine(Path.GetTempPath(), $"LocalDevBridge-{Guid.NewGuid():N}.wsb");
        using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        using (var writer = new StreamWriter(stream))
            writer.Write(Configuration);

        // Launch the fixed OS sandbox binary directly, not through PowerShell or cmd.
        // The configuration is retained for this prototype; future lifecycle management will clean it up.
        var info = new ProcessStartInfo(executable) { UseShellExecute = false };
        info.ArgumentList.Add(path);
        using var process = Process.Start(info) ?? throw new InvalidOperationException("Sandbox process not started.");
    }
}
