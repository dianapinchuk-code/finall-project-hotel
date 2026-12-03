using Tests.Common;
using Xunit;

namespace Api.Tests.Integration;

[CollectionDefinition("IntegrationTests")]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestWebFactory>;