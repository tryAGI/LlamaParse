#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Who holds the role.
    /// </summary>
    public readonly partial struct Principal : global::System.IEquatable<Principal>
    {
        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.GrantPrincipalDiscriminatorType? Type { get; }

        /// <summary>
        /// A user who holds a grant.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::LlamaParse.UserPrincipal? User { get; init; }
#else
        public global::LlamaParse.UserPrincipal? User { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(User))]
#endif
        public bool IsUser => User != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUser(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::LlamaParse.UserPrincipal? value)
        {
            value = User;
            return IsUser;
        }

        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.UserPrincipal PickUser() => User is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'User' but the value was {ToString()}.");

        /// <summary>
        /// A pending invitation that holds a grant until someone accepts it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::LlamaParse.InvitePrincipal? Invite { get; init; }
#else
        public global::LlamaParse.InvitePrincipal? Invite { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Invite))]
#endif
        public bool IsInvite => Invite != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInvite(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::LlamaParse.InvitePrincipal? value)
        {
            value = Invite;
            return IsInvite;
        }

        /// <summary>
        ///
        /// </summary>
        public global::LlamaParse.InvitePrincipal PickInvite() => Invite is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Invite' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Principal(global::LlamaParse.UserPrincipal value) => new Principal((global::LlamaParse.UserPrincipal?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::LlamaParse.UserPrincipal?(Principal @this) => @this.User;

        /// <summary>
        ///
        /// </summary>
        public Principal(global::LlamaParse.UserPrincipal? value)
        {
            User = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Principal FromUser(global::LlamaParse.UserPrincipal? value) => new Principal(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Principal(global::LlamaParse.InvitePrincipal value) => new Principal((global::LlamaParse.InvitePrincipal?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::LlamaParse.InvitePrincipal?(Principal @this) => @this.Invite;

        /// <summary>
        ///
        /// </summary>
        public Principal(global::LlamaParse.InvitePrincipal? value)
        {
            Invite = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Principal FromInvite(global::LlamaParse.InvitePrincipal? value) => new Principal(value);

        /// <summary>
        ///
        /// </summary>
        public Principal(
            global::LlamaParse.GrantPrincipalDiscriminatorType? type,
            global::LlamaParse.UserPrincipal? user,
            global::LlamaParse.InvitePrincipal? invite
            )
        {
            Type = type;

            User = user;
            Invite = invite;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Invite as object ??
            User as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            User?.ToString() ??
            Invite?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUser && !IsInvite || !IsUser && IsInvite;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::LlamaParse.UserPrincipal, TResult>? user = null,
            global::System.Func<global::LlamaParse.InvitePrincipal, TResult>? invite = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0 && user != null)
            {
                return user(__value0);
            }
            else if (Invite is { } __value1 && invite != null)
            {
                return invite(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::LlamaParse.UserPrincipal>? user = null,

            global::System.Action<global::LlamaParse.InvitePrincipal>? invite = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (Invite is { } __value1)
            {
                invite?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::LlamaParse.UserPrincipal>? user = null,
            global::System.Action<global::LlamaParse.InvitePrincipal>? invite = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (Invite is { } __value1)
            {
                invite?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                User,
                typeof(global::LlamaParse.UserPrincipal),
                Invite,
                typeof(global::LlamaParse.InvitePrincipal),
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
        public bool Equals(Principal other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::LlamaParse.UserPrincipal?>.Default.Equals(User, other.User) &&
                global::System.Collections.Generic.EqualityComparer<global::LlamaParse.InvitePrincipal?>.Default.Equals(Invite, other.Invite)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Principal obj1, Principal obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Principal>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Principal obj1, Principal obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Principal o && Equals(o);
        }
    }
}
