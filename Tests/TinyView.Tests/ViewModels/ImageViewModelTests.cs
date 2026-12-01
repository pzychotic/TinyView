using System.Windows.Media.Imaging;
using TinyView.Models;
using TinyView.Services;
using TinyView.ViewModels;

namespace TinyView.Tests.ViewModels;

[TestFixture]
public class ImageViewModelTests
{
    [Test]
    public void ZoomCommands_UpdateZoomFactor()
    {
        var vm = new ImageViewModel();
        vm.RawData = new RawImageData<int>(1, 1, new int[1], "INT_FMT");
        vm.Zoom.Factor = 1.0;

        vm.ZoomInCommand.Execute(null);
        Assert.That(vm.Zoom.Factor, Is.EqualTo(2.0));

        vm.ZoomOutCommand.Execute(null);
        vm.ZoomOutCommand.Execute(null);
        Assert.That(vm.Zoom.Factor, Is.EqualTo(0.5));

        vm.Zoom.Factor = 4.0;
        vm.ZoomResetCommand.Execute(null);
        Assert.That(vm.Zoom.Factor, Is.EqualTo(1.0));
    }

    [Test]
    public void HoverCommand_SetsValueText_ForInRangeAndOutOfRange()
    {
        int width = 2, height = 2;
        var data = new int[width * height];
        data[0 * width + 0] = 0;
        data[0 * width + 1] = 255;
        data[1 * width + 0] = 128;
        data[1 * width + 1] = 64;

        var provider = new RawImageData<int>(width, height, data, "INT_FMT");
        var vm = new ImageViewModel();
        vm.RawData = provider;

        // in-range
        vm.HoverCommand.Execute(new PixelPosition(1, 0));
        Assert.That(vm.ValueText, Is.EqualTo("1,0: 255"));

        // out-of-range should set undefined
        vm.HoverCommand.Execute(new PixelPosition(5, 5));
        Assert.That(vm.ValueText, Is.EqualTo("0,0: undefined"));
    }

    [Test]
    public void LeaveHoverCommand_ResetsValueText()
    {
        var vm = new ImageViewModel();
        vm.ValueText = "10,10: 123";
        vm.LeaveHoverCommand.Execute(null);
        Assert.That(vm.ValueText, Is.EqualTo("0,0: undefined"));
    }

    [Test]
    public void ApplyPalette_SetsImageSource_FromRawDataIndexedBytes()
    {
        int width = 2, height = 2;
        var data = new int[width * height];
        data[0 * width + 0] = 0;
        data[0 * width + 1] = 255;
        data[1 * width + 0] = 128;
        data[1 * width + 1] = 64;

        var provider = new RawImageData<int>(width, height, data, "INT_FMT");

        var vm = new ImageViewModel();
        vm.RawData = provider;

        // ensure a palette is selected (constructor picks first if available)
        vm.SelectedPalette = vm.Palettes[1];

        // ApplyPalette should have been called by SelectedPalette setter
        Assert.That(vm.ImageSource, Is.Not.Null);
        Assert.That(vm.ImageSource!.PixelWidth, Is.EqualTo(width));
        Assert.That(vm.ImageSource.PixelHeight, Is.EqualTo(height));

        var buffer = new byte[width * height];
        vm.ImageSource.CopyPixels(buffer, width, 0);

        Assert.That(buffer, Is.EqualTo(provider.IndexedData));
    }

    [Test]
    public void RawData_Set_RaisesExpectedPropertyChangedEvents()
    {
        int width = 1, height = 1;
        var data = new int[width * height];
        data[0 * width + 0] = 7;
        var provider = new RawImageData<int>(width, height, data, "INT_FMT");

        var vm = new ImageViewModel();
        var seen = new List<string>();
        vm.PropertyChanged += (s, e) => seen.Add(e.PropertyName ?? string.Empty);

        vm.RawData = provider;

        // RawData setter notifies these properties
        Assert.That(seen, Does.Contain("RawData"));
        Assert.That(seen, Does.Contain("ImageSizeText"));
        Assert.That(seen, Does.Contain("ImageMinMaxText"));
        Assert.That(seen, Does.Contain("ImageFormatText"));
    }

    [Test]
    public void HasImage_IsFalseByDefault_TrueAfterSettingRawData()
    {
        var vm = new ImageViewModel();
        Assert.That(vm.HasImage, Is.False);

        vm.RawData = new RawImageData<int>(1, 1, new int[1], "INT_FMT");
        Assert.That(vm.HasImage, Is.True);
    }

    [Test]
    public void Filename_SetUpdatesWindowTitle()
    {
        var vm = new ImageViewModel();
        Assert.That(vm.WindowTitle, Is.EqualTo("TinyView"));

        vm.Filename = "test.png";
        Assert.That(vm.WindowTitle, Is.EqualTo("TinyView - test.png"));
    }

    [Test]
    public void ImageSizeText_ReflectsRawData()
    {
        var vm = new ImageViewModel();
        Assert.That(vm.ImageSizeText, Is.EqualTo("0x0"));

        vm.RawData = new RawImageData<int>(4, 3, new int[12], "INT_FMT");
        Assert.That(vm.ImageSizeText, Is.EqualTo("4x3"));
    }

    [Test]
    public void ImageFormatText_ReflectsRawData()
    {
        var vm = new ImageViewModel();
        Assert.That(vm.ImageFormatText, Is.EqualTo("undefined"));

        vm.RawData = new RawImageData<int>(1, 1, new int[1], "MY_FMT");
        Assert.That(vm.ImageFormatText, Is.EqualTo("MY_FMT"));
    }

    [Test]
    public void PanResetNotifier_FiresWhenRawDataChanges()
    {
        var vm = new ImageViewModel();
        bool fired = false;
        vm.PanResetNotifier.ResetRequested += () => fired = true;

        vm.RawData = new RawImageData<int>(1, 1, new int[1], "INT_FMT");
        Assert.That(fired, Is.True);
    }

    [Test]
    public void ExitCommand_InvokesDialogServiceShutdown()
    {
        var svc = new SpyDialogService();
        var vm = new ImageViewModel(svc);
        vm.ExitCommand.Execute(null);
        Assert.That(svc.ShutdownRequested, Is.True);
    }

    [Test]
    public void AboutCommand_InvokesDialogServiceShowAbout()
    {
        var svc = new SpyDialogService();
        var vm = new ImageViewModel(svc);
        vm.AboutCommand.Execute(null);
        Assert.That(svc.AboutShown, Is.True);
    }

    [Test]
    public void IsBusy_DisablesOpenAndDropCommands()
    {
        var vm = new ImageViewModel();
        Assert.That(vm.OpenCommand.CanExecute(null), Is.True);
        Assert.That(vm.DropCommand.CanExecute(null), Is.True);

        vm.IsBusy = true;
        Assert.That(vm.OpenCommand.CanExecute(null), Is.False);
        Assert.That(vm.DropCommand.CanExecute(null), Is.False);
    }

    [Test]
    public void ZoomCommands_DisabledWhenNoImage()
    {
        var vm = new ImageViewModel();
        Assert.That(vm.ZoomInCommand.CanExecute(null), Is.False);
        Assert.That(vm.ZoomOutCommand.CanExecute(null), Is.False);
        Assert.That(vm.ZoomResetCommand.CanExecute(null), Is.False);
    }

    [Test]
    public void DisplayMinMax_InitializedFromRawData()
    {
        var data = new float[] { -5f, 0f, 10f, 20f };
        var provider = new RawImageData<float>(2, 2, data, "FLT_FMT");

        var vm = new ImageViewModel();
        vm.RawData = provider;

        Assert.That(vm.DisplayMin, Is.EqualTo(provider.Range.Min));
        Assert.That(vm.DisplayMax, Is.EqualTo(provider.Range.Max));
    }

    [Test]
    public void DisplayMinMax_RaisesPropertyChanged_WhenRawDataSet()
    {
        var data = new float[] { 1f, 2f, 3f, 4f };
        var provider = new RawImageData<float>(2, 2, data, "FLT_FMT");

        var vm = new ImageViewModel();
        var seen = new List<string>();
        vm.PropertyChanged += (_, e) => seen.Add(e.PropertyName ?? string.Empty);

        vm.RawData = provider;

        Assert.That(seen, Does.Contain("DisplayMin"));
        Assert.That(seen, Does.Contain("DisplayMax"));
    }

    [Test]
    public void DisplayMin_Change_RegeneratesIndexedDataAndImage()
    {
        var data = new float[] { 0f, 50f, 100f, 200f };
        var provider = new RawImageData<float>(2, 2, data, "FLT_FMT");

        var vm = new ImageViewModel();
        vm.RawData = provider;

        var originalIndexed = (byte[])provider.IndexedData.Clone();

        // changing DisplayMin should re-normalize
        vm.DisplayMin = 50f;

        Assert.That(provider.IndexedData, Is.Not.EqualTo(originalIndexed));
        Assert.That(vm.ImageSource, Is.Not.Null);
    }

    [Test]
    public void DisplayMax_Change_RegeneratesIndexedDataAndImage()
    {
        var data = new float[] { 0f, 50f, 100f, 200f };
        var provider = new RawImageData<float>(2, 2, data, "FLT_FMT");

        var vm = new ImageViewModel();
        vm.RawData = provider;

        var originalIndexed = (byte[])provider.IndexedData.Clone();

        vm.DisplayMax = 100f;

        Assert.That(provider.IndexedData, Is.Not.EqualTo(originalIndexed));
        Assert.That(vm.ImageSource, Is.Not.Null);
    }

    [Test]
    public void ResetMinMaxCommand_RevertsToOriginalValues()
    {
        var data = new float[] { 0f, 50f, 100f, 200f };
        var provider = new RawImageData<float>(2, 2, data, "FLT_FMT");

        var vm = new ImageViewModel();
        vm.RawData = provider;

        // change display range
        vm.DisplayMin = 25f;
        vm.DisplayMax = 150f;
        Assert.That(vm.ResetMinMaxCommand.CanExecute(null), Is.True);

        // reset
        vm.ResetMinMaxCommand.Execute(null);

        Assert.That(vm.DisplayMin, Is.EqualTo(provider.Range.Min));
        Assert.That(vm.DisplayMax, Is.EqualTo(provider.Range.Max));
        Assert.That(vm.ResetMinMaxCommand.CanExecute(null), Is.False);
    }

    [Test]
    public void ResetMinMaxCommand_DisabledWhenNoImage()
    {
        var vm = new ImageViewModel();
        Assert.That(vm.ResetMinMaxCommand.CanExecute(null), Is.False);
    }

    [Test]
    public void ResetMinMaxCommand_DisabledWhenValuesMatchOriginal()
    {
        var data = new float[] { 0f, 100f, 50f, 75f };
        var provider = new RawImageData<float>(2, 2, data, "FLT_FMT");

        var vm = new ImageViewModel();
        vm.RawData = provider;

        // values should match original, so command is disabled
        Assert.That(vm.ResetMinMaxCommand.CanExecute(null), Is.False);
    }

    [Test]
    public void RestorePalette_SelectsMatchingPaletteByName()
    {
        var vm = new ImageViewModel();
        var target = vm.Palettes[2];

        vm.RestorePalette(target.Name);

        Assert.That(vm.SelectedPalette.Name, Is.EqualTo(target.Name));
        Assert.That(vm.SelectedPaletteName, Is.EqualTo(target.Name));
    }

    [Test]
    public void RestorePalette_LeavesSelectionUnchanged_ForUnknownOrNullName()
    {
        var vm = new ImageViewModel();
        var original = vm.SelectedPalette.Name;

        vm.RestorePalette("does-not-exist");
        Assert.That(vm.SelectedPalette.Name, Is.EqualTo(original));

        vm.RestorePalette(null);
        Assert.That(vm.SelectedPalette.Name, Is.EqualTo(original));
    }

    [Test]
    public async Task OpenCommand_UsesInjectedImageLoader()
    {
        var provider = new RawImageData<int>(2, 2, new int[4], "FAKE_FMT");
        var loader = new FakeImageLoader(provider);
        var dialog = new SpyDialogService { OpenFilePath = "C:/fake/image.fake" };

        var vm = new ImageViewModel(dialog, [loader]);

        await ((CommunityToolkit.Mvvm.Input.IAsyncRelayCommand)vm.OpenCommand).ExecuteAsync(null);

        Assert.That(loader.LoadCount, Is.EqualTo(1));
        Assert.That(vm.RawData, Is.SameAs(provider));
        Assert.That(vm.Filename, Is.EqualTo("image.fake"));
    }

    [Test]
    public async Task LoadFileAsync_LoadsImageWithMatchingLoader()
    {
        var provider = new RawImageData<int>(2, 2, new int[4], "FAKE_FMT");
        var loader = new FakeImageLoader(provider);
        var dialog = new SpyDialogService();

        var vm = new ImageViewModel(dialog, [loader]);

        await vm.LoadFileAsync("C:/fake/startup.fake");

        Assert.That(loader.LoadCount, Is.EqualTo(1));
        Assert.That(vm.RawData, Is.SameAs(provider));
        Assert.That(vm.Filename, Is.EqualTo("startup.fake"));
        Assert.That(dialog.LastErrorMessage, Is.Null);
    }

    [Test]
    public async Task LoadFileAsync_UnsupportedExtension_ShowsError()
    {
        var loader = new FakeImageLoader(new RawImageData<int>(1, 1, new int[1], "FAKE_FMT"));
        var dialog = new SpyDialogService();

        var vm = new ImageViewModel(dialog, [loader]);

        await vm.LoadFileAsync("C:/fake/startup.unknown");

        Assert.That(loader.LoadCount, Is.EqualTo(0));
        Assert.That(vm.RawData, Is.Null);
        Assert.That(dialog.LastErrorMessage, Does.Contain("Unsupported image format: .unknown"));
    }

    [Test]
    public async Task OpenCommand_BuildsFileFilterFromRegisteredLoaders()
    {
        var provider = new RawImageData<int>(1, 1, new int[1], "FAKE_FMT");
        var loader = new FakeImageLoader(provider);
        var dialog = new SpyDialogService { OpenFilePath = null };

        var vm = new ImageViewModel(dialog, [loader]);

        await ((CommunityToolkit.Mvvm.Input.IAsyncRelayCommand)vm.OpenCommand).ExecuteAsync(null);

        Assert.That(dialog.LastOpenFilter, Is.EqualTo(
            "Image Files (*.fake)|*.fake|Fake Files (*.fake)|*.fake|All Files (*.*)|*.*"));
    }

    [Test]
    public void ApplyPalette_ReusesBitmap_WhenSizeAndPaletteUnchanged()
    {
        var data = new float[] { 0f, 50f, 100f, 200f };
        var provider = new RawImageData<float>(2, 2, data, "FLT_FMT");

        var vm = new ImageViewModel();
        vm.RawData = provider;

        var firstBitmap = vm.ImageSource;
        Assert.That(firstBitmap, Is.Not.Null);

        // Display-range change keeps size and palette → same bitmap instance
        vm.DisplayMin = 25f;
        Assert.That(vm.ImageSource, Is.SameAs(firstBitmap));

        // Palette change requires a new bitmap (palette is immutable)
        vm.SelectedPalette = vm.Palettes[1];
        Assert.That(vm.ImageSource, Is.Not.SameAs(firstBitmap));
    }

    [Test]
    public void ExportCommand_DisabledWhenNoImage()
    {
        var vm = new ImageViewModel();
        Assert.That(vm.ExportCommand.CanExecute(null), Is.False);
    }

    [Test]
    public async Task ExportCommand_WritesColorizedImageToDisk()
    {
        int width = 2, height = 2;
        var data = new int[] { 0, 255, 128, 64 };
        var provider = new RawImageData<int>(width, height, data, "INT_FMT");

        string path = Path.Combine(Path.GetTempPath(), $"tinyview_export_{Guid.NewGuid():N}.png");
        TestContext.Out.WriteLine($"Export test file: {path}");
        var dialog = new SpyDialogService { SaveFilePath = path };

        var vm = new ImageViewModel(dialog);
        vm.RawData = provider;

        Assert.That(vm.ExportCommand.CanExecute(null), Is.True);

        await ((CommunityToolkit.Mvvm.Input.IAsyncRelayCommand)vm.ExportCommand).ExecuteAsync(null);

        Assert.That(File.Exists(path), Is.True);

        var decoder = new PngBitmapDecoder(new Uri(path), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        Assert.That(decoder.Frames[0].PixelWidth, Is.EqualTo(width));
        Assert.That(decoder.Frames[0].PixelHeight, Is.EqualTo(height));
        Assert.That(vm.IsBusy, Is.False);
    }

    [Test]
    public async Task ExportCommand_DoesNothing_WhenSaveDialogCanceled()
    {
        var provider = new RawImageData<int>(1, 1, new int[] { 1 }, "INT_FMT");
        string path = Path.Combine(Path.GetTempPath(), $"tinyview_export_{Guid.NewGuid():N}.png");
        var dialog = new SpyDialogService { SaveFilePath = null };

        var vm = new ImageViewModel(dialog);
        vm.RawData = provider;

        await ((CommunityToolkit.Mvvm.Input.IAsyncRelayCommand)vm.ExportCommand).ExecuteAsync(null);

        Assert.That(File.Exists(path), Is.False);
        Assert.That(vm.IsBusy, Is.False);
    }

    [Test]
    public void ToggleHistogramCommand_ShowsAndHidesHistogramWindow()
    {
        var dialog = new SpyDialogService();
        var vm = new ImageViewModel(dialog);

        vm.ToggleHistogramCommand.Execute(null);
        Assert.That(vm.IsHistogramVisible, Is.True);
        Assert.That(dialog.HistogramShown, Is.True);
        Assert.That(dialog.HistogramDataContext, Is.SameAs(vm));

        vm.ToggleHistogramCommand.Execute(null);
        Assert.That(vm.IsHistogramVisible, Is.False);
        Assert.That(dialog.HistogramShown, Is.False);
    }

    [Test]
    public void HistogramCloseRequested_ClearsIsHistogramVisible()
    {
        var dialog = new SpyDialogService();
        var vm = new ImageViewModel(dialog) { IsHistogramVisible = true };

        dialog.HistogramCloseRequested!.Invoke();

        Assert.That(vm.IsHistogramVisible, Is.False);
        Assert.That(dialog.HistogramShown, Is.False);
    }

    [Test]
    public void Histogram_IsNotComputed_WhileHidden_AndComputedOnShow()
    {
        var vm = new ImageViewModel(new SpyDialogService());
        vm.RawData = new RawImageData<int>(2, 1, [0, 3], "INT_FMT");

        Assert.That(vm.Histogram, Is.Null);

        vm.IsHistogramVisible = true;

        Assert.That(vm.Histogram, Is.Not.Null);
        Assert.That(vm.Histogram!.Counts.Sum(), Is.EqualTo(2));
    }

    [Test]
    public void Histogram_IsRecomputed_WhenNewImageLoadedWhileVisible()
    {
        var vm = new ImageViewModel(new SpyDialogService()) { IsHistogramVisible = true };
        vm.RawData = new RawImageData<int>(1, 1, [5], "INT_FMT");
        var first = vm.Histogram;

        vm.RawData = new RawImageData<int>(3, 1, [0, 1, 2], "INT_FMT");

        Assert.That(vm.Histogram, Is.Not.SameAs(first));
        Assert.That(vm.Histogram!.Counts, Is.EqualTo(new[] { 1, 1, 1 }));
    }

    [Test]
    public void Histogram_IsCleared_WhenNewImageLoadedWhileHidden()
    {
        var vm = new ImageViewModel(new SpyDialogService()) { IsHistogramVisible = true };
        vm.RawData = new RawImageData<int>(1, 1, [5], "INT_FMT");
        vm.IsHistogramVisible = false;

        vm.RawData = new RawImageData<int>(1, 1, [7], "INT_FMT");

        Assert.That(vm.Histogram, Is.Null);
    }

    [Test]
    public void IsHistogramLogScale_DefaultsToTrue()
    {
        Assert.That(new ImageViewModel().IsHistogramLogScale, Is.True);
    }

    [Test]
    public void IsNonFiniteHighlightVisible_DefaultsToTrue()
    {
        Assert.That(new ImageViewModel().IsNonFiniteHighlightVisible, Is.True);
    }

    [Test]
    public void NonFiniteOverlay_IsNull_WhenImageHasNoNonFiniteValues()
    {
        var vm = new ImageViewModel { RawData = new RawImageData<float>(2, 1, [0f, 1f], "FLT") };

        Assert.That(vm.NonFiniteOverlay, Is.Null);
    }

    [Test]
    public void NonFiniteOverlay_MatchesImageSize_WhenImageHasNonFiniteValues()
    {
        var vm = new ImageViewModel { RawData = new RawImageData<float>(3, 2, [0f, float.NaN, 1f, 2f, 3f, float.PositiveInfinity], "FLT") };

        Assert.That(vm.NonFiniteOverlay, Is.Not.Null);
        Assert.That(vm.NonFiniteOverlay!.PixelWidth, Is.EqualTo(3));
        Assert.That(vm.NonFiniteOverlay.PixelHeight, Is.EqualTo(2));

        var pixels = new byte[6];
        vm.NonFiniteOverlay.CopyPixels(pixels, 3, 0);
        Assert.That(pixels, Is.EqualTo(new byte[] { 0, 1, 0, 0, 0, 1 }));
        Assert.That(vm.NonFiniteOverlay.Palette.Colors[OverlayPalette.NonFiniteIndex], Is.EqualTo(OverlayPalette.NonFiniteColor));
        Assert.That(vm.NonFiniteOverlay.Palette.Colors[OverlayPalette.TransparentIndex].A, Is.Zero);
    }

    [Test]
    public void ToggleNonFiniteHighlightCommand_HidesAndShowsOverlay()
    {
        var vm = new ImageViewModel { RawData = new RawImageData<float>(2, 1, [float.NaN, 1f], "FLT") };
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        vm.ToggleNonFiniteHighlightCommand.Execute(null);
        Assert.That(vm.IsNonFiniteHighlightVisible, Is.False);
        Assert.That(vm.NonFiniteOverlay, Is.Null);
        Assert.That(changed, Does.Contain(nameof(ImageViewModel.NonFiniteOverlay)));

        vm.ToggleNonFiniteHighlightCommand.Execute(null);
        Assert.That(vm.IsNonFiniteHighlightVisible, Is.True);
        Assert.That(vm.NonFiniteOverlay, Is.Not.Null);
    }

    [Test]
    public void NonFiniteOverlay_IsCleared_WhenNewImageHasNoNonFiniteValues()
    {
        var vm = new ImageViewModel { RawData = new RawImageData<float>(1, 1, [float.NaN], "FLT") };

        vm.RawData = new RawImageData<float>(1, 1, [1f], "FLT");

        Assert.That(vm.NonFiniteOverlay, Is.Null);
    }

    private sealed class SpyDialogService : IDialogService
    {
        public bool ShutdownRequested { get; private set; }
        public bool AboutShown { get; private set; }
        public string? OpenFilePath { get; set; }
        public string? SaveFilePath { get; set; }
        public string? LastOpenFilter { get; private set; }

        public string? ShowOpenFileDialog(string filter)
        {
            LastOpenFilter = filter;
            return OpenFilePath;
        }
        public string? ShowSaveFileDialog(string filter, string defaultFileName) => SaveFilePath;
        public string? LastErrorMessage { get; private set; }
        public void ShowError(string title, string message) => LastErrorMessage = message;
        public void ShowAbout() => AboutShown = true;

        public bool HistogramShown { get; private set; }
        public object? HistogramDataContext { get; private set; }
        public Action? HistogramCloseRequested { get; private set; }

        public void ShowHistogram(object dataContext, Action closeRequested)
        {
            HistogramShown = true;
            HistogramDataContext = dataContext;
            HistogramCloseRequested = closeRequested;
        }
        public void HideHistogram() => HistogramShown = false;
        public void RequestShutdown() => ShutdownRequested = true;
    }

    private sealed class FakeImageLoader : IImageLoader
    {
        private readonly IRawImageDataProvider _provider;
        public int LoadCount { get; private set; }

        public FakeImageLoader(IRawImageDataProvider provider) => _provider = provider;

        public string Description => "Fake Files";

        public IReadOnlyList<string> Extensions { get; } = [".fake"];

        public Task<IRawImageDataProvider> LoadImageAsync(string path)
        {
            LoadCount++;
            return Task.FromResult(_provider);
        }
    }
}
