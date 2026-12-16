# Troubleshooting

## My controller is missing

1. Connect the controller, turn it on, and check its USB connection.
2. Click **Refresh**, or enable **Auto refresh** and wait for the next scan.
3. Clear the search field and choose **All directions**.
4. Check whether Windows recognizes the device and whether its manufacturer requires a MIDI driver.
5. Check whether another MIDI app can see the port. If you have just installed a driver, follow the manufacturer's restart instructions.

MIDI List shows ports exposed through Windows Multimedia (WinMM). A device that appears in Windows as a USB device does not necessarily expose a WinMM MIDI port. Endpoints available only through another MIDI API are outside this version's detection scope.

## A controller appears more than once

Input and output are listed separately. Some controllers also expose multiple MIDI ports for different functions. Matching names are intentionally preserved rather than merged.

## I see Microsoft GS Wavetable Synth or a virtual device

Software synthesizers and virtual MIDI ports can be exposed by the same API as physical hardware. Use the Type column to inspect output technology or filter to Input to focus on incoming ports. Type is the driver's reported classification, not a guarantee of physical hardware.

## A name is shortened or an ID changed

WinMM names have a 31-character limit. Port IDs are indexes and can change when devices connect or disconnect. Manufacturer and product IDs are WinMM values, not USB identifiers.

## The list works but my music app cannot use the port

Detection does not open the port or test message delivery. Check the music app's MIDI configuration, driver, and port-sharing behavior. MIDI List itself only enumerates capabilities.

## Export failed

Choose a writable folder and check available disk space. The export contains the last completed full scan, including ports hidden by the current filters. A failed scan leaves the previous successful snapshot available.

## Reporting a problem

Open a [bug report](https://github.com/azenkwed/midi-list/issues/new?template=bug_report.yml) with your Windows version, controller, driver, expected ports, and any visible error. Review exported device names before posting JSON publicly.
