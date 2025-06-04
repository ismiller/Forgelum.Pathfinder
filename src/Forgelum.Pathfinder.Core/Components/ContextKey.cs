using System;

namespace Forgelum.Pathfinder.Core.Components;

public readonly struct ContextKey : IEquatable<ContextKey>
{
    public string Value { get; init; }

    public ContextKey() => Value = Guid.NewGuid().ToString("N");

    private ContextKey(string? value)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(value, nameof(value));

        Value = value;
    }

    public bool IsEmpty => string.IsNullOrEmpty(Value);

    public override string ToString() => Value;

    public static implicit operator string(ContextKey key) => key.Value;

    public static implicit operator ContextKey(string? value) => new(value);

    public override bool Equals(object? obj) =>
        obj is ContextKey other && Equals(other);

    public bool Equals(ContextKey other) =>
        string.Equals(Value, other.Value, StringComparison.Ordinal);

    public override int GetHashCode() =>
        Value != null ? Value.GetHashCode(StringComparison.Ordinal) : 0;

    public static bool operator ==(ContextKey left, ContextKey right) =>
        left.Equals(right);

    public static bool operator !=(ContextKey left, ContextKey right) =>
        !left.Equals(right);
}