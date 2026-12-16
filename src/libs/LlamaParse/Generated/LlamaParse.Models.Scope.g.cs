#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Where the role is held.
    /// </summary>
    public readonly partial struct Scope : global::System.IEquatable<Scope>
    {
        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.GrantScopeDiscriminatorType? Type { get; }

        /// <summary>
        /// A grant held on an organization, which covers its projects as its role allows.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::LlamaParse.OrganizationScope? Organization { get; init; }
#else
        public global::LlamaParse.OrganizationScope? Organization { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Organization))]
#endif
        public bool IsOrganization => Organization != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganization(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::LlamaParse.OrganizationScope? value)
        {
            value = Organization;
            return IsOrganization;
        }

        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.OrganizationScope PickOrganization() => Organization is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Organization' but the value was {ToString()}.");

        /// <summary>
        /// A grant held on one project.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::LlamaParse.ProjectScope? Project { get; init; }
#else
        public global::LlamaParse.ProjectScope? Project { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Project))]
#endif
        public bool IsProject => Project != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProject(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::LlamaParse.ProjectScope? value)
        {
            value = Project;
            return IsProject;
        }

        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.ProjectScope PickProject() => Project is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Project' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Scope(global::LlamaParse.OrganizationScope value) => new Scope((global::LlamaParse.OrganizationScope?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::LlamaParse.OrganizationScope?(Scope @this) => @this.Organization;

        /// <summary>
        ///
        /// </summary>
        public Scope(global::LlamaParse.OrganizationScope? value)
        {
            Organization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Scope FromOrganization(global::LlamaParse.OrganizationScope? value) => new Scope(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Scope(global::LlamaParse.ProjectScope value) => new Scope((global::LlamaParse.ProjectScope?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::LlamaParse.ProjectScope?(Scope @this) => @this.Project;

        /// <summary>
        ///
        /// </summary>
        public Scope(global::LlamaParse.ProjectScope? value)
        {
            Project = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Scope FromProject(global::LlamaParse.ProjectScope? value) => new Scope(value);

        /// <summary>
        ///
        /// </summary>
        public Scope(
            global::LlamaParse.GrantScopeDiscriminatorType? type,
            global::LlamaParse.OrganizationScope? organization,
            global::LlamaParse.ProjectScope? project
            )
        {
            Type = type;

            Organization = organization;
            Project = project;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Project as object ??
            Organization as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Organization?.ToString() ??
            Project?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOrganization && !IsProject || !IsOrganization && IsProject;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::LlamaParse.OrganizationScope, TResult>? organization = null,
            global::System.Func<global::LlamaParse.ProjectScope, TResult>? project = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Organization is { } __value0 && organization != null)
            {
                return organization(__value0);
            }
            else if (Project is { } __value1 && project != null)
            {
                return project(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::LlamaParse.OrganizationScope>? organization = null,

            global::System.Action<global::LlamaParse.ProjectScope>? project = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Organization is { } __value0)
            {
                organization?.Invoke(__value0);
            }
            else if (Project is { } __value1)
            {
                project?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::LlamaParse.OrganizationScope>? organization = null,
            global::System.Action<global::LlamaParse.ProjectScope>? project = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Organization is { } __value0)
            {
                organization?.Invoke(__value0);
            }
            else if (Project is { } __value1)
            {
                project?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Organization,
                typeof(global::LlamaParse.OrganizationScope),
                Project,
                typeof(global::LlamaParse.ProjectScope),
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
        public bool Equals(Scope other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::LlamaParse.OrganizationScope?>.Default.Equals(Organization, other.Organization) &&
                global::System.Collections.Generic.EqualityComparer<global::LlamaParse.ProjectScope?>.Default.Equals(Project, other.Project)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Scope obj1, Scope obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Scope>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Scope obj1, Scope obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Scope o && Equals(o);
        }
    }
}
