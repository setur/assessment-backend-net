using Moq;
using ContactService.Application.DTOs;
using ContactService.Application.Features.Commands;
using ContactService.Application.Interfaces;
using ContactService.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;


namespace ContactService.Application.UnitTests
{
      public class DeletePersonCommandHandlerTests
    {
        private readonly Mock<IPersonRepository> _mockRepo;

        public DeletePersonCommandHandlerTests()
        {
            _mockRepo = new Mock<IPersonRepository>();
        }

        [Fact]
        public async Task Handle_WhenPersonExists_ShouldCallDeleteAndReturnSuccess()
        {
            var personId = Guid.NewGuid();
            var person = new Person { Id = personId };

            _mockRepo.Setup(repo => repo.GetByIdAsync(personId)).ReturnsAsync(person);
            _mockRepo.Setup(repo => repo.DeleteAsync(It.IsAny<Person>())).Returns(Task.CompletedTask);

            var handler = new DeletePersonCommandHandler(_mockRepo.Object);

            var result = await handler.Handle(new DeletePersonCommand { Id = personId }, CancellationToken.None);

            _mockRepo.Verify(repo => repo.DeleteAsync(person), Times.Once);
            Assert.True(result.IsSuccessful);
            Assert.Equal(204, result.StatusCode);
        }

        [Fact]
        public async Task Handle_WhenPersonDoesNotExist_ShouldReturnFailResponse()
        {
            var personId = Guid.NewGuid();
            _mockRepo.Setup(repo => repo.GetByIdAsync(personId)).ReturnsAsync((Person?)null);
            var handler = new DeletePersonCommandHandler(_mockRepo.Object);

            var result = await handler.Handle(new DeletePersonCommand { Id = personId }, CancellationToken.None);

            _mockRepo.Verify(repo => repo.DeleteAsync(It.IsAny<Person>()), Times.Never);
            Assert.False(result.IsSuccessful);
            Assert.NotNull(result.Errors);
            Assert.Equal("Person not found", result.Errors[0]);
            Assert.Equal(404, result.StatusCode);
        }
    }
}