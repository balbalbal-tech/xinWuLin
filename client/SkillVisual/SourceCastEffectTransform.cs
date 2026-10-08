using Godot;

namespace Jianxia2.Client.SkillVisual;

/// <summary>Bounded OnSfxLoadFinish transform path, pinned by SourceCastEffectBinding.CodePin.
/// Unity to Godot is reflection H=diag(1,1,-1): vectors H*v, rotations H*R*H.
/// Unity Euler uses Z then X then Y, hence Ry*Rx*Rz, never Godot's default Euler order.
/// No automatic camera/mesh +60 degree amendment belongs in this boundary.</summary>
public static class SourceCastEffectTransform
{
    public static Vector3 ReadFactoryScale(Node3D visual, Vector3? authored)
    {
        if (authored is { } exact)
        {
            if (!exact.IsFinite()) throw new InvalidOperationException("invalid_source_root_scale");
            return exact;
        }
        // Godot decomposes mixed-sign scales into a different rotation. Without source
        // metadata only a canonical, nonnegative diagonal factory basis proves the scale.
        var basis = visual.Basis;
        var scale = new Vector3(basis.X.X, basis.Y.Y, basis.Z.Z);
        if (!scale.IsFinite() || scale.X < 0 || scale.Y < 0 || scale.Z < 0
            || !basis.IsEqualApprox(Basis.Identity.Scaled(scale)))
            throw new InvalidOperationException("source_root_scale_metadata_required");
        return scale;
    }
    public static Vector3 ConvertVector(Vector3 v) => new(v.X, v.Y, -v.Z);
    public static Basis ConvertQuaternion(Quaternion q)
    {
        if (!q.IsFinite() || Mathf.Abs(q.LengthSquared() - 1) > .001f)
            throw new InvalidOperationException("invalid_source_rotation");
        return new Basis(new Quaternion(-q.X, -q.Y, q.Z, q.W));
    }
    public static Basis Euler(Vector3 degrees)
    {
        var r = degrees * (Mathf.Pi / 180f);
        return new Basis(Vector3.Up, -r.Y) * new Basis(Vector3.Right, -r.X) * new Basis(Vector3.Back, r.Z);
    }
    public static bool Finite(SourceCastEffectBinding b) => b.DurationMs >= 0 && b.DelayMs >= 0
        && float.IsFinite(b.Scale) && b.Offset.IsFinite() && b.Rotation.IsFinite() && float.IsFinite(b.DirectionalOffset);
    // Unity Vector3 equality compares squared distance against kEpsilon*kEpsilon.
    public static bool HasAuthoredRotation(Vector3 euler) => euler.LengthSquared() >= 9.99999944e-11f;
    public static bool NeedsPose(SourceCastEffectBinding b) => (!b.NoRotation && HasAuthoredRotation(b.Rotation)) || b.DirectionalOffset != 0;
    public static void Apply(Node3D visual, SourceCastEffectBinding b, Vector3 capturedPosition,
        SourceCastEffectPlayer.Pose? pose, Vector3 localScale)
    {
        if (!Finite(b) || !localScale.IsFinite() || !capturedPosition.IsFinite()) throw new InvalidOperationException("invalid_transform");
        if (NeedsPose(b) && (pose is null || !pose.UnityDirectionReal.IsFinite())) throw new InvalidOperationException("invalid_source_pose");
        // Rotation is assigned in world coordinates for these two branches. For zero authored
        // Euler, source resets LOCAL rotation; a following effect thus inherits its socket.
        if (b.NoRotation) SetWorldRotation(visual, Basis.Identity, localScale);
        else if (HasAuthoredRotation(b.Rotation))
        {
            var euler = b.Rotation;
            if (pose!.UnityDirectionReal.X < 0) euler.X = -euler.X;
            SetWorldRotation(visual, Euler(euler) * ConvertQuaternion(pose.UnityRotationReal), localScale);
        }
        else visual.Basis = Basis.Identity.Scaled(localScale);
        Vector3 direction = pose?.UnityDirectionReal ?? Vector3.Zero;
        // Unity Vector3.normalized returns zero for magnitude <= 1e-5.
        float magnitude = direction.Length();
        if (!float.IsFinite(magnitude)) throw new InvalidOperationException("unsupported_direction_magnitude");
        direction = magnitude > .00001f ? direction / magnitude : Vector3.Zero;
        visual.GlobalPosition = capturedPosition + ConvertVector(b.Offset + direction * b.DirectionalOffset);
        // This deliberately discards BOTH offsets. It is the final source assignment, not a
        // local-offset interpretation inferred from the field name.
        if (b.Follow) visual.Position = Vector3.Zero;
        if (!visual.GlobalBasis.IsFinite() || !visual.GlobalPosition.IsFinite())
            throw new InvalidOperationException("nonfinite_effect_transform");
        // Root scalar replacement and component scaling have distinct contracts. The caller
        // admits only registry-proven root-only scale, so no missing SetScale is silently skipped.
    }
    public static void SetWorldRotation(Node3D visual, Basis worldRotation, Vector3 localScale)
    {
        var parent = visual.GetParentNode3D();
        var basis = parent?.GlobalBasis ?? Basis.Identity;
        // Unity/Godot decomposition under shear, mirrored or nonuniform ancestors is not
        // established here. Do not silently approximate it with Orthonormalized().
        float sx = basis.X.Length(), sy = basis.Y.Length(), sz = basis.Z.Length();
        if (!basis.IsFinite() || !float.IsFinite(sx) || !float.IsFinite(sy) || !float.IsFinite(sz) || sx < .000001f || Mathf.Abs(sx-sy) > .00001f * sx
            || Mathf.Abs(sx-sz) > .00001f * sx || basis.Determinant() <= 0
            || Mathf.Abs(basis.X.Dot(basis.Y)) > .00001f*sx*sx
            || Mathf.Abs(basis.X.Dot(basis.Z)) > .00001f*sx*sx
            || Mathf.Abs(basis.Y.Dot(basis.Z)) > .00001f*sx*sx)
            throw new InvalidOperationException("unsupported_parent_transform");
        var parentRotation = basis.Orthonormalized();
        // Multiply columns by signed local scale; avoid decomposition of negative authored
        // scale on every update (which can move the sign into a different Euler rotation).
        visual.Basis = parentRotation.Transposed() * worldRotation * Basis.Identity.Scaled(localScale);
        if (!visual.GlobalBasis.IsFinite()) throw new InvalidOperationException("nonfinite_effect_transform");
    }
}
