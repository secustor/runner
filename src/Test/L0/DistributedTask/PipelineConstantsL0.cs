#nullable enable

using GitHub.DistributedTask.Pipelines;
using Xunit;

namespace GitHub.Runner.Common.Tests.DistributedTask
{
    public sealed class PipelineConstantsL0
    {
        [Theory]
        [Trait("Level", "L0")]
        [Trait("Category", "DistributedTask")]
        [InlineData("$/path/to/action", "path/to/action")]
        [InlineData("$/action", "action")]
        // Leading slashes after the prefix are collapsed for non-empty paths.
        [InlineData("$//action", "action")]
        [InlineData("$///action", "action")]
        // A bare "$/" is the repository root: empty path, same representation a
        // root-level {org}/{repo}@ref reference produces.
        [InlineData("$/", "")]
        public void TryParseSelfRepository_ValidReferences(string usesValue, string expectedPath)
        {
            Assert.True(PipelineConstants.TryParseSelfRepository(usesValue, out var path));
            Assert.Equal(expectedPath, path);
        }

        [Theory]
        [Trait("Level", "L0")]
        [Trait("Category", "DistributedTask")]
        // Slash-only remainders are not aliases for the root.
        [InlineData("$//")]
        [InlineData("$///")]
        // Not self-repository references at all.
        [InlineData("$")]
        [InlineData("$foo")]
        [InlineData("./local/path")]
        [InlineData("owner/repo@v1")]
        [InlineData("")]
        [InlineData(null)]
        public void TryParseSelfRepository_InvalidReferences(string? usesValue)
        {
            Assert.False(PipelineConstants.TryParseSelfRepository(usesValue, out var path));
            Assert.Null(path);
        }
    }
}
