---
layout: default
title: Changelog
---

# Changelog

All notable changes to TinyView are documented in this file.

## v1.6.1 - 2026-12-01

### User-Visible Changes

- Open an image passed on the command line
- Updated README

### Dependency Updates

- Bumped Magick.NET-Q16-AnyCPU from 15.1.0 to 15.1.1

## v1.6.0 - 2026-11-20

### User-Visible Changes

- Added histogram window (View > Histogram, `H`)
  - draggable black/white points
  - log/linear count axis
  - palette strip with current mapping
  - synced to region selection
  - NaN and Infinity pixel counts
- Added highlighting of NaN and Infinity pixels in magenta (View > Highlight Non-finite Values, `N`)
- Fixed non-finite pixels breaking auto-scaling
- Fixed selection border misaligned with image pixels at non-100% display scaling
- Fixed "drop allowed" cursor shown when dragging non-file data onto the window
- Updated README

### Internal Changes

- Introduced `ValueRange` for min/max value pairs
- Aligned `DropBehavior` with `TinyIcon`
- Added more tests

### Dependency Updates

- Bumped Magick.NET-Q16-AnyCPU from 15.0.0 to 15.1.0
- Bumped Microsoft.NET.Test.Sdk from 18.11.0 to 18.12.0
- Bumped TinyEXR.NET from 1.2.0 to 1.3.0

## v1.5.1 - 2026-11-01

### User-Visible Changes

- Nothing, maintenance release only

### Internal Changes

- Ported TinyEXR.NET to v3 API
- Removed `RuntimeIdentifier` from project files
- Migrated legacy NUnit calls to new style

### Dependency Updates

- Bumped Magick.NET-Q16-AnyCPU from 14.16.0 to 15.0.0
- Bumped Microsoft.NET.Test.Sdk from 18.8.1 to 18.11.0
- Bumped Microsoft.Xaml.Behaviors.Wpf from 1.1.142 to 1.1.161
- Bumped NUnit from 4.6.1 to 5.0.0
- Bumped NUnit3TestAdapter from 6.2.0 to 6.3.1
- Bumped TinyEXR.NET from 1.1.0 to 1.2.0

## v1.5.0 - 2026-08-01

### User-Visible Changes

- Added export of the visible colorized image to PNG
- Added reset of panning with a right mouse button click
- Optimized PNG and TIFF image loaders
- Optimized internal image data handling for better performance
- Fixed detection of supported PNG files
- Fixed About dialog showing up in the taskbar
- Hardened TIFF loader against invalid header values
- Updated application icon created with [TinyIcon](https://github.com/pzychotic/TinyIcon)
- Updated README

### Internal Changes

- Refactored settings to align more with `TinyIcon`
- Extracted pixel coordinate conversion into a helper
- Added `AutomationProperties` to buttons
- Fixed `CloseOnCommand` proxy never raising `CanExecuteChanged`
- Various code quality cleanups
- Restructured tests
- Added more tests

### Dependency Updates

- Bumped Magick.NET-Q16-AnyCPU from 14.14.0 to 14.16.0
- Bumped Microsoft.NET.Test.Sdk from 18.6.0 to 18.8.1
- Bumped TinyEXR.NET from 1.0.0 to 1.1.0

## v1.4.0 - 2026-06-14

### User-Visible Changes

- Added support for EXR files through TinyEXR.NET
- Optimized DDS and TIFF image loaders
- Fixed window might be off-screen on startup
- Fixed display and precision issues with extreme image values
- Updated README

### Internal Changes

- Modernize C# code
- Changed badges from shields.io to badgen.net
- Added more tests

### Dependency Updates

- Added TinyEXR.NET 1.0.0
- Bumped Magick.NET-Q16-AnyCPU from 14.12.0 to 14.14.0
- Bumped Microsoft.NET.Test.Sdk from 18.4.0 to 18.6.0
- Bumped NUnit from 4.5.1 to 4.6.1

## v1.3.0 - 2026-04-25

### User-Visible Changes

- Added dynamic range scaling based on a rectangular selection
- Added inputs to manually define the display min/max values
- Changed panning from left to right mouse button
- Changed keyboard zoom commands to anchor at the image center
- Updated README

### Internal Changes

- Removed unintended stretch property from button icon
- Added a badge with link to the latest release
- Added more tests

### Dependency Updates

- Bumped Magick.NET-Q16-AnyCPU from 14.11.1 to 14.12.0
- Bumped Microsoft.NET.Test.Sdk from 18.3.0 to 18.4.0

## v1.2.0 - 2026-03-28

### User-Visible Changes

- Added buttons and menu items to flip the image
- Allow panning outside the visible area
- Use cursor position as anchor for the zoom
- Crisper icons
- Updated README

### Internal Changes

- Refactored pan and zoom behaviors for clearer separation
- Created a GitHub Pages website
- Excluded `Docs` and `Scripts` from CI builds
- Added more tests

### Dependency Updates

- Bumped CommunityToolkit.Mvvm from 8.4.0 to 8.4.2
- Bumped Magick.NET-Q16-AnyCPU from 14.10.3 to 14.11.1
- Bumped Microsoft.Xaml.Behaviors.Wpf from 1.1.141 to 1.1.142
- Bumped NUnit from 4.5.0 to 4.5.1
- Bumped NUnit3TestAdapter from 6.1.0 to 6.2.0

## v1.1.0 - 2026-02-27

### User-Visible Changes

- Added support for TIFF files through LibTiff.Net
- Show a wait cursor while loading an image
- Disabled zoom and palette selection when no image is loaded
- Updated README

### Internal Changes

- Refactored project to use CommunityToolkit.Mvvm library
- Refactored project to use Microsoft.Xaml.Behaviors.Wpf library
- Refactored image loaders for better performance
- Added more tests

### Dependency Updates

- Added BitMiracle.LibTiff.NET 2.4.660
- Added CommunityToolkit.Mvvm 8.4.0
- Added Microsoft.Xaml.Behaviors.Wpf 1.1.141
- Bumped Magick.NET-Q16-AnyCPU from 14.10.2 to 14.10.3
- Bumped Microsoft.NET.Test.Sdk from 18.0.1 to 18.3.0
- Bumped NUnit from 4.4.0 to 4.5.0

## v1.0.0 - 2026-02-13

First official release.

---

[← Back to Home](./) · [Screenshots](Screenshots) · [GitHub Repository](https://github.com/pzychotic/TinyView) · [Releases](https://github.com/pzychotic/TinyView/releases)
