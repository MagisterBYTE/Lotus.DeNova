using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using Lotus.Core;
using Lotus.DeNova.Map;
using Lotus.Windows;

using SkiaSharp;
using SkiaSharp.Views.Desktop;

namespace Lotus.DeNova.Editor.Map;

/// <summary>Map document viewer: WorldProject via Skia, pan/zoom.</summary>
public partial class LotusViewerMap : UserControl, ILotusViewerContentFile, INotifyPropertyChanged
{
	public static readonly string[] SupportFormatFile = [".map", ".gz"];

	private readonly MapViewport _viewport = new();
	private readonly WorldMapRenderer _renderer = new();
	private WorldProject? _project;
	private bool _isPanning;
	private bool _spaceDown;
	private Point _lastMouse;
	private bool _fitted;

	public event PropertyChangedEventHandler? PropertyChanged;
	public event Action? MapChanged;

	public LotusViewerMap()
	{
		InitializeComponent();
		Loaded += (_, _) =>
		{
			Focus();
			TryFit();
			Invalidate();
		};
		SizeChanged += (_, _) =>
		{
			if (!_fitted && Map != null)
				TryFit();
			Invalidate();
		};
		KeyDown += OnKeyDown;
		KeyUp += OnKeyUp;
	}

	public string FileName { get; set; } = "";

	/// <summary>
	/// Активный проект карты.
	/// </summary>
	public WorldProject? Project
	{
		get => _project;
		private set
		{
			if (ReferenceEquals(_project, value))
				return;

			if (_project != null)
				_project.OnInvalidate = null;

			_project = value;
			if (_project != null)
				_project.OnInvalidate = Invalidate;

			_renderer.Bind(Map);
			_fitted = false;
			OnPropertyChanged(nameof(Project));
			OnPropertyChanged(nameof(Map));
			MapChanged?.Invoke();
			TryFit();
			Invalidate();
		}
	}

	/// <summary>
	/// Карта активного проекта (для рендера и инспектора).
	/// </summary>
	public WorldMap? Map => Project?.Map;

	public MapViewport Viewport => _viewport;

	public static bool IsSupportFormatFile(string extension)
	{
		extension = extension.StartsWith('.') ? extension.ToLowerInvariant() : "." + extension.ToLowerInvariant();
		return SupportFormatFile.Contains(extension);
	}

	public void NewFile(string fileName, CParameters? parametersCreate)
	{
		FileName = fileName;
		Project = WorldProject.CreateEmpty(System.IO.Path.GetFileNameWithoutExtension(fileName));
	}

	public void OpenFile(string fileName, CParameters? parametersOpen)
	{
		try
		{
			var map = FmgWorldMapImporter.Load(fileName);
			FileName = fileName;
			Project = WorldProject.Create(map);
			var field = map.Data?.Fields.FirstOrDefault();
			var size = field?.Voronoi;
			XLogger.LogInfo(
				$"WorldMap loaded: {map.Name} cells={size?.CellCount ?? 0}, " +
				$"biomes={map.BiomeCount}, states={map.StateCount}, rivers={map.RiverCount}, " +
				$"settlements={map.SettlementCount}");
		}
		catch (Exception ex)
		{
			XLogger.LogException(ex);
			MessageBox.Show(ex.Message, "Map load error", MessageBoxButton.OK, MessageBoxImage.Error);
		}
	}

	public void SaveFile()
	{
	}

	public void SaveAsFile(string fileName, CParameters? parametersSave)
	{
		FileName = fileName;
	}

	public void PrintFile(CParameters? parametersPrint)
	{
	}

	public void ExportFile(string fileName, CParameters? parametersExport)
	{
	}

	public void CloseFile()
	{
		Project = null;
		FileName = "";
	}

	public void Invalidate() => skiaSurface.InvalidateVisual();

	private void TryFit()
	{
		var map = Map;
		if (map == null || ActualWidth < 2 || ActualHeight < 2)
			return;

		var field = map.Data?.Fields.FirstOrDefault();
		var width = field?.Voronoi.Width ?? 1280;
		var height = field?.Voronoi.Height ?? 800;
		if (width <= 0) width = 1280;
		if (height <= 0) height = 800;

		_viewport.FitToView((float)ActualWidth, (float)ActualHeight, width, height);
		_fitted = true;
	}

	private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
	{
		var map = Map;
		if (map == null)
		{
			e.Surface.Canvas.Clear(new SKColor(18, 28, 48));
			return;
		}

		_renderer.Paint(e.Surface.Canvas, map, _viewport, e.Info.Width, e.Info.Height);
	}

	private void OnSkiaMouseDown(object sender, MouseButtonEventArgs e)
	{
		Focus();
		_lastMouse = e.GetPosition(skiaSurface);

		if (e.ChangedButton == MouseButton.Middle || (e.ChangedButton == MouseButton.Left && _spaceDown))
		{
			_isPanning = true;
			skiaSurface.CaptureMouse();
			e.Handled = true;
		}
	}

	private void OnSkiaMouseMove(object sender, MouseEventArgs e)
	{
		var pos = e.GetPosition(skiaSurface);
		if (_isPanning)
		{
			_viewport.Pan((float)(pos.X - _lastMouse.X), (float)(pos.Y - _lastMouse.Y));
			_lastMouse = pos;
			Invalidate();
			e.Handled = true;
		}
	}

	private void OnSkiaMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (_isPanning)
		{
			_isPanning = false;
			skiaSurface.ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void OnSkiaMouseLeave(object sender, MouseEventArgs e)
	{
		if (_isPanning)
		{
			_isPanning = false;
			skiaSurface.ReleaseMouseCapture();
		}
	}

	private void OnSkiaMouseWheel(object sender, MouseWheelEventArgs e)
	{
		var pos = e.GetPosition(skiaSurface);
		var factor = e.Delta > 0 ? 1.15f : 1f / 1.15f;
		_viewport.ZoomAt((float)pos.X, (float)pos.Y, factor);
		Invalidate();
		e.Handled = true;
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			_spaceDown = true;
			e.Handled = true;
		}
	}

	private void OnKeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			_spaceDown = false;
			e.Handled = true;
		}
	}

	private void OnPropertyChanged(string name) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
