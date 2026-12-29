// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.Applications.Exceptions;
using Coolify.Net.Models.Foundations.EnvironmentVariables;
using FluentAssertions;
using Moq;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Applications
{
    public partial class ApplicationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddPublicWhenApplicationIsNullAndLogItAsync()
        {
            Application nullApplication = null;

            var nullApplicationException = new NullApplicationException(message: "Application is null.");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationException);

            ValueTask<Application> addApplicationTask =
                this.applicationService.AddPublicApplicationAsync(nullApplication);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(addApplicationTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnAddPublicWhenApplicationIsInvalidAndLogItAsync(
            string invalidText)
        {
            var invalidApplication = new Application
            {
                Name = invalidText,
                ServerUuid = invalidText,
                ProjectUuid = invalidText
            };

            var invalidApplicationException =
                new InvalidApplicationException(
                    message: "Invalid application. Please fix the errors and try again.");

            invalidApplicationException.UpsertDataList(key: nameof(Application.Name), value: "Text is required");
            invalidApplicationException.UpsertDataList(key: nameof(Application.ServerUuid), value: "Text is required");
            invalidApplicationException.UpsertDataList(key: nameof(Application.ProjectUuid), value: "Text is required");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationException);

            ValueTask<Application> addApplicationTask =
                this.applicationService.AddPublicApplicationAsync(invalidApplication);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(addApplicationTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveByUuidWhenApplicationUuidIsInvalidAndLogItAsync(
            string invalidApplicationUuid)
        {
            var invalidApplicationException =
                new InvalidApplicationException(
                    message: "Invalid application. Please fix the errors and try again.");

            invalidApplicationException.UpsertDataList(key: "applicationUuid", value: "Text is required");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationException);

            ValueTask<Application> retrieveByUuidTask =
                this.applicationService.RetrieveApplicationByUuidAsync(invalidApplicationUuid);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(retrieveByUuidTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnRemoveWhenApplicationUuidIsInvalidAndLogItAsync(
            string invalidApplicationUuid)
        {
            var invalidApplicationException =
                new InvalidApplicationException(
                    message: "Invalid application. Please fix the errors and try again.");

            invalidApplicationException.UpsertDataList(key: "applicationUuid", value: "Text is required");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationException);

            ValueTask removeApplicationTask =
                this.applicationService.RemoveApplicationAsync(invalidApplicationUuid);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(removeApplicationTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddEnvVarWhenEnvironmentVariableIsNullAndLogItAsync()
        {
            string someApplicationUuid = GetRandomString();
            EnvironmentVariable nullEnvironmentVariable = null;

            var nullApplicationException = new NullApplicationException(message: "Environment variable is null.");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationException);

            ValueTask<EnvironmentVariable> addEnvVarTask =
                this.applicationService.AddApplicationEnvVarAsync(someApplicationUuid, nullEnvironmentVariable);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(addEnvVarTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnStartWhenApplicationUuidIsInvalidAndLogItAsync(
            string invalidApplicationUuid)
        {
            var invalidApplicationException =
                new InvalidApplicationException(
                    message: "Invalid application. Please fix the errors and try again.");

            invalidApplicationException.UpsertDataList(key: "applicationUuid", value: "Text is required");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationException);

            ValueTask startApplicationTask =
                this.applicationService.StartApplicationAsync(invalidApplicationUuid);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(startApplicationTask.AsTask);

            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyWhenApplicationIsNullAndLogItAsync()
        {
            // given
            Application nullApplication = null;

            var nullApplicationException = new NullApplicationException(message: "Application is null.");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationException);

            // when
            ValueTask<Application> task =
                this.applicationService.ModifyApplicationAsync(nullApplication);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnModifyWhenApplicationUuidIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            var invalidApplication = new Application();
            invalidApplication.Uuid = invalidText;

            var invalidApplicationException =
                new InvalidApplicationException(
                    message: "Invalid application. Please fix the errors and try again.");

            invalidApplicationException.UpsertDataList(key: nameof(Application.Uuid), value: "Text is required");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationException);

            // when
            ValueTask<Application> task =
                this.applicationService.ModifyApplicationAsync(invalidApplication);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddStorageWhenStorageIsNullAndLogItAsync()
        {
            // given
            string someApplicationUuid = GetRandomString();
            ApplicationStorage nullStorage = null;

            var nullApplicationException = new NullApplicationException(message: "Application storage is null.");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationException);

            // when
            ValueTask<ApplicationStorage> task =
                this.applicationService.AddApplicationStorageAsync(someApplicationUuid, nullStorage);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnAddStorageWhenStorageIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            string someApplicationUuid = GetRandomString();

            var invalidStorage = new ApplicationStorage
            {
                StorageType = invalidText,
                MountPath = invalidText
            };

            var invalidApplicationException =
                new InvalidApplicationException(
                    message: "Invalid application. Please fix the errors and try again.");

            invalidApplicationException.UpsertDataList(key: nameof(ApplicationStorage.StorageType), value: "Text is required");
            invalidApplicationException.UpsertDataList(key: nameof(ApplicationStorage.MountPath), value: "Text is required");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationException);

            // when
            ValueTask<ApplicationStorage> task =
                this.applicationService.AddApplicationStorageAsync(someApplicationUuid, invalidStorage);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyStorageWhenStorageIsNullAndLogItAsync()
        {
            // given
            string someApplicationUuid = GetRandomString();
            ApplicationStorage nullStorage = null;

            var nullApplicationException = new NullApplicationException(message: "Application storage is null.");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: nullApplicationException);

            // when
            ValueTask<ApplicationStorage> task =
                this.applicationService.ModifyApplicationStorageAsync(someApplicationUuid, nullStorage);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnModifyStorageWhenStorageIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            string someApplicationUuid = GetRandomString();

            var invalidStorage = new ApplicationStorage
            {
                Uuid = invalidText,
                StorageType = invalidText
            };

            var invalidApplicationException =
                new InvalidApplicationException(
                    message: "Invalid application. Please fix the errors and try again.");

            invalidApplicationException.UpsertDataList(key: nameof(ApplicationStorage.Uuid), value: "Text is required");
            invalidApplicationException.UpsertDataList(key: nameof(ApplicationStorage.StorageType), value: "Text is required");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationException);

            // when
            ValueTask<ApplicationStorage> task =
                this.applicationService.ModifyApplicationStorageAsync(someApplicationUuid, invalidStorage);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnRemoveStorageWhenStorageUuidIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            string someApplicationUuid = GetRandomString();

            var invalidApplicationException =
                new InvalidApplicationException(
                    message: "Invalid application. Please fix the errors and try again.");

            invalidApplicationException.UpsertDataList(key: "storageUuid", value: "Text is required");

            var expectedApplicationValidationException =
                new ApplicationValidationException(
                    message: "Application validation error occurred, fix the errors and try again.",
                    innerException: invalidApplicationException);

            // when
            ValueTask task =
                this.applicationService.RemoveApplicationStorageAsync(someApplicationUuid, storageUuid: invalidText);

            ApplicationValidationException actualException =
                await Assert.ThrowsAsync<ApplicationValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedApplicationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
