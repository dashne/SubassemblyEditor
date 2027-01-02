using SEdit.Core;
using Subassembly_Editor.Parameters;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Subassembly_Editor.Vm
{
    // what a .sagraph file holds besides the nodes and wires
    public partial class SubassemblyEditorViewModel
    {
        private sealed record Extra(string? Side = null,
            List<Parameter>? Parameters = null,
            PreviewDataVm.Saved? PreviewData = null,
            List<TargetParameter>? Targets = null,
            PktSettingsVm.Saved? Packet = null);

        /// <summary>The Pkt Settings tab.</summary>
        public PktSettingsVm PktSettings { get; } = new();

        protected override void Clear()
        {
            StopDebug();   // another graph: nothing to stay on
            base.Clear();
            Side.Value = SASide.None;
            Parameters.Reset([]);
            TargetParameters.Reset([]);
            PreviewData.Load(new());
            PktSettings.Load(new());
        }

        protected override void SaveExtra(JsonObject file)
        {
            var extra = new Extra(Side.Value.ToString(), [.. Parameters.Models],
                PreviewData.Snapshot(), [.. TargetParameters.Models], PktSettings.Snapshot());

            var entries = (JsonObject)JsonSerializer.SerializeToNode(extra)!;
            foreach (var (name, value) in entries) file[name] = value?.DeepClone();
        }

        protected override Action<Action> ReadExtra(string text)
        {
            var extra = JsonSerializer.Deserialize<Extra>(text)!;
            // check the parameters before the old graph is removed
            new ParametersVm().Reset(extra.Parameters ?? []);

            return restore =>
            {
                Parameters.Reset(extra.Parameters ?? []);
                TargetParameters.Reset(extra.Targets ?? []);
                PreviewData.Load(extra.PreviewData ?? new());   // an old file has none
                PktSettings.Load(extra.Packet ?? new());
                restore();
                Side.Value = Enum.TryParse<SASide>(extra.Side, out var side) ? side : SASide.None;
            };
        }
    }
}