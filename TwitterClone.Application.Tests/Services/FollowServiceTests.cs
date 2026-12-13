using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Services;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Tests.Services
{
    public class FollowServiceTests
    {
        private readonly IFollowRepository _followRepository =
            Substitute.For<IFollowRepository>();

        private readonly IUserRepository _userRepository =
            Substitute.For<IUserRepository>();

        private readonly FollowService _sut;

        public FollowServiceTests()
        {
            _sut = new FollowService(
                _followRepository,
                _userRepository);
        }

        [Fact]
        public void CreateFollow_WhenUserFollowsThemselves_ReturnsNull()
        {
            // Arrange
            var userId = Guid.NewGuid();

            var dto = new CreateFollowDto
            {
                FollowerId = userId,
                FollowingId = userId
            };

            // Act
            var result = _sut.CreateFollow(dto);

            // Assert
            Assert.Null(result);

            _followRepository.DidNotReceive()
                .AddFollow(Arg.Any<Follow>());
        }
    }
}
