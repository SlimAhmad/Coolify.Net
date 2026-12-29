// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Provision.Brokers.Configurations;
using Coolify.Net.Provision.Models.Configurations;
using Coolify.Net.Provision.Services.Foundations.CoolifyProvisions;
using Coolify.Net.Provision.Services.Processings;
using Moq;

namespace Coolify.Net.Tests.Unit.Provisions
{
    public class CoolifyProvisioningProcessingServiceTests
    {
        private readonly Mock<ICoolifyProvisionService> coolifyProvisionServiceMock = new();
        private readonly Mock<IConfigurationBroker> configurationBrokerMock = new();
        private readonly ICoolifyProvisioningProcessingService coolifyProvisioningProcessingService;

        public CoolifyProvisioningProcessingServiceTests()
        {
            this.coolifyProvisioningProcessingService = new CoolifyProvisioningProcessingService(
                this.coolifyProvisionServiceMock.Object,
                this.configurationBrokerMock.Object);
        }

        [Fact]
        public async Task ShouldRemoveEnvironmentsAndThenProjectWithoutCreatingAnythingOnDownAsync()
        {
            // given
            this.configurationBrokerMock.Setup(broker => broker.GetConfigurations())
                .Returns(new CoolifyProvisionConfiguration
                {
                    ProjectName = "Shop",
                    Down = new ProvisionAction { Environments = ["dev", "staging"] }
                });

            // when
            await this.coolifyProvisioningProcessingService.ProcessAsync();

            // then
            this.coolifyProvisionServiceMock.Verify(service =>
                service.DeprovisionEnvironmentAsync("Shop", "dev"), Times.Once);

            this.coolifyProvisionServiceMock.Verify(service =>
                service.DeprovisionEnvironmentAsync("Shop", "staging"), Times.Once);

            this.coolifyProvisionServiceMock.Verify(service =>
                service.DeprovisionProjectAsync("Shop"), Times.Once);

            this.coolifyProvisionServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldDoNothingIfNoEnvironmentIsConfiguredAsync()
        {
            // given
            this.configurationBrokerMock.Setup(broker => broker.GetConfigurations())
                .Returns(new CoolifyProvisionConfiguration());

            // when
            await this.coolifyProvisioningProcessingService.ProcessAsync();

            // then
            this.coolifyProvisionServiceMock.VerifyNoOtherCalls();
        }
    }
}
