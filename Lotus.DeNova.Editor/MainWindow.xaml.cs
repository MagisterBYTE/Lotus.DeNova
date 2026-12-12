using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

using AvalonDock.Layout;

using Fluent;

using Lotus.Core;
using Lotus.Core.Serialization;
using Lotus.DeNova.Editor.Map;
using Lotus.DeNova.Map;
using Lotus.Windows;

using WorldMapTreeNode = Lotus.DeNova.Editor.Map.WorldMapTreeNode;
using WorldProject = Lotus.DeNova.Editor.Map.WorldProject;

namespace Lotus.DeNova.Editor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : RibbonWindow, INotifyPropertyChanged
    {
        #region Fields
        private LotusViewerMap? _activeMapViewer;
        #endregion

        public MainWindow()
        {
            this.Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
            InitializeComponent();
        }


        #region Event handlers - Main Window
        /// <summary>
        /// Загрузка основного окна и готовность к представлению
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnMainWindow_Loaded(object sender, RoutedEventArgs args)
        {
            // Инициализируем графические ресурсы
            //XCadModuleInitializer.Init();

            //// Присваиваем иконки панелям
            layoutAnchorableSolutionExplore.IconSource = XResources.Fatcow_folders_explorer_32.ToBitmapSource();
            layoutAnchorableInspectorProperties.IconSource = XResources.NuoveXT_document_properties_16.ToBitmapSource();
            layoutAnchorableLogger.IconSource = XResources.Oxygen_utilities_log_viewer_16.ToBitmapSource();

            // Устанавливаем глобальные данные по элементам управления
            XWindowManager.PropertyInspector = inspectorProperty;
            XLogger.Logger = logger;
            XFileDialog.FileDialogs = new CFileDialogsWindows();

            XSerializationDispatcher.SerializerJson = new CSerializerJson();


            // Присваиваем команды
            CommandBindings.Add(new CommandBinding(XCommandManager.FileNew, OnFileNew));
            CommandBindings.Add(new CommandBinding(XCommandManager.FileOpen, OnFileOpen));
            CommandBindings.Add(new CommandBinding(XCommandManager.FileSave, OnFileSave));
            CommandBindings.Add(new CommandBinding(XCommandManager.FileSaveAs, OnFileSaveAs));
            CommandBindings.Add(new CommandBinding(XCommandManager.FilePrint, OnFilePrint));
            CommandBindings.Add(new CommandBinding(XCommandManager.FileExport, OnFileExport));
            CommandBindings.Add(new CommandBinding(XCommandManager.FileClose, OnFileClose));

            //dockingManager.Theme = new AvalonDock.

            this.DataContext = this;
        }

        /// <summary>
        /// Закрытие основного окна
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnMainWindow_Closing(object sender, CancelEventArgs args)
        {
        }

        /// <summary>
        /// Закрытие основного окна
        /// </summary>
        /// <remarks>
        /// Применяется при закрытие другим способом
        /// </remarks>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnMainWindowClose(object sender, RoutedEventArgs args)
        {
            Close();
        }
        #endregion

        #region Event handlers - File
        /// <summary>
        /// Создание файла
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnFileNew(object sender, RoutedEventArgs args)
        {
            var viewer = new LotusViewerMap();
            viewer.NewFile("Untitled.map", null);
            OpenMapViewer(viewer, "Untitled.map");
        }

        /// <summary>
        /// Открытие файла
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnFileOpen(object sender, RoutedEventArgs args)
        {
            var path = XFileDialog.Open(
                "Open Fantasy Map",
                "",
                "Fantasy Map (*.map;*.gz)|*.map;*.gz|All files (*.*)|*.*");
            if (string.IsNullOrWhiteSpace(path))
                return;

            if (!LotusViewerMap.IsSupportFormatFile(System.IO.Path.GetExtension(path)))
            {
                XLogger.LogWarning($"Unsupported map format: {path}");
                return;
            }

            var viewer = new LotusViewerMap();
            viewer.OpenFile(path, null);
            if (viewer.Map == null)
                return;

            OpenMapViewer(viewer, System.IO.Path.GetFileName(path));
        }

        /// <summary>
        /// Сохранение файла
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnFileSave(object sender, RoutedEventArgs args)
        {
            _activeMapViewer?.SaveFile();
        }

        /// <summary>
        /// Сохраннее файла под другим имением
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnFileSaveAs(object sender, RoutedEventArgs args)
        {
            if (_activeMapViewer == null)
                return;
            var path = XFileDialog.Save("Save Fantasy Map", XFileDialog.DefaultPath, "map", "map");
            if (!string.IsNullOrWhiteSpace(path))
                _activeMapViewer.SaveAsFile(path, null);
        }

        /// <summary>
        /// Печать файла
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnFilePrint(object sender, RoutedEventArgs args)
        {

        }

        /// <summary>
        /// Экспорт файла
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnFileExport(object sender, RoutedEventArgs args)
        {

        }

        /// <summary>
        /// Закрытие файла
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnFileClose(object sender, RoutedEventArgs args)
        {
            if (_activeMapViewer != null)
            {
                _activeMapViewer.CloseFile();
                if (dockingManager.ActiveContent is LayoutDocument doc && ReferenceEquals(doc.Content, _activeMapViewer))
                    doc.Close();
            }

            _activeMapViewer = null;
            treeSolutionExplore.ItemsSource = null;
        }
        #endregion

        #region Event handlers - Edit
        /// <summary>
        /// Быстрое сохранение
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnEditSave(object sender, RoutedEventArgs args)
        {
            //if (mProject != null)
            //{
            //    mProject.SaveDocument();
            //}
        }

        /// <summary>
        /// Копирование в буфер обмена
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnEditCopy(object sender, RoutedEventArgs args)
        {
        }


        /// <summary>
        /// Вырезать объект в буфер обмена
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnEditCut(object sender, RoutedEventArgs args)
        {

        }

        /// <summary>
        /// Вставка из буфер обмена
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnEditPaste(object sender, RoutedEventArgs args)
        {

        }

        /// <summary>
        /// Отмена последнего действия
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnEditUndo(object sender, RoutedEventArgs args)
        {
            //if (Memento != null)
            //{
            //    Memento.Undo();
            //}
        }

        /// <summary>
        /// Повтор отменённого действия
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnEditRedo(object sender, RoutedEventArgs args)
        {
            //if (Memento != null)
            //{
            //    Memento.Redo();
            //}
        }

        /// <summary>
        /// Общие обновление
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnEditRefresh(object sender, RoutedEventArgs args)
        {

        }
        #endregion

        #region Event handlers - Docking manager
        /// <summary>
        /// Активация вкладки
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnDockingManager_ActiveContentChanged(object sender, EventArgs args)
        {
            if (dockingManager.ActiveContent is LotusViewerMap mapViewer)
            {
                SetActiveMapViewer(mapViewer);
            }
            else if (dockingManager.ActiveContent is LayoutDocument { Content: LotusViewerMap nested })
            {
                SetActiveMapViewer(nested);
            }
        }

        private void OpenMapViewer(LotusViewerMap viewer, string title)
        {
            var layoutDocument = new LayoutDocument
            {
                CanFloat = true,
                Title = title,
                ToolTip = viewer.FileName,
                Content = viewer
            };
            layoutDocument.Closed += (_, _) =>
            {
                if (ReferenceEquals(_activeMapViewer, viewer))
                {
                    _activeMapViewer = null;
                    treeSolutionExplore.ItemsSource = null;
                }
                viewer.CloseFile();
            };

            layoutDocumentPane.InsertChildAt(0, layoutDocument);
            layoutDocument.IsSelected = true;

            SetActiveMapViewer(viewer);
        }

        private void SetActiveMapViewer(LotusViewerMap viewer)
        {
            _activeMapViewer = viewer;
            BindSolutionExplorer(viewer.Project);
            if (viewer.Map != null)
                XWindowManager.PropertyInspector.SelectedObject = viewer.Map;
        }

        private void BindSolutionExplorer(WorldProject? project)
        {
            treeSolutionExplore.ItemsSource = project?.Tree;
        }
        #endregion

        #region Event handlers - File System
        /// <summary>
        /// Выбор источника данных для обозревателя файловой системы
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnButtonFileSystemSourceOpen_Click(object sender, RoutedEventArgs args)
        {
        }

        /// <summary>
        /// Восстановление источника данных для обозревателя файловой системы
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnButtonFileSystemSourceRefresh_Click(object sender, RoutedEventArgs args)
        {

        }


        /// <summary>
        /// Выбор источника данных для обозревателя файловой системы
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="args">Аргументы события</param>
        private void OnComboFileSystemSource_SelectionChanged(object sender, SelectionChangedEventArgs args)
        {
        }


        /// <summary>
        /// Представление элемента отображения в отдельном контексте
        /// </summary>
        /// <param name="item">Элемент отображения</param>
        private void OnTreeExploreFileSystem_PresentedItem(ILotusViewModelHierarchy item)
        {
            //if (item.DataContext is CFileSystemFile file)
            //{

            //}
        }
        #endregion

        #region Event handlers - Solution Explorer
        private void OnSolutionExplorer_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> args)
        {
            if (args.NewValue is ILotusViewModelHierarchy node && node.Model != null)
                XWindowManager.PropertyInspector.SelectedObject = node.Model;
        }

        private void OnSolutionExplorer_MouseDoubleClick(object sender, MouseButtonEventArgs args)
        {
        }

        private void OnSolutionExplorer_NodeDragStarted(object sender, LotusTreeViewNodeDragEventArgs args)
        {
            XLogger.LogInfo(
                $"DnD Start: «{FormatTreeNode(args.Source)}» ({FormatModelType(args.Source)})");
        }

        private void OnSolutionExplorer_NodeDragOver(object sender, LotusTreeViewNodeDragEventArgs args)
        {
            if (args.Target == null || args.Position == null)
                return;

            var where = args.Position switch
            {
                LotusTreeViewDropPosition.Before => "перед",
                LotusTreeViewDropPosition.After => "после",
                LotusTreeViewDropPosition.Into => "в",
                _ => "?"
            };
            XLogger.LogInfo(
                $"DnD Drag: «{FormatTreeNode(args.Source)}» → {where} «{FormatTreeNode(args.Target)}»");
        }

        private void OnSolutionExplorer_NodeDropped(object sender, LotusTreeViewNodeDragEventArgs args)
        {
            if (args.Target == null || args.Position == null)
            {
                XLogger.LogInfo(
                    $"DnD Drop: «{FormatTreeNode(args.Source)}» — цель не выбрана");
                return;
            }

            var where = args.Position switch
            {
                LotusTreeViewDropPosition.Before => "перед",
                LotusTreeViewDropPosition.After => "после",
                LotusTreeViewDropPosition.Into => "в",
                _ => "?"
            };
            XLogger.LogInfo(
                $"DnD Drop: «{FormatTreeNode(args.Source)}» {where} «{FormatTreeNode(args.Target)}» " +
                $"({FormatModelType(args.Source)} / {FormatModelType(args.Target)})");

            if (args.Source is not WorldMapTreeNode sourceVm ||
                args.Target is not WorldMapTreeNode targetVm ||
                targetVm.Model == null)
                return;

            var position = args.Position switch
            {
                LotusTreeViewDropPosition.Before => TWorldMapTreeDropPosition.Before,
                LotusTreeViewDropPosition.Into => TWorldMapTreeDropPosition.Into,
                _ => TWorldMapTreeDropPosition.After
            };

            // Перестройку дерева нельзя делать синхронно внутри Drop —
            // WPF ещё держит drag source TreeViewItem.
            var sourceModel = sourceVm.Model;
            var targetModel = targetVm.Model;
            Dispatcher.BeginInvoke(() =>
            {
                var ok = sourceModel switch
                {
                    MapLayer layer => sourceVm.MoveLayer(layer, targetModel, position),
                    MapLayerSet layerSet => sourceVm.MoveLayerSet(layerSet, targetModel, position),
                    MapListObject listObject => sourceVm.MoveListObject(listObject, targetModel, position),
                    MapObject mapObject => sourceVm.MoveObject(mapObject, targetModel, position),
                    _ => false
                };
                XLogger.LogInfo($"DnD Apply: {(ok ? "ok" : "skip")} ({FormatModelType(args.Source)})");
            });
        }

        private static string FormatTreeNode(ILotusViewModelHierarchy node) =>
            string.IsNullOrWhiteSpace(node.Name) ? "?" : node.Name;

        private static string FormatModelType(ILotusViewModelHierarchy node) =>
            node.Model?.GetType().Name ?? "null";
        #endregion

        #region INotifyPropertyChanged
        /// <summary>
        /// Событие срабатывает ПОСЛЕ изменения свойства
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;


        /// <summary>
        /// Вспомогательный метод для нотификации изменений свойства.
        /// </summary>
        /// <param name="property_name">Имя свойства</param>
        public void NotifyPropertyChanged(String property_name = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(property_name));
            }
        }


        /// <summary>
        /// Вспомогательный метод для нотификации изменений свойства.
        /// </summary>
        /// <param name="args">Аргументы события</param>
        public void NotifyPropertyChanged(PropertyChangedEventArgs args)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, args);
            }
        }

        #endregion
    }
}
