using SEdit.Core;
using Subassembly_Editor.Parameters;
using Subassembly_Editor.Preview;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    // surface profile points. Stored as X = offset from the baseline, Y = elevation
    public partial class SubassemblyEditorViewModel
    {
        public RelayCommand<SurfaceEdit> AddVertexCommand => new(edit =>
        {
            if (Row(edit.Target) is not { } row) return;
            _beforeDrag ??= _targets;   // adding and dragging it is one undo step

            var list = (row.Model.SurfaceVertices ?? []).ToList();
            if (list.Count < 2)   // a flat surface gets two ends at its own height
                list =
                [
                    new(Guid.NewGuid(), StoredX(edit.X - 3), row.Model.Value),
                    new(Guid.NewGuid(), StoredX(edit.X + 3), row.Model.Value),
                ];
            list.Add(new SurfaceVertex(edit.Id, StoredX(edit.X), StoredY(edit.Y)));
            SetProfile(row, list);
        });

        public RelayCommand<SurfaceEdit> MoveVertexCommand => new(edit =>
        {
            if (Row(edit.Target) is not { } row) return;

            var list = (row.Model.SurfaceVertices ?? []).ToList();
            int index = list.FindIndex(v => v.Id == edit.Id);
            if (index < 0) return;

            var moved = list[index] with { X = StoredX(edit.X), Y = StoredY(edit.Y) };
            if (moved == list[index]) return;

            _beforeDrag ??= _targets;
            list[index] = moved;
            SetProfile(row, list);
        });

        public RelayCommand<SurfaceEdit> RemoveVertexCommand => new(edit =>
        {
            if (Row(edit.Target) is not { } row) return;

            var list = (row.Model.SurfaceVertices ?? []).Where(v => v.Id != edit.Id).ToList();
            SetProfile(row, list.Count < 2 ? null : list);
        });

        private TargetVm? Row(string name) => TargetParameters.Items.FirstOrDefault(i => i.Name == name);

        // preview place (from your origin) to stored value
        private double StoredX(double x) => Math.Round(x + PreviewData.OriginOffset, 3);
        private double StoredY(double y) => Math.Round(y + PreviewData.Elevation + PreviewData.OriginHeight, 3);

        private void SetProfile(TargetVm row, List<SurfaceVertex>? list)
        {
            row.SetVertices(list?.OrderBy(v => v.X).ToList());

            // draw now, not after the delay
            _previewRequest++;
            Rerun();
            UpdatePreview();
        }

        private string _editingSurface = "";   // target name; empty = not editing
        public string EditingSurface
        {
            get => _editingSurface;
            private set
            {
                SetProperty(ref _editingSurface, value);
                OnPropertyChanged(nameof(IsEditingSurface));
            }
        }
        public bool IsEditingSurface => _editingSurface.Length > 0;

        public RelayCommand<string> EditSurfaceCommand => new(name => EditingSurface = name ?? "");
        public RelayCommand FinishSurfaceEditCommand => new(() => EditingSurface = "");
    }
}