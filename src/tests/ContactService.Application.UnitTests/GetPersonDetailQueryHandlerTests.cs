using AutoMapper;
using ContactService.Application.Features.Queries;
using ContactService.Application.Interfaces;
using ContactService.Application.Mappings;
using ContactService.Domain.Entities;
using ContactService.Domain.Enum;
using Moq;

namespace ContactService.Application.UnitTests
{
    public class GetPersonDetailQueryHandlerTests
    {
        private readonly IMapper _mapper;
        private readonly Mock<IPersonRepository> _mockRepo;

        public GetPersonDetailQueryHandlerTests()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile<MappingProfile>();
            });
            _mapper = mappingConfig.CreateMapper();
            _mockRepo = new Mock<IPersonRepository>();
        }

        [Fact]
        public async Task Handle_WhenPersonExists_ShouldReturnSuccessResponseWithDetails()
        {
            var personId = Guid.NewGuid();
            var person = new Person
            {
                Id = personId,
                Name = "Test",
                Surname = "User",
                Company = "TestCorp",
                ContactInfos = new List<ContactInfo>
                {
                    new ContactInfo { InfoType = InfoType.Email, InfoContent = "test@user.com" }
                }
            };

            _mockRepo.Setup(repo => repo.GetPersonWithDetailsAsync(personId)).ReturnsAsync(person);
            var handler = new GetPersonDetailQueryHandler(_mockRepo.Object, _mapper);

            var result = await handler.Handle(new GetPersonDetailQuery { Id = personId }, CancellationToken.None);

            Assert.True(result.IsSuccessful);
            Assert.NotNull(result.Data);
            Assert.Equal(personId, result.Data.Id);
            Assert.Single(result.Data.ContactInfos);
            Assert.Equal("test@user.com", result.Data.ContactInfos[0].InfoContent);
            Assert.Equal(200, result.StatusCode);
        }

        [Fact]
        public async Task Handle_WhenPersonDoesNotExist_ShouldReturnFailResponse()
        {
            var personId = Guid.NewGuid();
            _mockRepo.Setup(repo => repo.GetPersonWithDetailsAsync(personId)).ReturnsAsync((Person?)null);
            var handler = new GetPersonDetailQueryHandler(_mockRepo.Object, _mapper);

            var result = await handler.Handle(new GetPersonDetailQuery { Id = personId }, CancellationToken.None);

            Assert.False(result.IsSuccessful);
            Assert.Null(result.Data);
            Assert.NotNull(result.Errors);
            Assert.Equal("Person not found", result.Errors[0]);
            Assert.Equal(404, result.StatusCode);
        }
    }
}
