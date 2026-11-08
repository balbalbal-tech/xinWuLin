namespace Jianxia2.Client.UI;

// NEW read-only direction projection, matching the existing big-map axis
// reflection. Unknown heading is hidden, never inferred from motion or target.
public static class ConfiguredMinimapFacing
{
    public static bool TryProject(float? renderedYaw,out float rotation)
    {
        rotation=0;
        if(renderedYaw is not float yaw||!float.IsFinite(yaw))return false;
        double angle=-(double)yaw%Math.Tau;
        if(angle>=Math.PI)angle-=Math.Tau;
        if(angle< -Math.PI)angle+=Math.Tau;
        rotation=(float)angle;return true;
    }
}
