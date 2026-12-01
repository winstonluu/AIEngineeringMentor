using System;
using System.Collections.Generic;
using System.Text;
using AIEngineeringMentor.Domain.Entities;
using AIEngineeringMentor.Domain.Enums;

namespace AIEngineeringMentor.UnitTests.Domain.Entities
{
    public class ProjectTests
    {
        [Theory]
        [InlineData("Project Name", "Project Description", "Project Name", "Project Description")]
        [InlineData("AIReviewer", "Reviews all PR Requests", "AIReviewer", "Reviews all PR Requests")]
        public void Constructor_ValidArguments_CreatesProject(string name, string description, string expectedName, string expectedDescription)
        {
            Guid ownerId = Guid.NewGuid();

            Project proj = new Project(ownerId, name, description);

            Assert.Equal(ownerId, proj.OwnerId);
            Assert.Equal(ProjectStatus.Active, proj.Status);
            Assert.Equal(expectedName, proj.Name);
            Assert.Equal(expectedDescription, proj.Description);
        }

        [Theory]
        [InlineData(" ", "Project Description", "Project must have a name")]
        [InlineData("AIReviewer", " ", "Project must have a description")]
        [InlineData("", "Project Description", "Project must have a name")]
        [InlineData("AIReviewer", "", "Project must have a description")]
        [InlineData(null, "Project Description", "Project must have a name")]
        [InlineData("AIReviewer", null, "Project must have a description")]
        public void Constructor_InvalidArguments_RejectsProject(string? name, string? description, string expectedMessage)
        {
            Guid ownerId = Guid.NewGuid();

            var exception = Assert.Throws<ArgumentException>(() =>
                 new Project(ownerId, name, description));

            Assert.Contains(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData("Updated Project Name", "Updated Project Name")]
        [InlineData("BooAI", "BooAI")]
        public void UpdateName_ValidArguments_ChangesName(string name, string expectedName)
        {
            Guid ownerId = Guid.NewGuid();
            Project proj = new Project(ownerId, "Project Name", "Project Description");

            proj.UpdateName(name);

            Assert.Equal(expectedName, proj.Name);
        }

        [Theory]
        [InlineData("", "Project must have a name")]
        [InlineData(" ", "Project must have a name")]
        [InlineData(null, "Project must have a name")]
        public void UpdateName_EmptyOrNullName_RejectsName(string? name, string expectedMessage)
        {
            Guid ownerId = Guid.NewGuid();
            Project proj = new Project(ownerId, "Project Name", "Project Description");

            var exception = Assert.Throws<ArgumentException>(() =>
                proj.UpdateName(name));

            Assert.Contains(expectedMessage, exception.Message);
        }

        [Theory]
        [InlineData("Updated Project Description", "Updated Project Description")]
        [InlineData("Reviews Pull Requests", "Reviews Pull Requests")]
        public void UpdateDescription_ValidArguments_ChangesDescription(string description, string expectedDescription)
        {
            Guid ownerId = Guid.NewGuid();
            Project proj = new Project(ownerId, "Project Name", "Project Description");

            proj.UpdateDescription(description);

            Assert.Equal(expectedDescription, proj.Description);
        }

        [Theory]
        [InlineData("", "Project must have a description")]
        [InlineData(" ", "Project must have a description")]
        [InlineData(null, "Project must have a description")]
        public void UpdateDescription_EmptyOrNullDescription_RejectsDescription(string? description, string expectedMessage)
        {
            Guid ownerId = Guid.NewGuid();
            Project proj = new Project(ownerId, "Project Name", "Project Description");


            var exception = Assert.Throws<ArgumentException>(() =>
                proj.UpdateDescription(description));

            Assert.Contains(expectedMessage, exception.Message);
        }

        [Fact]
        public void Archive_ValidArguments_ArchivesProject()
        {
            Guid ownerId = Guid.NewGuid();
            Project proj = new Project(ownerId, "Project Name", "Project Description");

            proj.Archive();

            Assert.Equal(ProjectStatus.Archived, proj.Status);
        }

        [Fact]
        public void Archive_AlreadyArchived_RejectsArchive()
        {
            Guid ownerId = Guid.NewGuid();
            Project proj = new Project(ownerId, "Project Name", "Project Description");
            proj.Archive();

            var exception = Assert.Throws<ArgumentException>(() =>
            proj.Archive());

            Assert.Contains("Project is already archived", exception.Message);
        }
    }
}
