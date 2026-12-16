using System.Text.Json;

namespace MidiList;

public sealed class MainForm : Form
{
    private readonly TextBox search = new() { PlaceholderText = "Search MIDI ports…", Width = 260 };
    private readonly ComboBox direction = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly CheckBox automatic = new() { Text = "Auto refresh", Checked = true, AutoSize = true, Margin = new(12, 8, 8, 0) };
    private readonly Label summary = new() { AutoSize = true, Margin = new(0, 0, 0, 10) };
    private readonly Label status = new() { Dock = DockStyle.Fill, AutoEllipsis = true, Padding = new(0, 10, 0, 0) };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
        AutoGenerateColumns = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = true,
        BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText
    };
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 2000 };
    private ScanResult snapshot = new([], []);
    private DateTimeOffset? scannedAt;
    private bool scanning;

    public MainForm()
    {
        Text = "MIDI List";
        ClientSize = new(1120, 640);
        MinimumSize = new(780, 430);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new("Segoe UI", 10);
        BackColor = Color.FromArgb(247, 248, 250);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new(24), ColumnCount = 1, RowCount = 6 };
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.Percent, 100));
        layout.RowStyles.Add(new(SizeType.Absolute, 64));
        layout.Controls.Add(new Label { Text = "MIDI List", Font = new(Font.FontFamily, 25, FontStyle.Bold), AutoSize = true }, 0, 0);
        layout.Controls.Add(new Label { Text = "Discover the MIDI ports available to your music apps.", AutoSize = true, Margin = new(0, 2, 0, 18) }, 0, 1);

        var toolbar = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Margin = new(0, 0, 0, 12) };
        direction.Items.AddRange(["All directions", "Input", "Output"]);
        direction.SelectedIndex = 0;
        var refresh = new Button { Text = "Refresh", AutoSize = true };
        var export = new Button { Text = "Export JSON…", AutoSize = true };
        toolbar.Controls.AddRange([search, direction, refresh, export, automatic]);
        layout.Controls.Add(toolbar, 0, 2);
        layout.Controls.Add(summary, 0, 3);

        AddColumn("Direction", "Direction", 65);
        AddColumn("Name", "Port name", 200);
        AddColumn("PortId", "Port ID", 50);
        AddColumn("Technology", "Type", 120);
        AddColumn("ManufacturerId", "Manufacturer ID", 90);
        AddColumn("ProductId", "Product ID", 70);
        AddColumn("DriverVersion", "Driver", 55);
        grid.Columns["ManufacturerId"]!.DefaultCellStyle.Format = "X4";
        grid.Columns["ProductId"]!.DefaultCellStyle.Format = "X4";
        layout.Controls.Add(grid, 0, 4);
        layout.Controls.Add(status, 0, 5);
        Controls.Add(layout);

        search.TextChanged += (_, _) => RenderPorts();
        direction.SelectedIndexChanged += (_, _) => RenderPorts();
        refresh.Click += async (_, _) => await RefreshPorts();
        export.Click += (_, _) => ExportJson();
        automatic.CheckedChanged += (_, _) => timer.Enabled = automatic.Checked;
        timer.Tick += async (_, _) => await RefreshPorts();
        Shown += async (_, _) => { await RefreshPorts(); timer.Enabled = automatic.Checked; };
    }

    private void AddColumn(string property, string title, float weight) =>
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = property, DataPropertyName = property, HeaderText = title,
            FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable
        });

    private async Task RefreshPorts()
    {
        if (scanning) return;
        scanning = true;
        try
        {
            var next = await Task.Run(MidiScanner.Scan);
            if (IsDisposed) return;
            scannedAt = DateTimeOffset.Now;
            if (!snapshot.Ports.SequenceEqual(next.Ports))
            {
                snapshot = next;
                RenderPorts();
            }
            else snapshot = next;
            status.Text = next.Warnings.Length > 0
                ? string.Join(" ", next.Warnings)
                : next.Ports.Length == 0
                    ? "No MIDI ports found. Connect a controller, turn it on, and install its driver if required."
                    : $"Updated {DateTime.Now:T} · Ports are listed separately by direction. Select rows and press Ctrl+C to copy.";
            UpdateSummary();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) status.Text = $"Could not scan MIDI ports: {ex.Message}";
        }
        finally { scanning = false; }
    }

    private void RenderPorts()
    {
        var query = search.Text.Trim();
        grid.DataSource = snapshot.Ports.Where(port =>
            (direction.SelectedIndex == 0 || port.Direction == (string?)direction.SelectedItem) &&
            (port.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             port.Technology.Contains(query, StringComparison.OrdinalIgnoreCase))).ToArray();
        UpdateSummary();
    }

    private void UpdateSummary() => summary.Text =
        $"{snapshot.Ports.Count(p => p.Direction == "Input")} input ports   ·   " +
        $"{snapshot.Ports.Count(p => p.Direction == "Output")} output ports   ·   {grid.RowCount} shown";

    private void ExportJson()
    {
        using var dialog = new SaveFileDialog { Filter = "JSON files (*.json)|*.json", FileName = "midi-ports.json", DefaultExt = "json" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(new
            {
                ScannedAt = scannedAt, Backend = "Windows Multimedia (WinMM)",
                Ports = snapshot.Ports, Warnings = snapshot.Warnings
            }, new JsonSerializerOptions { WriteIndented = true }));
            status.Text = $"Exported all {snapshot.Ports.Length} ports to {dialog.FileName}";
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }
}
