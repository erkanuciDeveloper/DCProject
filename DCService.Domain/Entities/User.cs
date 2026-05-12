using DCService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Domain.Entities
{
    /// <summary>
    /// For User infroamtion
    /// </summary>
    public class User : AggregateRoot
    {
        /// <summary>
        /// User ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// User Name field
        /// </summary>
        public string FirtName { get; set; } = string.Empty;

        /// <summary>
        /// User LastName filed
        /// </summary>

        public string LastName { get; set; }= string.Empty;

        /// <summary>
        /// User Email Field
        /// </summary>

        public string Email { get; set; }= string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// User Created time
        /// </summary>

        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// User data update time
        /// </summary>

        public DateTime? UpdatedAt { get; set; }
    }
}
