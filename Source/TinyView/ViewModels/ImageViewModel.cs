using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TinyView.Models;
using TinyView.Services;

namespace TinyView.ViewModels;

public partial class ImageViewModel : ObservableObject
{
    [ObservableProperty]
    private WriteableBitmap? _imageSource;

    /// <summary>
    /// Notifier that view-layer behaviors subscribe to in order to reset
    /// viewport state (cancel panning, re-center content, etc.).
    /// </summary>
    public ViewportResetNotifier PanResetNotifier { get; } = new();

    /// <summary>
    /// Whether the region-select tool is currently active (toggle button state).
    /// </summary>
    [ObservableProperty]
    private bool _isRegionSelectActive;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasImage))]
    [NotifyPropertyChangedFor(nameof(ImageSizeText))]
    [NotifyPropertyChangedFor(nameof(ImageMinMaxText))]
    [NotifyPropertyChangedFor(nameof(ImageFormatText))]
    private IRawImageDataProvider? _rawData;

    public string WindowTitle => Filename.Length > 0 ? $"TinyView - {Filename}" : "TinyView";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowTitle))]
    private string _filename = string.Empty;

    public ZoomState Zoom { get; } = new ZoomState();

    // Status text shown in the status bar (pixel position and value)
    [ObservableProperty]
    private string _valueText = "0,0: undefined";

    public bool HasImage => RawData != null;
    public string ImageSizeText => RawData != null ? $"{RawData.Width}x{RawData.Height}" : "0x0";
    public string ImageMinMaxText => (RawData?.Range ?? default).ToString();
    public string ImageFormatText => RawData?.DataFormat ?? "undefined";

    // Display range for normalization (editable by the user via toolbar). Kept as two
    // properties because the view binds and edits each bound independently.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayRange))]
    [NotifyCanExecuteChangedFor(nameof(ResetMinMaxCommand))]
    private double _displayMin;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayRange))]
    [NotifyCanExecuteChangedFor(nameof(ResetMinMaxCommand))]
    private double _displayMax;

    /// <summary>
    /// <see cref="DisplayMin"/> and <see cref="DisplayMax"/> as a single value.
    /// Use <see cref="SetDisplayRange"/> to change both at once.
    /// </summary>
    public ValueRange DisplayRange => new(DisplayMin, DisplayMax);

    private bool _suppressDisplayRangeUpdates;

    /// <summary>
    /// Sets both <see cref="DisplayMin"/> and <see cref="DisplayMax"/> in a
    /// single batch, re-normalizing and re-rendering only once.
    /// </summary>
    private void SetDisplayRange(ValueRange range)
    {
        _suppressDisplayRangeUpdates = true;
        (DisplayMin, DisplayMax) = range;
        _suppressDisplayRangeUpdates = false;
        ApplyDisplayRange();
        ResetMinMaxCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Sets <see cref="DisplayMin"/> and <see cref="DisplayMax"/> to the
    /// original min/max of the current image without triggering re-normalization.
    /// Called once when a new image is loaded.
    /// </summary>
    private void InitializeDisplayRange()
    {
        _suppressDisplayRangeUpdates = true;
        (DisplayMin, DisplayMax) = RawData?.Range ?? default;
        _suppressDisplayRangeUpdates = false;
    }

    private bool CanResetMinMax() => HasImage && DisplayRange != RawData!.Range;

    /// <summary>
    /// Resets <see cref="DisplayMin"/> and <see cref="DisplayMax"/> to the
    /// original values computed from the loaded image data.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetMinMax))]
    private void ResetMinMax() => SetDisplayRange(RawData!.Range);

    /// <summary>
    /// Re-normalizes the raw data with the current display range and re-applies the palette.
    /// </summary>
    private void ApplyDisplayRange()
    {
        if (RawData == null)
            return;

        RawData.RegenerateIndexedData(DisplayRange);
        ApplyPalette();
    }

    /// <summary>
    /// Whether the histogram tool window is shown (View > Histogram menu item).
    /// </summary>
    [ObservableProperty]
    private bool _isHistogramVisible;

    /// <summary>
    /// Whether the histogram uses a logarithmic count axis.
    /// </summary>
    [ObservableProperty]
    private bool _isHistogramLogScale = true;

    /// <summary>
    /// Pixel-value distribution of the current image. Computed lazily, only while the
    /// histogram window is visible, and reset whenever a new image is loaded.
    /// </summary>
    [ObservableProperty]
    private Histogram? _histogram;

    [RelayCommand]
    private void ToggleHistogram() => IsHistogramVisible = !IsHistogramVisible;

    partial void OnIsHistogramVisibleChanged(bool value)
    {
        if (value)
        {
            EnsureHistogram();
            _dialogService.ShowHistogram(this, () => IsHistogramVisible = false);
        }
        else
        {
            _dialogService.HideHistogram();
        }
    }

    private void EnsureHistogram()
    {
        if (Histogram == null && RawData != null)
            Histogram = RawData.ComputeHistogram(Models.Histogram.DefaultBinCount);
    }

    /// <summary>
    /// Whether NaN and ±Infinity pixels are highlighted (View menu item, persisted).
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NonFiniteOverlay))]
    private bool _isNonFiniteHighlightVisible = true;

    // Overlay bitmap for the current image, or null when it has no non-finite pixels.
    // Built once per image: the mask does not depend on display range or palette.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NonFiniteOverlay))]
    private WriteableBitmap? _nonFiniteOverlayBitmap;

    /// <summary>
    /// Transparent overlay marking non-finite pixels, drawn above <see cref="ImageSource"/>.
    /// Null when the highlight is switched off or the image has no non-finite pixels.
    /// </summary>
    public WriteableBitmap? NonFiniteOverlay => IsNonFiniteHighlightVisible ? NonFiniteOverlayBitmap : null;

    [RelayCommand]
    private void ToggleNonFiniteHighlight() => IsNonFiniteHighlightVisible = !IsNonFiniteHighlightVisible;

    private static WriteableBitmap? CreateNonFiniteOverlay(IRawImageDataProvider rawData)
    {
        if (rawData.NonFiniteMask is not { } mask)
            return null;

        var bitmap = new WriteableBitmap(rawData.Width, rawData.Height, 96, 96, PixelFormats.Indexed8, OverlayPalette.Palette);
        bitmap.WritePixels(new Int32Rect(0, 0, rawData.Width, rawData.Height), mask, rawData.Width, 0);
        return bitmap;
    }

    private bool CanToggleRegionSelect() => HasImage;

    [RelayCommand(CanExecute = nameof(CanToggleRegionSelect))]
    private void ToggleRegionSelect()
    {
        IsRegionSelectActive = !IsRegionSelectActive;
    }

    // Flip state (toggled via toolbar/menu, applied via LayoutTransform)
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FlipScaleX))]
    private bool _isFlippedHorizontally;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FlipScaleY))]
    private bool _isFlippedVertically;

    public double FlipScaleX => IsFlippedHorizontally ? -1.0 : 1.0;
    public double FlipScaleY => IsFlippedVertically ? -1.0 : 1.0;

    // Selected color palette from the UI (nullable because initially none may be selected)
    [ObservableProperty]
    private ColorPalettes.PaletteEntry _selectedPalette;

    // expose palettes to the view
    public IReadOnlyList<ColorPalettes.PaletteEntry> Palettes => ColorPalettes.Palettes;

    /// <summary>
    /// Name of the currently selected palette, used to persist the user's choice.
    /// </summary>
    public string? SelectedPaletteName => SelectedPalette.Name;

    /// <summary>
    /// Restores the selected palette by name (e.g. from saved user settings).
    /// Unknown or empty names leave the current selection unchanged.
    /// </summary>
    public void RestorePalette(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return;

        var match = ColorPalettes.Palettes.FirstOrDefault(p => p.Name == name);
        if (!string.IsNullOrEmpty(match.Name))
            SelectedPalette = match;
    }

    // image loader services (instance-based)
    private readonly IReadOnlyList<IImageLoader> _imageLoaders;

    private readonly IDialogService _dialogService;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OpenCommand))]
    [NotifyCanExecuteChangedFor(nameof(DropCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportCommand))]
    private bool _isBusy;

    public ImageViewModel(IDialogService? dialogService = null, IEnumerable<IImageLoader>? imageLoaders = null)
    {
        _dialogService = dialogService ?? new NullDialogService();

        // initialize image loader implementations (overridable for testing)
        _imageLoaders = imageLoaders?.ToArray()
            ?? [new MagickImageLoader(), new PfimImageLoader(), new TiffImageLoader(), new TinyExrImageLoader()];

        Zoom.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(ZoomState.CanZoomIn) or nameof(ZoomState.CanZoomOut))
            {
                ZoomInCommand.NotifyCanExecuteChanged();
                ZoomOutCommand.NotifyCanExecuteChanged();
            }
        };

        // set initial palette to first available entry
        if (ColorPalettes.Palettes.Count > 0)
        {
            SelectedPalette = ColorPalettes.Palettes[0];
        }
    }

    partial void OnRawDataChanged(IRawImageDataProvider? value)
    {
        if (value == null)
            return;

        Zoom.Reset();
        IsFlippedHorizontally = false;
        IsFlippedVertically = false;
        IsRegionSelectActive = false;
        PanResetNotifier.RequestReset();
        Histogram = null;
        if (IsHistogramVisible)
            EnsureHistogram();
        InitializeDisplayRange();
        ApplyPalette();
        NonFiniteOverlayBitmap = CreateNonFiniteOverlay(value);
        ZoomInCommand.NotifyCanExecuteChanged();
        ZoomOutCommand.NotifyCanExecuteChanged();
        ZoomResetCommand.NotifyCanExecuteChanged();
        ResetMinMaxCommand.NotifyCanExecuteChanged();
        ToggleRegionSelectCommand.NotifyCanExecuteChanged();
        ExportCommand.NotifyCanExecuteChanged();
    }

    partial void OnDisplayMinChanged(double value)
    {
        if (!_suppressDisplayRangeUpdates)
            ApplyDisplayRange();
    }

    partial void OnDisplayMaxChanged(double value)
    {
        if (!_suppressDisplayRangeUpdates)
            ApplyDisplayRange();
    }

    partial void OnSelectedPaletteChanged(ColorPalettes.PaletteEntry value) => ApplyPalette();

    private bool CanExecuteWhenNotBusy() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanExecuteWhenNotBusy))]
    private async Task OpenAsync()
    {
        var path = _dialogService.ShowOpenFileDialog(BuildOpenFileFilter());
        if (path != null)
            await LoadImageAsync(path);
    }

    /// <summary>
    /// Loads the image at <paramref name="path"/>, e.g. one passed on the command line.
    /// Errors are reported through the dialog service.
    /// </summary>
    public Task LoadFileAsync(string path) => LoadImageAsync(path);

    /// <summary>
    /// Builds the open-dialog filter from the registered image loaders, so
    /// supported formats are defined in exactly one place (the loaders).
    /// </summary>
    private string BuildOpenFileFilter()
    {
        static string Pattern(IEnumerable<string> extensions) => string.Join(";", extensions.Select(e => $"*{e}"));

        string allPattern = Pattern(_imageLoaders.SelectMany(l => l.Extensions).Order());
        var perLoader = _imageLoaders
            .OrderBy(l => l.Description)
            .Select(l => $"{l.Description} ({Pattern(l.Extensions)})|{Pattern(l.Extensions)}");

        return $"Image Files ({allPattern})|{allPattern}|{string.Join("|", perLoader)}|All Files (*.*)|*.*";
    }

    private bool CanExport() => HasImage && !IsBusy;

    /// <summary>
    /// Exports the currently displayed (colorized) image to disk exactly as
    /// it is rendered, i.e. the palette-mapped <see cref="ImageSource"/> bitmap.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExport))]
    private async Task ExportAsync()
    {
        if (ImageSource == null)
            return;

        const string filter = "PNG Files (*.png)|*.png";
        string defaultFileName = Path.ChangeExtension(string.IsNullOrEmpty(Filename) ? "export" : Filename, ".png");

        var path = _dialogService.ShowSaveFileDialog(filter, defaultFileName);
        if (path == null)
            return;

        // Snapshot the bitmap as a frozen (thread-safe) copy so the encode/write
        // can happen off the UI thread without touching the live ImageSource.
        var snapshot = new WriteableBitmap(ImageSource);
        snapshot.Freeze();

        IsBusy = true;
        try
        {
            await Task.Run(() =>
            {
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(snapshot));

                using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
                encoder.Save(stream);
            });
        }
        catch (Exception ex)
        {
            _dialogService.ShowError("Error", $"Error exporting image:\n{ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void About() => _dialogService.ShowAbout();

    [RelayCommand(CanExecute = nameof(CanExecuteWhenNotBusy))]
    private async Task DropAsync(string[]? files)
    {
        // only support one file right now
        if (files?.Length > 0)
            await LoadImageAsync(files[0]);
    }

    [RelayCommand]
    private void Exit() => _dialogService.RequestShutdown();

    private bool CanZoomIn() => HasImage && Zoom.CanZoomIn;
    private bool CanZoomOut() => HasImage && Zoom.CanZoomOut;
    private bool CanZoomReset() => HasImage;

    [RelayCommand(CanExecute = nameof(CanZoomIn))]
    private void ZoomIn() => Zoom.ZoomIn();

    [RelayCommand(CanExecute = nameof(CanZoomOut))]
    private void ZoomOut() => Zoom.ZoomOut();

    [RelayCommand(CanExecute = nameof(CanZoomReset))]
    private void ZoomReset() => Zoom.Reset();

    [RelayCommand]
    private void Hover(PixelPosition p)
    {
        if (RawData != null)
        {
            int x = p.X;
            int y = p.Y;
            if (x < 0 || y < 0 || x >= RawData.Width || y >= RawData.Height)
            {
                ValueText = "0,0: undefined";
                return;
            }

            string value = RawData.GetValueString(x, y);
            ValueText = $"{x},{y}: {value}";
        }
    }

    [RelayCommand]
    private void LeaveHover() => ValueText = "0,0: undefined";

    /// <summary>
    /// Computes the min/max raw pixel values within the selected region
    /// and applies them as the new display range.
    /// </summary>
    [RelayCommand]
    private void ApplyRegionMinMax(PixelRect rect)
    {
        if (RawData == null || rect.Width <= 0 || rect.Height <= 0)
            return;

        SetDisplayRange(RawData.GetRegionRange(rect.X, rect.Y, rect.Width, rect.Height));
    }

    private async Task LoadImageAsync(string path)
    {
        IsBusy = true;
        try
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            // pick a loader by asking each registered loader if it can handle the extension
            foreach (var loader in _imageLoaders)
            {
                if (loader.CanLoad(ext))
                {
                    RawData = await loader.LoadImageAsync(path);
                    break;
                }
            }

            if (RawData == null)
                throw new NotSupportedException($"Unsupported image format: {ext}");

            Filename = Path.GetFileName(path);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError("Error", $"Error loading image:\n{ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Palette the current ImageSource bitmap was created with; a WriteableBitmap's
    // palette is immutable, so a palette change forces a new bitmap.
    private BitmapPalette? _appliedPalette;

    /// <summary>
    /// Apply the currently-selected palette to the current RawData.
    /// Reuses the existing bitmap when size and palette are unchanged (e.g. while
    /// dragging the display-range controls) to avoid re-allocating a full-size
    /// bitmap on every change.
    /// </summary>
    private void ApplyPalette()
    {
        if (RawData == null)
            return;

        var bitmap = ImageSource;
        if (bitmap == null
            || bitmap.PixelWidth != RawData.Width
            || bitmap.PixelHeight != RawData.Height
            || _appliedPalette != SelectedPalette.Palette)
        {
            bitmap = new WriteableBitmap(RawData.Width, RawData.Height, 96, 96, PixelFormats.Indexed8, SelectedPalette.Palette);
            _appliedPalette = SelectedPalette.Palette;
        }

        bitmap.WritePixels(new Int32Rect(0, 0, RawData.Width, RawData.Height), RawData.IndexedData, RawData.Width, 0);
        ImageSource = bitmap;
    }

    private sealed class NullDialogService : IDialogService
    {
        public string? ShowOpenFileDialog(string filter) => null;
        public string? ShowSaveFileDialog(string filter, string defaultFileName) => null;
        public void ShowError(string title, string message) { }
        public void ShowAbout() { }
        public void ShowHistogram(object dataContext, Action closeRequested) { }
        public void HideHistogram() { }
        public void RequestShutdown() { }
    }
}
