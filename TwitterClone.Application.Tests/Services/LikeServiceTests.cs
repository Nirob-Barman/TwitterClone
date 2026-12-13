using NSubstitute;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Services;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Tests.Services
{
    public class LikeServiceTests
    {
        private readonly ILikeRepository _likeRepository =
            Substitute.For<ILikeRepository>();

        private readonly IUserRepository _userRepository =
            Substitute.For<IUserRepository>();

        private readonly ITweetRepository _tweetRepository =
            Substitute.For<ITweetRepository>();

        private readonly LikeService _sut;

        public LikeServiceTests()
        {
            _sut = new LikeService(
                _likeRepository,
                _userRepository,
                _tweetRepository);
        }

        [Fact]
        public void CreateLike_WhenAlreadyLiked_ReturnsExistingLikeAndDoesNotAddAnother()
        {
            // Arrange
            var user = new User();
            var tweet = new Tweet(user.Id, "Hello, world");

            var existingLike = new Like
            {
                UserId = user.Id,
                TweetId = tweet.Id
            };

            var dto = new CreateLikeDto
            {
                UserId = user.Id,
                TweetId = tweet.Id
            };

            _userRepository.GetUserById(user.Id).Returns(user);
            _tweetRepository.GetTweetById(tweet.Id).Returns(tweet);

            _likeRepository
                .GetLikeByUserAndTweet(user.Id, tweet.Id)
                .Returns(existingLike);

            // Act
            var result = _sut.CreateLike(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(existingLike.Id, result.Id);
            Assert.Equal(user.Id, result.UserId);
            Assert.Equal(tweet.Id, result.TweetId);

            _likeRepository.DidNotReceive()
                .AddLike(Arg.Any<Like>());
        }
    }
}
