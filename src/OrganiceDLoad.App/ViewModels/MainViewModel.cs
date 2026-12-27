using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using OrganiceDLoad.Core;

namespace OrganiceDLoad.App.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly PlanBuilder _builder =
        new(ExtensionCatalog.CreateDefault(), new OrganizerOptions());

    private readonly PlanExecutor _executor;
    private OrganizationPlan? _plan;
    private string _folderPath;
    private string _status = "Elige una carpeta y pulsa Analizar.";

    public MainWindowViewModel()
    {
        var journals = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OrganiceDLoad", "Journals");
        _executor = new PlanExecutor(journals);

        _folderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

        AnalyzeCommand = new RelayCommand(Analyze);
        ApplyCommand = new RelayCommand(Apply, () => _plan is { Moves.Count: > 0 });
        UndoCommand = new RelayCommand(Undo, () => _executor.FindLatestJournal() is not null);
    }

    public string FolderPath
    {
        get => _folderPath;
        set => Set(ref _folderPath, value);
    }

    public string Status
    {
        get => _status;
        private set => Set(ref _status, value);
    }

    public ObservableCollection<string> Preview { get; } = new();
    public ObservableCollection<string> Unknown { get; } = new();

    public RelayCommand AnalyzeCommand { get; }
    public RelayCommand ApplyCommand { get; }
    public RelayCommand UndoCommand { get; }

    private void Analyze()
    {
        Preview.Clear();
        Unknown.Clear();
        _plan = null;

        if (!Directory.Exists(FolderPath))
        {
            Status = "La carpeta no existe.";
            RefreshCommands();
            return;
        }

        var files = Directory.GetFiles(FolderPath).Where(IsVisible);
        _plan = _builder.Build(FolderPath, files);

        foreach (var move in _plan.Moves)
            Preview.Add($"{Path.GetFileName(move.Source)}  →  " +
                        $"{Path.GetRelativePath(FolderPath, move.Destination)}");

        foreach (var move in _plan.UnknownMoves)
        {
            var extension = Path.GetExtension(move.Source);
            if (extension.Length == 0) extension = "(sin extensión)";
            Unknown.Add($"{extension}   {Path.GetFileName(move.Source)}");
        }

        Status = $"{_plan.Moves.Count} por mover, {_plan.Skipped.Count} ignorados, " +
                 $"{Unknown.Count} desconocidos.";
        RefreshCommands();
    }

    private void Apply()
    {
        if (_plan is null) return;

        var result = _executor.Execute(_plan);
        Status = result.Failed.Count == 0
            ? $"Listo: {result.MovedCount} archivos movidos."
            : $"{result.MovedCount} movidos, {result.Failed.Count} con error. " +
              $"Primer error: {result.Failed[0].Reason}";

        _plan = null;
        Preview.Clear();
        Unknown.Clear();
        RefreshCommands();
    }

    private void Undo()
    {
        var journal = _executor.FindLatestJournal();
        if (journal is null) return;

        var result = _executor.Undo(journal);
        Status = result.Failed.Count == 0
            ? $"Deshecho: {result.RestoredCount} archivos restaurados."
            : $"{result.RestoredCount} restaurados, " +
              $"{result.Failed.Count} no se pudieron restaurar.";
        RefreshCommands();
    }

    // No tocamos archivos ocultos ni de sistema (por ejemplo desktop.ini).
    private static bool IsVisible(string path) =>
        (File.GetAttributes(path) & (FileAttributes.Hidden | FileAttributes.System)) == 0;

    private void RefreshCommands()
    {
        ApplyCommand.NotifyCanExecuteChanged();
        UndoCommand.NotifyCanExecuteChanged();
    }
}