#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct TemplateVariant1 : global::System.IEquatable<TemplateVariant1>
    {
        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType? Type { get; }

        /// <summary>
        /// Values that add up to a total: line items to an invoice total, or a subtotal and tax.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::LlamaParse.SumRuleTemplate? Sum { get; init; }
#else
        public global::LlamaParse.SumRuleTemplate? Sum { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sum))]
#endif
        public bool IsSum => Sum != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSum(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::LlamaParse.SumRuleTemplate? value)
        {
            value = Sum;
            return IsSum;
        }

        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.SumRuleTemplate PickSum() => Sum is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sum' but the value was {ToString()}.");

        /// <summary>
        /// A field that must have a value wherever a condition holds.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::LlamaParse.RequiredWhenRuleTemplate? RequiredWhen { get; init; }
#else
        public global::LlamaParse.RequiredWhenRuleTemplate? RequiredWhen { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RequiredWhen))]
#endif
        public bool IsRequiredWhen => RequiredWhen != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRequiredWhen(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::LlamaParse.RequiredWhenRuleTemplate? value)
        {
            value = RequiredWhen;
            return IsRequiredWhen;
        }

        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.RequiredWhenRuleTemplate PickRequiredWhen() => RequiredWhen is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RequiredWhen' but the value was {ToString()}.");

        /// <summary>
        /// A field whose every value is a valid named format, or matches a pattern.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::LlamaParse.FormatRuleTemplate? Format { get; init; }
#else
        public global::LlamaParse.FormatRuleTemplate? Format { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Format))]
#endif
        public bool IsFormat => Format != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFormat(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::LlamaParse.FormatRuleTemplate? value)
        {
            value = Format;
            return IsFormat;
        }

        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.FormatRuleTemplate PickFormat() => Format is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Format' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TemplateVariant1(global::LlamaParse.SumRuleTemplate value) => new TemplateVariant1((global::LlamaParse.SumRuleTemplate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::LlamaParse.SumRuleTemplate?(TemplateVariant1 @this) => @this.Sum;

        /// <summary>
        ///
        /// </summary>
        public TemplateVariant1(global::LlamaParse.SumRuleTemplate? value)
        {
            Sum = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TemplateVariant1 FromSum(global::LlamaParse.SumRuleTemplate? value) => new TemplateVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TemplateVariant1(global::LlamaParse.RequiredWhenRuleTemplate value) => new TemplateVariant1((global::LlamaParse.RequiredWhenRuleTemplate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::LlamaParse.RequiredWhenRuleTemplate?(TemplateVariant1 @this) => @this.RequiredWhen;

        /// <summary>
        ///
        /// </summary>
        public TemplateVariant1(global::LlamaParse.RequiredWhenRuleTemplate? value)
        {
            RequiredWhen = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TemplateVariant1 FromRequiredWhen(global::LlamaParse.RequiredWhenRuleTemplate? value) => new TemplateVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TemplateVariant1(global::LlamaParse.FormatRuleTemplate value) => new TemplateVariant1((global::LlamaParse.FormatRuleTemplate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::LlamaParse.FormatRuleTemplate?(TemplateVariant1 @this) => @this.Format;

        /// <summary>
        ///
        /// </summary>
        public TemplateVariant1(global::LlamaParse.FormatRuleTemplate? value)
        {
            Format = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TemplateVariant1 FromFormat(global::LlamaParse.FormatRuleTemplate? value) => new TemplateVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public TemplateVariant1(
            global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType? type,
            global::LlamaParse.SumRuleTemplate? sum,
            global::LlamaParse.RequiredWhenRuleTemplate? requiredWhen,
            global::LlamaParse.FormatRuleTemplate? format
            )
        {
            Type = type;

            Sum = sum;
            RequiredWhen = requiredWhen;
            Format = format;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Format as object ??
            RequiredWhen as object ??
            Sum as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Sum?.ToString() ??
            RequiredWhen?.ToString() ??
            Format?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSum && !IsRequiredWhen && !IsFormat || !IsSum && IsRequiredWhen && !IsFormat || !IsSum && !IsRequiredWhen && IsFormat;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::LlamaParse.SumRuleTemplate, TResult>? sum = null,
            global::System.Func<global::LlamaParse.RequiredWhenRuleTemplate, TResult>? requiredWhen = null,
            global::System.Func<global::LlamaParse.FormatRuleTemplate, TResult>? format = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sum is { } __value0 && sum != null)
            {
                return sum(__value0);
            }
            else if (RequiredWhen is { } __value1 && requiredWhen != null)
            {
                return requiredWhen(__value1);
            }
            else if (Format is { } __value2 && format != null)
            {
                return format(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::LlamaParse.SumRuleTemplate>? sum = null,

            global::System.Action<global::LlamaParse.RequiredWhenRuleTemplate>? requiredWhen = null,

            global::System.Action<global::LlamaParse.FormatRuleTemplate>? format = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sum is { } __value0)
            {
                sum?.Invoke(__value0);
            }
            else if (RequiredWhen is { } __value1)
            {
                requiredWhen?.Invoke(__value1);
            }
            else if (Format is { } __value2)
            {
                format?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::LlamaParse.SumRuleTemplate>? sum = null,
            global::System.Action<global::LlamaParse.RequiredWhenRuleTemplate>? requiredWhen = null,
            global::System.Action<global::LlamaParse.FormatRuleTemplate>? format = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sum is { } __value0)
            {
                sum?.Invoke(__value0);
            }
            else if (RequiredWhen is { } __value1)
            {
                requiredWhen?.Invoke(__value1);
            }
            else if (Format is { } __value2)
            {
                format?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Sum,
                typeof(global::LlamaParse.SumRuleTemplate),
                RequiredWhen,
                typeof(global::LlamaParse.RequiredWhenRuleTemplate),
                Format,
                typeof(global::LlamaParse.FormatRuleTemplate),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(TemplateVariant1 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::LlamaParse.SumRuleTemplate?>.Default.Equals(Sum, other.Sum) &&
                global::System.Collections.Generic.EqualityComparer<global::LlamaParse.RequiredWhenRuleTemplate?>.Default.Equals(RequiredWhen, other.RequiredWhen) &&
                global::System.Collections.Generic.EqualityComparer<global::LlamaParse.FormatRuleTemplate?>.Default.Equals(Format, other.Format)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TemplateVariant1 obj1, TemplateVariant1 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TemplateVariant1>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TemplateVariant1 obj1, TemplateVariant1 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TemplateVariant1 o && Equals(o);
        }
    }
}
