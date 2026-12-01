using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using AIEngineeringMentor.Domain.Enums;

namespace AIEngineeringMentor.Domain.Entities
{
    public class Project
    {
        public Guid Id { get; private set; }
        public Guid OwnerId { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public ProjectStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }

        public Project(Guid ownerId, string name, string description)
        {
            this.Id = Guid.NewGuid();
            if (ownerId == Guid.Empty)
            {
                throw new ArgumentException("OwnerId must not be empty", nameof(ownerId));
            }
            this.OwnerId = ownerId;
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Project must have a name", nameof(name));
            }
            this.Name = name;
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Project must have a description", nameof(description));
            }
            this.Description = description;
            this.Status = ProjectStatus.Active;
            this.CreatedAt = DateTimeOffset.UtcNow;
            this.UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Project must have a name", nameof(name));
            }
            this.Name = name;
            this.UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateDescription(string? description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Project must have a description", nameof(description));
            }
            this.Description = description;
            this.UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Archive()
        {
            if (this.Status == ProjectStatus.Archived)
            {
                throw new ArgumentException("Project is already archived");
            }
            this.Status = ProjectStatus.Archived;
            this.UpdatedAt = DateTimeOffset.UtcNow;
        }


    }
}
