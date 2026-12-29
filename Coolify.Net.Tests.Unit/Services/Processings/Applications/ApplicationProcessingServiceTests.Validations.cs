// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.EnvironmentVariables;
using Coolify.Net.Models.Processings.Applications.Exceptions;
using FluentAssertions;
using Moq;

namespace Coolify.Net.Tests.Unit.Services.Processings.Applications
{
    public partial class ApplicationProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddPublicWhenApplicationIsNullAndLogItAsync()
        {
            Application nullApplication = null;

            var nullApplicationProcessingException =
                new NullApplicationProcessingException(message: "Application is null.");

            var expectedApplicationProcessingValidationException =
                new ApplicationProcessingValidationException(
                    message: "Application processing validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationProcessingException);

            ValueTask<Application> addApplicationTask =
                this.applicationProcessingService.AddPublicApplicationAsync(nullApplication);

            ApplicationProcessingValidationException actualException =
                await Assert.ThrowsAsync<ApplicationProcessingValidationException>(addApplicationTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveByUuidWhenApplicationUuidIsInvalidAndLogItAsync(
            string invalidApplicationUuid)
        {
            var invalidApplicationProcessingException =
                new InvalidApplicationProcessingException(message: "Application uuid is invalid.");

            var expectedApplicationProcessingValidationException =
                new ApplicationProcessingValidationException(
                    message: "Application processing validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationProcessingException);

            ValueTask<Application> retrieveByUuidTask =
                this.applicationProcessingService.RetrieveApplicationByUuidAsync(invalidApplicationUuid);

            ApplicationProcessingValidationException actualException =
                await Assert.ThrowsAsync<ApplicationProcessingValidationException>(retrieveByUuidTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddEnvVarWhenEnvironmentVariableIsNullAndLogItAsync()
        {
            string someApplicationUuid = GetRandomString();
            EnvironmentVariable nullEnvironmentVariable = null;

            var nullApplicationProcessingException =
                new NullApplicationProcessingException(message: "Environment variable is null.");

            var expectedApplicationProcessingValidationException =
                new ApplicationProcessingValidationException(
                    message: "Application processing validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationProcessingException);

            ValueTask<EnvironmentVariable> addEnvVarTask =
                this.applicationProcessingService.AddApplicationEnvVarAsync(someApplicationUuid, nullEnvironmentVariable);

            ApplicationProcessingValidationException actualException =
                await Assert.ThrowsAsync<ApplicationProcessingValidationException>(addEnvVarTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddStorageWhenApplicationStorageIsNullAndLogItAsync()
        {
            string someApplicationUuid = GetRandomString();
            ApplicationStorage nullApplicationStorage = null;

            var nullApplicationProcessingException =
                new NullApplicationProcessingException(message: "Application storage is null.");

            var expectedApplicationProcessingValidationException =
                new ApplicationProcessingValidationException(
                    message: "Application processing validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationProcessingException);

            ValueTask<ApplicationStorage> addStorageTask =
                this.applicationProcessingService.AddApplicationStorageAsync(someApplicationUuid, nullApplicationStorage);

            ApplicationProcessingValidationException actualException =
                await Assert.ThrowsAsync<ApplicationProcessingValidationException>(addStorageTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyStorageWhenApplicationStorageIsNullAndLogItAsync()
        {
            string someApplicationUuid = GetRandomString();
            ApplicationStorage nullApplicationStorage = null;

            var nullApplicationProcessingException =
                new NullApplicationProcessingException(message: "Application storage is null.");

            var expectedApplicationProcessingValidationException =
                new ApplicationProcessingValidationException(
                    message: "Application processing validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationProcessingException);

            ValueTask<ApplicationStorage> modifyStorageTask =
                this.applicationProcessingService.ModifyApplicationStorageAsync(someApplicationUuid, nullApplicationStorage);

            ApplicationProcessingValidationException actualException =
                await Assert.ThrowsAsync<ApplicationProcessingValidationException>(modifyStorageTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnRemoveStorageWhenStorageUuidIsInvalidAndLogItAsync(
            string invalidStorageUuid)
        {
            var invalidApplicationProcessingException =
                new InvalidApplicationProcessingException(message: "Storage uuid is invalid.");

            var expectedApplicationProcessingValidationException =
                new ApplicationProcessingValidationException(
                    message: "Application processing validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationProcessingException);

            ValueTask removeStorageTask =
                this.applicationProcessingService.RemoveApplicationStorageAsync(applicationUuid: GetRandomString(), invalidStorageUuid);

            ApplicationProcessingValidationException actualException =
                await Assert.ThrowsAsync<ApplicationProcessingValidationException>(removeStorageTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
