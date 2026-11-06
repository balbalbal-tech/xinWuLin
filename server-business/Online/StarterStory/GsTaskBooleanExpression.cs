using System.Globalization;

namespace Jianxia2.BusinessHost.StarterStory;

// Pure semantic module; task-flow use requires trusted source-binding opt-in.
// Verified embedded Lua4 logical precedence is equal and left associative.
// Inputs must be existing trusted compiled, read-only boolean condition leaves;
// this is not a Lua interpreter, mutation plan, or source capability discovery.
internal sealed class GsTaskBooleanExpression
{
    internal const int MaximumCharacters = 512, MaximumReferences = 32, MaximumGroupDepth = 16;
    private readonly Node? root;
    internal string SourceExpression { get; }
    internal IReadOnlyList<StarterStoryCondition> ReferencedConditions { get; }
    private GsTaskBooleanExpression(string source, Node? root, StarterStoryCondition[] references)
    { SourceExpression = source; this.root = root; ReferencedConditions = Array.AsReadOnly(references); }

    internal static GsTaskBooleanExpression Compile(string? source,
        IReadOnlyDictionary<int, StarterStoryCondition> compiledConditions)
    {
        if (source is null) throw Invalid("missing_cell");
        if (source.Length > MaximumCharacters) throw Invalid("character_budget");
        ArgumentNullException.ThrowIfNull(compiledConditions);
        if (compiledConditions.Count > 4096) throw Invalid("definition_budget");
        // Explicit empty source cells have the source's true identity; absent cells do not.
        if (source.Length == 0) return new(source, null, []);
        var parser = new Parser(source, compiledConditions);
        Node root = parser.Sequence(0);
        if (!parser.AtEnd) throw Invalid("trailing_token");
        return new(source, root, parser.References.ToArray());
    }

    // Caller owns the immutable authoritative read context. Exceptions propagate;
    // they are never converted to successful truth or hidden through a fallback.
    internal bool Evaluate(Func<StarterStoryCondition, bool> evaluateLeaf)
    {
        ArgumentNullException.ThrowIfNull(evaluateLeaf);
        return root?.Evaluate(evaluateLeaf) ?? true;
    }

    private abstract record Node { internal abstract bool Evaluate(Func<StarterStoryCondition, bool> leaf); }
    private sealed record Leaf(StarterStoryCondition Condition) : Node
    { internal override bool Evaluate(Func<StarterStoryCondition, bool> leaf) => leaf(Condition); }
    private sealed record Binary(bool IsAnd, Node Left, Node Right) : Node
    {
        internal override bool Evaluate(Func<StarterStoryCondition, bool> leaf) => IsAnd
            ? Left.Evaluate(leaf) && Right.Evaluate(leaf)
            : Left.Evaluate(leaf) || Right.Evaluate(leaf);
    }
    private sealed class Parser(string source, IReadOnlyDictionary<int, StarterStoryCondition> definitions)
    {
        private int cursor;
        private readonly HashSet<int> seen = [];
        internal List<StarterStoryCondition> References { get; } = [];
        internal bool AtEnd => cursor == source.Length;
        internal Node Sequence(int depth)
        {
            Node current = Operand(depth);
            // Deliberate left fold. C# boolean precedence must NOT parse source text.
            while (!AtEnd && source[cursor] != ')')
            {
                char op = source[cursor++];
                if (op is not ('&' or '|')) throw Invalid("unsupported_operator");
                current = new Binary(op == '&', current, Operand(depth));
            }
            return current;
        }
        private Node Operand(int depth)
        {
            if (AtEnd) throw Invalid("missing_operand");
            if (source[cursor] == '(')
            {
                if (depth >= MaximumGroupDepth) throw Invalid("group_budget");
                cursor++;
                Node group = Sequence(depth + 1);
                if (AtEnd || source[cursor++] != ')') throw Invalid("missing_close_group");
                return group;
            }
            int start = cursor;
            while (!AtEnd && char.IsAsciiDigit(source[cursor])) cursor++;
            string text = source[start..cursor];
            if (text.Length == 0 || !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int id) ||
                id <= 0 || id.ToString(CultureInfo.InvariantCulture) != text) throw Invalid("reference_domain");
            if (!seen.Add(id)) throw Invalid("duplicate_reference");
            if (References.Count == MaximumReferences) throw Invalid("reference_budget");
            // Validate every branch before execution. A true OR branch cannot hide
            // unresolved, unsupported or source-ID-mismatched definitions.
            if (!definitions.TryGetValue(id, out var condition) || condition is null || condition.SourceId != id)
                throw Invalid("reference_missing_or_mismatched");
            if (condition.Kind is not (StarterStoryConditionKind.MinimumLevel or StarterStoryConditionKind.TaskVariableEquals or
                StarterStoryConditionKind.TaskVariableGreaterThan or StarterStoryConditionKind.TaskVariableComparison or StarterStoryConditionKind.NoPlayerRoute or
                StarterStoryConditionKind.PreviousTaskComplete or StarterStoryConditionKind.SpecifiedTaskComplete or StarterStoryConditionKind.SpecifiedTaskNotTaken or
                StarterStoryConditionKind.PlayerSex or StarterStoryConditionKind.SourceEquipment or StarterStoryConditionKind.SourceItemAvailability)) throw Invalid("leaf_unsupported");
            References.Add(condition);
            return new Leaf(condition);
        }
    }
    private static InvalidDataException Invalid(string code) => new("task_boolean_expression_" + code);
}
