using System.Runtime.InteropServices;

namespace MidiList;

public sealed record MidiPort(uint PortId, string Direction, string Name,
    ushort ManufacturerId, ushort ProductId, string DriverVersion, string Technology);

public sealed record ScanResult(MidiPort[] Ports, string[] Warnings);

public static class MidiScanner
{
    public static ScanResult Scan()
    {
        List<MidiPort> ports = [];
        List<string> warnings = [];
        for (uint id = 0, count = Native.midiInGetNumDevs(); id < count; id++)
        {
            uint result = Native.midiInGetDevCapsW((nuint)id, out var caps,
                (uint)Marshal.SizeOf<Native.InputCaps>());
            if (result != 0)
            {
                warnings.Add($"Input port {id}: Windows MIDI error {result}. Try refreshing.");
                continue;
            }
            ports.Add(new(id, "Input", caps.Name, caps.Manufacturer, caps.Product,
                FormatVersion(caps.DriverVersion), "MIDI input"));
        }
        for (uint id = 0, count = Native.midiOutGetNumDevs(); id < count; id++)
        {
            uint result = Native.midiOutGetDevCapsW((nuint)id, out var caps,
                (uint)Marshal.SizeOf<Native.OutputCaps>());
            if (result != 0)
            {
                warnings.Add($"Output port {id}: Windows MIDI error {result}. Try refreshing.");
                continue;
            }
            ports.Add(new(id, "Output", caps.Name, caps.Manufacturer, caps.Product,
                FormatVersion(caps.DriverVersion), FormatTechnology(caps.Technology)));
        }
        return new(ports.ToArray(), warnings.ToArray());
    }

    internal static string FormatVersion(uint version) =>
        $"{(version >> 8) & 0xff}.{version & 0xff}";

    internal static string FormatTechnology(ushort technology) => technology switch
    {
        1 => "Hardware port",
        2 => "Synthesizer",
        3 => "Square-wave synthesizer",
        4 => "FM synthesizer",
        5 => "MIDI mapper",
        6 => "Wavetable synthesizer",
        7 => "Software synthesizer",
        _ => $"Unknown ({technology})"
    };

    internal static class Native
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
        internal struct InputCaps
        {
            public ushort Manufacturer;
            public ushort Product;
            public uint DriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string Name;
            public uint Support;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
        internal struct OutputCaps
        {
            public ushort Manufacturer;
            public ushort Product;
            public uint DriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string Name;
            public ushort Technology;
            public ushort Voices;
            public ushort Notes;
            public ushort ChannelMask;
            public uint Support;
        }

        [DllImport("winmm.dll", ExactSpelling = true)]
        internal static extern uint midiInGetNumDevs();
        [DllImport("winmm.dll", ExactSpelling = true)]
        internal static extern uint midiOutGetNumDevs();
        [DllImport("winmm.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        internal static extern uint midiInGetDevCapsW(nuint deviceId, out InputCaps caps, uint size);
        [DllImport("winmm.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        internal static extern uint midiOutGetDevCapsW(nuint deviceId, out OutputCaps caps, uint size);
    }
}
