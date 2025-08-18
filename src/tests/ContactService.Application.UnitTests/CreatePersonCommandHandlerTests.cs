using AutoMapper;
using ContactService.Application.Features.Commands;
using ContactService.Application.Interfaces;
using ContactService.Application.Mappings;
using ContactService.Domain.Entities;
using Moq;

namespace ContactService.Application.UnitTests
{
  public class CreatePersonCommandHandlerTests
    {
        private readonly IMapper _mapper;
        private readonly Mock<IPersonRepository> _mockRepo;

        public CreatePersonCommandHandlerTests()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile<MappingProfile>();
            });
            _mapper = mappingConfig.CreateMapper();
            _mockRepo = new Mock<IPersonRepository>();
        }

        [Fact]
        public async Task Handle_ValidCommand_ShouldReturnSuccessResponse()
        {
            var handler = new CreatePersonCommandHandler(_mockRepo.Object, _mapper);
            var command = new CreatePersonCommand { Name = "Test", Surname = "User", Company = "TestCorp" };

            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Person>()))
                     .ReturnsAsync((Person p) => {
                         p.Id = Guid.NewGuid();
                         return p;
                     });

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccessful);
            Assert.NotEqual(Guid.Empty, result.Data);
            Assert.Equal(201, result.StatusCode);
        }
    }
}