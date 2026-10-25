namespace Jianxia2.BusinessHost.ActiveSkills;

internal readonly record struct NativeLinearPoint(float X,float Y);

// Finite numeric subset of GS GameScriptFuns[98], 0xe5657e..0xe5699e.
// Not a Lua interpreter: conversion/metamethod/allocation failures are excluded.
internal static class NativeLinearValue
{
    internal static float? Evaluate(double input,ReadOnlySpan<NativeLinearPoint> points)
    {
        float x=(float)input;
        if(!double.IsFinite(input)||!float.IsFinite(x)||points.Length>32)
            throw new InvalidDataException("native_linear_finite_budget");
        foreach(var point in points)
            if(!float.IsFinite(point.X)||!float.IsFinite(point.Y))
                throw new InvalidDataException("native_linear_finite_point");
        // Native scans adjacent pairs in order: it neither sorts nor clamps.
        // Zero/one-point tables have no pair and return nil, even on equality.
        for(int i=0;i<points.Length-1;i++)
        {
            var left=points[i];var right=points[i+1];
            if(left.X>=x&&x>=left.X)return left.Y;
            if(right.X>=x&&x>=right.X)return right.Y;
            if(x>left.X&&right.X>x)
            {
                // Preserve subss/subss/divss/subss/mulss/addss order and
                // binary32 rounding; do not replace with double/FMA/ratio-first.
                float dy=right.Y-left.Y;
                float dx=right.X-left.X;
                float slope=dy/dx;
                float offset=x-left.X;
                float product=offset*slope;
                return product+left.Y;
            }
        }
        return null;
    }
}
