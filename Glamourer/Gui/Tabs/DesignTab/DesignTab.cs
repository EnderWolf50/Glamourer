using Dalamud.Interface.ImGuiNotification;
using Dalamud.Interface.Utility;
using Glamourer.Designs;
using Glamourer.Interop;
using Dalamud.Bindings.ImGui;
using OtterGui.Classes;
using OtterGui.Widgets;

namespace Glamourer.Gui.Tabs.DesignTab;

public class DesignTab(DesignFileSystemSelector _selector, DesignPanel _panel, ImportService _importService, DesignManager _manager)
    : ITab
{
    public ReadOnlySpan<byte> Label
        => Loc.U8("Designs###Designs");

    public void DrawContent()
    {
        _selector.Draw();
        if (_importService.CreateCharaTarget(out var designBase, out var name))
        {
            var newDesign = _manager.CreateClone(designBase, name, true);
            Glamourer.Messager.NotificationMessage(Loc.F("Imported Anamnesis .chara file {0} as new design {1}", name, newDesign.Name), NotificationType.Success, false);
        }

        ImGui.SameLine();
        _panel.Draw();
        _importService.CreateCharaSource();
    }
}
