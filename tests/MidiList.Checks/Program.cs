using System.Runtime.InteropServices;
using System.Text.Json;
using MidiList;

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
    Console.WriteLine($"PASS: {message}");
}

Check(Marshal.SizeOf<MidiScanner.Native.InputCaps>() == 76, "WinMM input structure is 76 bytes");
Check(Marshal.SizeOf<MidiScanner.Native.OutputCaps>() == 84, "WinMM output structure is 84 bytes");
Check(Marshal.OffsetOf<MidiScanner.Native.OutputCaps>("Support").ToInt32() == 80,
    "WinMM output support flags have the native offset");
Check(MidiScanner.FormatVersion(0x0102) == "1.2", "Driver version decodes major and minor bytes");
Check(MidiScanner.FormatTechnology(7) == "Software synthesizer", "Software synth is identified");
Check(MidiScanner.FormatTechnology(99) == "Unknown (99)", "Unknown technology is retained");

var scan = MidiScanner.Scan();
Check(scan.Warnings.Length == 0, "Native MIDI enumeration completed without warnings");
Check(scan.Ports.All(p => p.Name is not null && p.Direction is "Input" or "Output"),
    "Native ports have names and valid directions");
Check(scan.Ports.Select(p => (p.Direction, p.PortId)).Distinct().Count() == scan.Ports.Length,
    "Duplicate names are preserved with distinct direction and port IDs");
var restored = JsonSerializer.Deserialize<ScanResult>(JsonSerializer.Serialize(scan))!;
Check(restored.Ports.SequenceEqual(scan.Ports), "JSON preserves all native port details");
Console.WriteLine(JsonSerializer.Serialize(scan, new JsonSerializerOptions { WriteIndented = true }));
