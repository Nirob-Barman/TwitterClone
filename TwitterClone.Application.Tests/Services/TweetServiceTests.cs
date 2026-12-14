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
    public class TweetServiceTests
    {
        // Mock dependencies
        private readonly ITweetRepository _tweetRepository =
            Substitute.For<ITweetRepository>();

        private readonly IUserRepository _userRepository =
            Substitute.For<IUserRepository>();

        private readonly ILikeRepository _likeRepository =
            Substitute.For<ILikeRepository>();

        private readonly IBookmarkRepository _bookmarkRepository =
            Substitute.For<IBookmarkRepository>();

        private readonly IRetweetRepository _retweetRepository =
            Substitute.For<IRetweetRepository>();

        // System Under Test
        private readonly TweetService _sut;

        public TweetServiceTests()
        {
            _sut = new TweetService(
                _tweetRepository,
                _userRepository,
                _likeRepository,
                _bookmarkRepository,
                _retweetRepository);
        }


        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void CreateTweet_WhenContentIsBlank_ReturnsNull(string content)
        {
            var dto = new CreateTweetDto
            {
                UserId = Guid.NewGuid(),
                Content = content
            };

            var result = _sut.CreateTweet(dto);

            Assert.Null(result);

            _tweetRepository.DidNotReceive()
                .AddTweet(Arg.Any<Tweet>());
        }

        [Fact]
        public void CreateTweet_WhenUserDoesNotExist_ReturnsNull()
        {
            // Arrange
            var dto = new CreateTweetDto
            {
                UserId = Guid.NewGuid(),
                Content = "Hello"
            };

            _userRepository.GetUserById(dto.UserId)
                .Returns((User?)null);

            // Act
            var result = _sut.CreateTweet(dto);

            // Assert
            Assert.Null(result);

            _tweetRepository.DidNotReceive()
                .AddTweet(Arg.Any<Tweet>());
        }

        [Fact]
        public void CreateTweet_WhenInputIsValid_SavesTrimmedTweet()
        {
            // Arrange
            var user = new User();

            var dto = new CreateTweetDto
            {
                UserId = user.Id,
                Content = "  Hello, world  "
            };

            _userRepository.GetUserById(user.Id).Returns(user);

            _tweetRepository.AddTweet(Arg.Any<Tweet>())
                .Returns(call => call.Arg<Tweet>());

            // Act
            var result = _sut.CreateTweet(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Hello, world", result.Content);
            Assert.Equal(user.Id, result.UserId);

            _tweetRepository.Received(1)
                .AddTweet(Arg.Is<Tweet>(
                    t => t.Content == "Hello, world"));
        }


        [Fact]
        public void DeleteTweet_WhenTweetDoesNotExist_ReturnsFalse()
        {
            // Arrange
            var tweetId = Guid.NewGuid();

            _tweetRepository.GetTweetById(tweetId)
                .Returns((Tweet?)null);

            // Act
            var result = _sut.DeleteTweet(tweetId);

            // Assert
            Assert.False(result);

            _likeRepository.DidNotReceive()
                .DeleteLikesByTweetId(tweetId);

            _bookmarkRepository.DidNotReceive()
                .DeleteBookmarksByTweetId(tweetId);

            _retweetRepository.DidNotReceive()
                .DeleteRetweetsByTweetId(tweetId);

            _tweetRepository.DidNotReceive()
                .DeleteTweet(Arg.Any<Tweet>());
        }

        [Fact]
        public void DeleteTweet_WhenTweetExists_DeletesItsLikesBookmarksAndRetweets()
        {
            // Arrange
            var tweet = new Tweet(Guid.NewGuid(), "Bye");

            _tweetRepository.GetTweetById(tweet.Id).Returns(tweet);
            _tweetRepository.DeleteTweet(tweet).Returns(true);

            // Act
            var result = _sut.DeleteTweet(tweet.Id);

            // Assert
            Assert.True(result);

            _likeRepository.Received(1)
                .DeleteLikesByTweetId(tweet.Id);

            _bookmarkRepository.Received(1)
                .DeleteBookmarksByTweetId(tweet.Id);

            _retweetRepository.Received(1)
                .DeleteRetweetsByTweetId(tweet.Id);

            // Verify the tweet itself was deleted.
            _tweetRepository.Received(1)
                .DeleteTweet(tweet);
        }

        [Fact]
        public void DeleteTweet_WhenTweetDoesNotExist_ReturnsFalseAndDeletesNothing()
        {
            // Arrange
            var id = Guid.NewGuid();

            _tweetRepository.GetTweetById(id)
                .Returns((Tweet?)null);

            // Act
            var result = _sut.DeleteTweet(id);

            // Assert
            Assert.False(result);

            _likeRepository.DidNotReceive()
                .DeleteLikesByTweetId(Arg.Any<Guid>());

            _bookmarkRepository.DidNotReceive()
                .DeleteBookmarksByTweetId(Arg.Any<Guid>());

            _retweetRepository.DidNotReceive()
                .DeleteRetweetsByTweetId(Arg.Any<Guid>());

            _tweetRepository.DidNotReceive()
                .DeleteTweet(Arg.Any<Tweet>());
        }
    }
}
