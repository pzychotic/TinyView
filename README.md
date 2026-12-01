# TinyView

[![GitHub License](https://badgen.net/github/license/pzychotic/TinyView)](https://github.com/pzychotic/TinyView/blob/main/LICENSE)
[![GitHub Release](https://badgen.net/github/release/pzychotic/TinyView/stable)](https://github.com/pzychotic/TinyView/releases/latest)
[![CI](https://github.com/pzychotic/TinyView/actions/workflows/ci.yml/badge.svg)](https://github.com/pzychotic/TinyView/actions/workflows/ci.yml)

A specialized viewer for 16/32-bit single channel images.

- **DDS:** R16F, R32F
- **EXR:** 16/32-bit float and uint
- **PNG:** 16-bit grayscale
- **TIFF:** 16/32-bit uint and float

If you ever found yourself wondering why your images only show up in black or white in other image viewers, you've come to the right place.

The pixel value range of the image, from minimum to maximum, will be scaled to the 0-255 range for screen display.
This allows data encoded in images (e.g. heightmaps) or scientific and medical images to be visualized, which normal image viewers usually can't display.
In addition to the grayscale display, there are different color maps available that also work for common types of color blindness.
Hovering over an area will display the raw pixel value under the cursor in the status bar.

![Screenshots](Docs/Screenshots.png)

## Features

- Open files by drag & drop
- Open a file from the command line: `TinyView.exe [image]`
- Zoom using keyboard shortcuts and mouse wheel
- Pan around by holding the right mouse button, right click to reset
- Flip the image horizontally and vertically
- Automatic dynamic range scaling adjusts pixel values for screen display
- Dynamic range scaling based on a rectangular selection
- Manually define the display min/max range
- Histogram window showing the pixel value distribution, with draggable black/white points
- Multiple color maps, including colorblind-friendly palettes
- Highlighting of NaN and ±Infinity pixels in a distinct color
- Pixel inspection shows raw pixel values in the status bar on mouse over
- Export of the visible colorized image to PNG

For more details, see the [Changelog](Docs/Changelog.md).

## Build
### From the command line

Prerequisites:
- .NET SDK 10.0 - install from https://dotnet.microsoft.com/

Build and run:
1. Build:
   ```
   dotnet build
   ```
2. Test (optional):
   ```
   dotnet test
   ```
3. Run:
   ```
   dotnet run --project Source\TinyView\TinyView.csproj
   ```

### From Visual Studio 2026

Prerequisites:
- .Net Desktop development workload
- .Net 10.0 Runtime
- .Net SDK

Just open ```TinyView.slnx``` build and run.

## Dependencies

- [Pfim](https://github.com/nickbabcock/Pfim) for DDS file loading
- [TinyEXR.Net](https://github.com/ksgfk/TinyEXR.NET) for EXR file loading
- [Magick.Net](https://github.com/dlemstra/Magick.NET) for PNG file loading
- [LibTiff.Net](https://github.com/BitMiracle/libtiff.net) for TIFF file loading
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
- [Microsoft.Xaml.Behaviors.Wpf](https://github.com/microsoft/XamlBehaviorsWpf)

## References

- AppIcon created with [TinyIcon](https://github.com/pzychotic/TinyIcon)
- ColorMaps created from [viridisLite](https://github.com/sjmgarnier/viridisLite)
- Icons created from [Fluent System Icons](https://github.com/microsoft/fluentui-system-icons)
