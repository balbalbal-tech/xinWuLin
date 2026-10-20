using System.Globalization;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW help snapshot plus explicit one-shot portal walking. Map identity is the current admitted 44/42 projection;
// names/endpoints use the same original-worlddb policy data as Host portals.
public sealed record MobileMapTravelGuideSnapshot(MobileMapPresentation Map, bool CrossMapNegotiated,
    string? CurrentMapName, string? TargetMapName, MobileWalkPortal? Portal)
{
    // NEW negotiated camp help: initial layout only, never a live target position.
    public bool EnduranceCampHint { get; init; }
    // Current local movement projection, never the immutable entry position or
    // a claimed server-confirmed position. Null means guidance must stay unknown.
    public Vector3f? CampGuidePosition { get; init; }

    public string DescribeCampDirection()
    {
        if (!EnduranceCampHint || Map.InstanceGuid.MapId != 8) return "";
        const double landmarkX = 63.5, landmarkZ = 11.5;
        string text = "找测试怪：营地入口参考点 X 63.5 / Z 11.5\n";
        if (CampGuidePosition is not { } position || !float.IsFinite(position.X) || !float.IsFinite(position.Z))
            return text + "当前移动位置未确认，暂不计算距离；请入场后刷新指引。\n";
        double dx = landmarkX - position.X, dz = landmarkZ - position.Z;
        double distance = Math.Sqrt(dx * dx + dz * dz);
        string Number(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);
        string Axis(string axis, double delta) => Math.Abs(delta) < 0.5
            ? axis + " 已接近参考值"
            : axis + (delta > 0 ? " 增大约 " : " 减小约 ") + Number(Math.Abs(delta));
        text += "当前位置（本机预测）：X " + Number(position.X) + " / Z " + Number(position.Z) +
            "；距参考点直线约 " + Number(distance) + " 米。\n";
        text += distance <= 2
            ? "你已在入口参考点附近。关闭说明后查看周围测试怪；附近不代表仍有存活目标。\n"
            : "对照右上角坐标：" + Axis("X", dx) + "；" + Axis("Z", dz) + "。关闭说明后点击可走地面靠近，再打开刷新。\n";
        return text + "数值不是屏幕方向或可通行路线；参考点不是怪物实时位置。指引仅在打开或刷新时更新，不会自动移动。\n\n";
    }

    public static MobileMapTravelGuideSnapshot Create(MobileMapPresentation map, bool crossMapNegotiated)
    {
        if (map.InstanceGuid.MapId is not (25 or 8)) return new(map, crossMapNegotiated, null, null, null);
        var portal = MobileWalkPortal.ForMap(map.InstanceGuid.MapId);
        string[] names = portal.Name.Split('-', 2);
        // Do not invent a map name if the pinned finite source contract changes.
        if (portal.SourceMapId != map.InstanceGuid.MapId || names.Length != 2 || names.Any(string.IsNullOrWhiteSpace))
            return new(map, crossMapNegotiated, null, null, null);
        return new(map, crossMapNegotiated, names[0], names[1], portal);
    }
    public string Describe()
    {
        string text = DescribeCampDirection() + "地图与返回说明（NEW）\n当前地图：" +
            (CurrentMapName ?? "名称尚未开放") + "（" + Map.InstanceGuid.MapId.ToString(CultureInfo.InvariantCulture) + "）\n";
        if (!CrossMapNegotiated)
            text += "当前会话未启用跨图。请使用匹配的跨图测试入口重新连接；本说明不会开启地图。\n";
        else if (Portal is not { } portal || TargetMapName is null)
            text += "当前地图的门户说明尚未开放，不能据此确认可前往的地图。\n";
        else
            text += "当前会话支持跨图；切换仍由服务器最终校验。\n前往" + TargetMapName + "：走近“" + portal.Name + "”。\n门户 X " +
                portal.X.ToString("0.###", CultureInfo.InvariantCulture) + " / Z " + portal.Z.ToString("0.###", CultureInfo.InvariantCulture) +
                "，触发半径 " + MobileWalkPortal.ActivationRadius.ToString(CultureInfo.InvariantCulture) + "。\n";
        if (EnduranceCampHint && Map.InstanceGuid.MapId == 8)
            text += "NEW耐打测试营地：入口附近新增28只耐打测试怪，相邻约5–6米；最近初始坐标 X 63.5 / Z 11.5，距传送落点约5.7米。初始分布区域 X 38.5–71.5 / Z 5.5–33.5，原目标28732保持原位，总计29只。\n对照右上角自身坐标走近并停稳。点击目标选中，再点同一目标可普通攻击；技能用K选择，关闭后按1。\n这是临时测试布置，不是原版刷怪配置或怪物实时坐标；攻击结果由服务器确认。\n";
        return text + "这里只提供25↔8原门户说明，不提供其他地图传送。\n返回角色列表：先关闭对话，再用系统→角色列表（或 Esc）；这不会把角色传回城。\n打开或刷新说明不会移动。仅点击“步行至本图门户”才提交一次真实寻路；不可达时不会直线穿越，不会瞬移或跨图后继续寻路。";
    }
}

public sealed partial class MobileBootstrapClient
{
    // One explicit click = one existing path operation. No arrival callback,
    // transfer request, timer or persistent travel intent is introduced here.
    // Replacing movement, death and scope retirement retain their normal fences.
    public bool RequestWalkToCurrentPortal(MobileMapPresentation expectedMap)
    {
        var guide = ReadMapTravelGuide();
        if (guide is not { CrossMapNegotiated: true, Portal: { } portal } ||
            guide.Map != expectedMap || guide.Map.InstanceGuid.MapId is not (25 or 8) ||
            portal.SourceMapId != guide.Map.InstanceGuid.MapId || !MultiCornerPathAccepted ||
            RepeatedPath is not { CanClick: true } || !CanUseLocalPath()) return false;
        // The endpoint is the exact shared source portal, never its target-map spawn.
        // RequestRepeatedPath validates the complete navigation route before replacing
        // an existing operation, and queues only the normal movement packet batch.
        return RequestRepeatedPath(new((float)portal.X, 0, (float)portal.Z));
    }

    public MobileMapTravelGuideSnapshot? ReadMapTravelGuide()
    {
        // Successful AuthResult must match the exact RuntimeMode before selection
        // can establish this owner. Thus EnableCrossMap is used only behind the
        // live authenticated 44/42/82 chain, never as proof from a local flag alone.
        if (!WorldOwnerCurrent || Phase != MobileBootstrapPhase.InMap || !Connection.Connected ||
            EnteredMap is not { } entered || Presentation is not { Entered: true, Map: { } map, Hero: { } hero } ||
            map.FacadeId != InstanceId || map.ConnectionGeneration != ConnectionGeneration || map.ScopeEpoch != ScopeEpoch ||
            map.InstanceGuid != entered.InstanceGuid || hero.Guid != HeroGuid) return null;
        return MobileMapTravelGuideSnapshot.Create(map, EnableCrossMap && map.PortalTravel) with
        {
            EnduranceCampHint = CanUseBladeRootEnduranceCamp && map.InstanceGuid.MapId == 8,
            CampGuidePosition = CanUseBladeRootEnduranceCamp && map.InstanceGuid.MapId == 8 && TransitionMotion is null &&
                hero.InstanceGuid == map.InstanceGuid && Presentation.ContainsCreation(hero.Guid, hero) &&
                RepeatedPath is { IsRetired: false } path && path.HeroGuid == hero.Guid
                ? path.Motion.Position : null
        };
    }
}
