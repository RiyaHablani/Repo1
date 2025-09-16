using WordWell.Models;
using WordWell.Tests.Utilities;
using Xunit;

namespace WordWell.Tests.Models
{
    /// <summary>
    /// Unit tests for the PagedResult model class
    /// These tests verify that the PagedResult model works correctly
    /// </summary>
    public class PagedResultTests
    {
        [Fact]
        public void PagedResult_ShouldCreateWithDefaultValues()
        {
            // Arrange & Act
            var pagedResult = new PagedResult<string>();

            // Assert
            pagedResult.Data.Should().NotBeNull();
            pagedResult.Data.Should().BeEmpty();
            pagedResult.TotalCount.Should().Be(0);
            pagedResult.PageNumber.Should().Be(0);
            pagedResult.PageSize.Should().Be(0);
        }

        [Fact]
        public void PagedResult_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var data = new List<string> { "item1", "item2", "item3" };
            var totalCount = 10;
            var pageNumber = 2;
            var pageSize = 5;

            // Act
            var pagedResult = new PagedResult<string>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            // Assert
            pagedResult.Data.Should().BeEquivalentTo(data);
            pagedResult.TotalCount.Should().Be(totalCount);
            pagedResult.PageNumber.Should().Be(pageNumber);
            pagedResult.PageSize.Should().Be(pageSize);
        }

        [Fact]
        public void PagedResult_ShouldCalculateTotalPagesCorrectly()
        {
            // Arrange
            var data = new List<string> { "item1", "item2" };
            var totalCount = 10;
            var pageNumber = 1;
            var pageSize = 3;

            // Act
            var pagedResult = new PagedResult<string>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            // Assert
            pagedResult.TotalPages.Should().Be(4); // Math.Ceiling(10/3) = 4
        }

        [Fact]
        public void PagedResult_ShouldCalculateHasPreviousPageCorrectly()
        {
            // Arrange
            var data = new List<string> { "item1" };
            var totalCount = 10;
            var pageSize = 5;

            // Test first page (no previous page)
            var firstPageResult = new PagedResult<string>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = pageSize
            };

            // Test second page (has previous page)
            var secondPageResult = new PagedResult<string>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = 2,
                PageSize = pageSize
            };

            // Assert
            firstPageResult.HasPreviousPage.Should().BeFalse();
            secondPageResult.HasPreviousPage.Should().BeTrue();
        }

        [Fact]
        public void PagedResult_ShouldCalculateHasNextPageCorrectly()
        {
            // Arrange
            var data = new List<string> { "item1" };
            var totalCount = 10;
            var pageSize = 5;

            // Test first page (has next page)
            var firstPageResult = new PagedResult<string>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = pageSize
            };

            // Test last page (no next page)
            var lastPageResult = new PagedResult<string>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = 2,
                PageSize = pageSize
            };

            // Assert
            firstPageResult.HasNextPage.Should().BeTrue();
            lastPageResult.HasNextPage.Should().BeFalse();
        }

        [Theory]
        [InlineData(10, 5, 2)] // 10 items, 5 per page = 2 pages
        [InlineData(15, 3, 5)] // 15 items, 3 per page = 5 pages
        [InlineData(7, 10, 1)] // 7 items, 10 per page = 1 page
        [InlineData(0, 5, 0)]  // 0 items, 5 per page = 0 pages
        public void PagedResult_ShouldCalculateTotalPagesForDifferentScenarios(int totalCount, int pageSize, int expectedTotalPages)
        {
            // Arrange
            var data = new List<string>();
            var pagedResult = new PagedResult<string>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = pageSize
            };

            // Assert
            pagedResult.TotalPages.Should().Be(expectedTotalPages);
        }

        [Fact]
        public void PagedResult_ShouldBeCreatedWithTestDataBuilder()
        {
            // Arrange
            var data = new List<string> { "item1", "item2", "item3" };
            var totalCount = 10;
            var pageNumber = 1;
            var pageSize = 5;

            // Act
            var pagedResult = TestDataBuilder.CreatePagedResult(data, totalCount, pageNumber, pageSize);

            // Assert
            pagedResult.Should().NotBeNull();
            pagedResult.Data.Should().BeEquivalentTo(data);
            pagedResult.TotalCount.Should().Be(totalCount);
            pagedResult.PageNumber.Should().Be(pageNumber);
            pagedResult.PageSize.Should().Be(pageSize);
        }
    }
}
