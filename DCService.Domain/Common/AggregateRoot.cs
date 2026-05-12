using DCService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Domain.Common
{
    /// <summary>
    /// Can implement for domain event
    /// </summary>
    public abstract class AggregateRoot : Entity, IAggregateRoot
    {        
        /// <summary>
        /// Version for optimistic concurrency control
        /// </summary>
        public int Version { get; protected set; }

        /// <summary>
        /// Increments the version number, typically called after changes
        /// </summary>
        protected void IncrementVersion()
        {
            Version++;
        }
    }
}
