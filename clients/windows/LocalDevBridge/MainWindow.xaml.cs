using System.Windows;
using System.Windows.Threading;

namespace LocalDevBridge;

public partial class MainWindow : Window
{
    private DiagnosticRequest? pending;
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };

    public MainWindow()
    {
        InitializeComponent();
        timer.Tick += (_, _) => {
            if (pending is not null && DateTimeOffset.UtcNow >= pending.ExpiresAt)
                Clear("Request expired. Nothing executed.");
        };
        timer.Start();
        Closed += (_, _) => timer.Stop();
    }

    private void Request_Click(object sender, RoutedEventArgs e)
    {
        pending = new DiagnosticRequest(Guid.NewGuid(), DateTimeOffset.UtcNow.AddMinutes(2));
        Details.Text = $"Request: {pending.Id}\nOrigin: local diagnostic\nAction: display guest Windows version (cmd /k ver)\nIsolation: Windows Sandbox; no host folders or networking\nExpires in 2 minutes.";
        Approve.IsEnabled = Reject.IsEnabled = true;
        Status.Text = "Awaiting local approval.";
    }

    private void Reject_Click(object sender, RoutedEventArgs e) => Clear("Rejected locally. Nothing executed.");

    private void Approve_Click(object sender, RoutedEventArgs e)
    {
        var request = pending;
        Clear("Approval consumed.");
        if (request is null || DateTimeOffset.UtcNow >= request.ExpiresAt)
        {
            Status.Text = "Missing or expired request. Nothing executed.";
            return;
        }
        try
        {
            SandboxDiagnostic.Launch();
            Status.Text = "Sandbox launch requested. Check the guest window. No remote execution enabled.";
        }
        catch (Exception ex)
        {
            Status.Text = $"Sandbox unavailable or launch failed. No host fallback. {ex.Message}";
        }
    }

    private void Clear(string status)
    {
        pending = null;
        Approve.IsEnabled = Reject.IsEnabled = false;
        Details.Text = "No pending request.";
        Status.Text = status;
    }

    private sealed record DiagnosticRequest(Guid Id, DateTimeOffset ExpiresAt);
}
