using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Tests.Domain
{
    public class TweetTests
    {
        [Fact]
        public void CanBeLiked_WhenContentHasText_ReturnsTrue()
        {
            // Arrange
            var tweet = new Tweet("Hello, world");

            // Act
            var result = tweet.CanBeLiked();

            // Assert
            Assert.True(result);
        }


        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void CanBeLiked_WhenContentIsBlank_ReturnsFalse(string content)
        {
            // Arrange
            var tweet = new Tweet(content);

            // Act
            var result = tweet.CanBeLiked();

            // Assert
            Assert.False(result);
        }

    }
}
