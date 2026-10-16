using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public void ShowMobileReconnect(bool failed)
    {
        CloseModal(); _modal.Visible = true;
        var shade = new ColorRect { Color = new Color(0, 0, 0, .65f) }; _modal.AddChild(shade); Ui.Fill(shade);
        var panel = Ui.Panel(_modal, Vector2.Zero, new Vector2(520, 280));
        Ui.Anchor(panel, LayoutPreset.Center, new Vector2(-260, -140), new Vector2(260, 140));
        var column = Ui.Column(panel, 14);
        Title(column, failed ? "重连未完成" : "正在重新连接", failed
            ? "未恢复旧连接或未确认的操作。可再试一次，或返回登录。"
            : "正在重新认证并载入角色，请稍候。未确认的操作不会自动重发。");
        if (failed)
        {
            var retry = Ui.Button("重新连接", () => { CloseModal(); Reconnect?.Invoke(); });
            retry.Name = "MobileReconnectRetry"; column.AddChild(retry);
        }
        var cancel = Ui.Button("返回登录", () => { CloseModal(); Logout?.Invoke(); });
        cancel.Name = "MobileReconnectCancel"; column.AddChild(cancel);
    }
    public void CloseMobileReconnect() => CloseModal();
}
