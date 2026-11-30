namespace Glamourer.Gui.Tabs.DesignTab;

public enum RenameField
{
    None,
    RenameSearchPath,
    RenameData,
    BothSearchPathPrio,
    BothDataPrio,
}

public static class RenameFieldExtensions
{
    public static (string Name, string Desc) GetData(this RenameField value)
        => value switch
        {
            RenameField.None             => (Loc.T("None"), Loc.T("Show no rename fields in the context menu for designs.")),
            RenameField.RenameSearchPath => (Loc.T("Search Path"), Loc.T("Show only the search path / move field in the context menu for designs.")),
            RenameField.RenameData       => (Loc.T("Design Name"), Loc.T("Show only the design name field in the context menu for designs.")),
            RenameField.BothSearchPathPrio => (Loc.T("Both (Focus Search Path)"),
                Loc.T("Show both rename fields in the context menu for designs, but put the keyboard cursor on the search path field.")),
            RenameField.BothDataPrio => (Loc.T("Both (Focus Design Name)"),
                Loc.T("Show both rename fields in the context menu for designs, but put the keyboard cursor on the design name field")),
            _ => (string.Empty, string.Empty),
        };
}
