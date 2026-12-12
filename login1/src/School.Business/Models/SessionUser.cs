using System;
using System.Collections.Generic;

namespace School.Business.Models
{
    /// <summary>المستخدم الحالي في الجلسة (لا يحمل الهاش أبداً).</summary>
    public sealed class SessionUser
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Language { get; set; }
        public IReadOnlyCollection<string> Roles { get; set; }
        public IReadOnlyCollection<string> Permissions { get; set; }
        public bool MustChangePassword { get; set; }

        public SessionUser()
        {
            Roles = new List<string>();
            Permissions = new List<string>();
            Language = "ar";
        }

        public bool Has(string permission)
        {
            foreach (var p in Permissions)
                if (string.Equals(p, permission, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public string Initials
        {
            get
            {
                if (string.IsNullOrWhiteSpace(FullName)) return "?";
                var parts = FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                return parts.Length == 1
                    ? parts[0].Substring(0, 1)
                    : parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1);
            }
        }
    }
}
