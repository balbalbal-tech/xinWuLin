using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Loader;
using System.Text.Json;
internal static class InspectSlot3Il
{
    private static int Main(string[] args)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(args[0]))!;
        AssemblyLoadContext.Default.Resolving += (_, name) => AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory, name.Name + ".dll"));
        Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
        Type type = assembly.GetType("Jianxia2.Server.GS.Slot3AttributeCaller.Recovered_Slot3AttributeCaller", true)!;
        var opcodes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!).ToDictionary(o => unchecked((ushort)o.Value));
        List<object> methods = [];
        foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly).OrderBy(m => m.Name))
        {
            MethodBody body = method.GetMethodBody()!; byte[] il = body.GetILAsByteArray()!; List<object> instructions = [];
            for (int i = 0; i < il.Length;)
            {
                int offset = i; ushort code = il[i++]; if (code == 0xfe) code = (ushort)(0xfe00 | il[i++]); OpCode op = opcodes[code];
                int length = op.OperandType switch { OperandType.InlineNone => 0, OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1, OperandType.InlineVar => 2, OperandType.InlineI8 or OperandType.InlineR => 8, OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, i), _ => 4 };
                string operand = Convert.ToHexString(il.AsSpan(i, length));
                if (op.OperandType is OperandType.InlineMethod or OperandType.InlineField or OperandType.InlineType or OperandType.InlineTok)
                { MemberInfo member = method.Module.ResolveMember(BitConverter.ToInt32(il, i))!; operand = (member.DeclaringType?.FullName ?? "") + "::" + member.ToString(); }
                else if (op.OperandType == OperandType.InlineString) operand = method.Module.ResolveString(BitConverter.ToInt32(il, i));
                instructions.Add(new { offset, opcode = op.Name, operand }); i += length;
            }
            methods.Add(new { method = method.ToString(), body.InitLocals, body.MaxStackSize, locals = body.LocalVariables.Select(l => new { type = l.LocalType.ToString(), l.IsPinned }).ToArray(), instructions });
        }
        Console.WriteLine(JsonSerializer.Serialize(methods, new JsonSerializerOptions { WriteIndented = true })); return 0;
    }
}
