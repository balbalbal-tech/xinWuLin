namespace Jianxia2.SourceComponents;
public static class BlueCastType15Gate
{
    // Reached6a13db after original type dispatch (types15/16), not a generic skill admission.
    // Inline the existing4d48e2(actor,8) flag read; true only reaches6a143c.
    public static bool ContinuesReached6a13db(Func<int> readActorFlags1448)
        =>(readActorFlags1448()&8)==0;
}
