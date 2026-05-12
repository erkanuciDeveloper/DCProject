using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Domain.Common
{
    public abstract class Entity
    {
        /// <summary>
        /// Auto Generate Guid Id
        /// </summary>
        public Guid Id { get; protected set; } = Guid.NewGuid();

        public DateTime CreatedAt { get; protected set; }

        public DateTime? UpdatedAt { get; protected set; }

        /// <summary>
        /// Helper method to set creation timestamp
        /// </summary>
        public void SetCreationTimestamp()
        {
            if (CreatedAt == default)
                CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Helper method to set update timestamp
        /// </summary>
        public void SetUpdateTimestamp()
        {
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Control the entity is is same for update 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object? obj)
        {
            if (obj is not Entity other)
            {
                return false;
            }

            // if is addes to in same memory return true. This keept memory optimization
            if (ReferenceEquals(this, obj)) 
            { 
                return true;
            }

            if (GetType() != other.GetType()) 
            {
                return false;
            }

            if(Id == Guid.Empty || other.Id == Guid.Empty)
            {
                return false;
            }

            return Id ==other.Id;
        }

        public static bool operator ==(Entity? a, Entity? b)
        {
            if (a is null && b is null)
                return true;

            if (a is null || b is null)
                return false;

            return a.Equals(b);
        }

        public static bool operator !=(Entity? a, Entity? b) => !(a == b);


        /// <summary>
        /// For hasbase collections we need. Example Hashset, dictionary. Linq
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode() => (GetType().ToString() + Id).GetHashCode();
      



    }




}
