using System;

namespace Forgelum.Pathfinder.Core.Components;

public readonly struct Key : IEquatable<Key>
{
    public string Value { get; init; }

    public Key() => Value = Guid.NewGuid().ToString("N");

    private Key(string? value)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(value, nameof(value));

        Value = value;
    }

    public bool IsEmpty => string.IsNullOrEmpty(Value);

    public override string ToString() => Value;

    public static implicit operator string(Key key) => key.Value;

    public static implicit operator Key(string? value) => new(value);

    public override bool Equals(object? obj) =>
        obj is Key other && Equals(other);

    public bool Equals(Key other) =>
        string.Equals(Value, other.Value, StringComparison.Ordinal);

    public override int GetHashCode() =>
        Value != null ? Value.GetHashCode(StringComparison.Ordinal) : 0;

    public static bool operator ==(Key left, Key right) =>
        left.Equals(right);

    public static bool operator !=(Key left, Key right) =>
        !left.Equals(right);
}