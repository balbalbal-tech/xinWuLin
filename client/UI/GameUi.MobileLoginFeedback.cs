using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // Current selector highlight only; never a server-owned character assertion.
    public uint MobileSelectedCharacter => Page == "characters" ? _sourceSelectedCharacter : 0;
    public void ClearMobileLoginNotice()
    {
        if (Page == "characters" && _sourceNotice is not null && GodotObject.IsInstanceValid(_sourceNotice))
            _sourceNotice.Visible = false;
    }
}
