namespace ReplayMod.UI;

// The studio shortcut ignores stale global IMGUI focus but still yields to an
// active text field or shortcut assignment.
internal static class StudioInputPolicy
{
    internal static bool TextEntryActive(bool selectedActive,bool inputEnabled,bool focused,bool canvasVisible)
        =>selectedActive&&inputEnabled&&focused&&canvasVisible;

    internal static bool CanToggle(bool cleanCapture,bool capturingShortcut,bool assignmentGuard,bool activeTextEntry)
    {
        if(capturingShortcut||assignmentGuard)return false;
        if(cleanCapture)return true;
        return !activeTextEntry;
    }

    internal static bool BlocksReplayActions(bool capturingShortcut,bool assignmentGuard,
        bool activeTextEntry,bool globalImGuiFocus)
        =>capturingShortcut||assignmentGuard||activeTextEntry||globalImGuiFocus;

    internal static bool UsableNativeEvents(bool activeSystem,bool enabledModule)
        =>activeSystem&&enabledModule;
}
