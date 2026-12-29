// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Clients.Applications.Exceptions;
using Coolify.Net.Models.Foundations.Applications;
using FluentAssertions;
using Moq;
using Xeptions;

namespace Coolify.Net.Tests.Unit.Clients.Applications
{
    public partial class ApplicationClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowClientValidationExceptionOnRetrieveAllStoragesWhenValidationErrorOccursAsync(
            Xeption validationException)
        {
            string someApplicationUuid = GetRandomString();
            var expected = new ApplicationClientValidationException(
                message: "Application client validation error occurred, fix the errors and try again.",
                innerException: validationException.InnerException as Xeption,
                data: (validationException.InnerException as Xeption).Data);

            this.applicationServiceMock
                .Setup(service => service.RetrieveAllApplicationStoragesAsync(someApplicationUuid, It.IsAny<CancellationToken>()))
                .ThrowsAsync(validationException);

            ValueTask<IEnumerable<ApplicationStorage>> task = this.applicationClient.RetrieveAllApplicationStoragesAsync(someApplicationUuid);

            ApplicationClientValidationException actual =
                await Assert.ThrowsAsync<ApplicationClientValidationException>(task.AsTask);

            actual.Should().BeEquivalentTo(expected);

            this.applicationServiceMock.Verify(
                service => service.RetrieveAllApplicationStoragesAsync(someApplicationUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyAndServiceExceptions))]
        public async Task ShouldThrowClientDependencyExceptionOnRetrieveAllStoragesWhenDependencyOrServiceErrorOccursAsync(
            Xeption dependencyOrServiceException)
        {
            string someApplicationUuid = GetRandomString();
            var expected = new ApplicationClientDependencyException(
                message: "Application client dependency error occurred, contact support.",
                innerException: dependencyOrServiceException.InnerException as Xeption,
                data: (dependencyOrServiceException.InnerException as Xeption).Data);

            this.applicationServiceMock
                .Setup(service => service.RetrieveAllApplicationStoragesAsync(someApplicationUuid, It.IsAny<CancellationToken>()))
                .ThrowsAsync(dependencyOrServiceException);

            ValueTask<IEnumerable<ApplicationStorage>> task = this.applicationClient.RetrieveAllApplicationStoragesAsync(someApplicationUuid);

            ApplicationClientDependencyException actual =
                await Assert.ThrowsAsync<ApplicationClientDependencyException>(task.AsTask);

            actual.Should().BeEquivalentTo(expected);

            this.applicationServiceMock.Verify(
                service => service.RetrieveAllApplicationStoragesAsync(someApplicationUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowClientServiceExceptionOnRetrieveAllStoragesWhenExceptionOccursAsync()
        {
            string someApplicationUuid = GetRandomString();
            var exception = new Exception("Unexpected error.");

            this.applicationServiceMock
                .Setup(service => service.RetrieveAllApplicationStoragesAsync(someApplicationUuid, It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            ValueTask<IEnumerable<ApplicationStorage>> task = this.applicationClient.RetrieveAllApplicationStoragesAsync(someApplicationUuid);

            await Assert.ThrowsAsync<ApplicationClientServiceException>(task.AsTask);

            this.applicationServiceMock.Verify(
                service => service.RetrieveAllApplicationStoragesAsync(someApplicationUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowClientValidationExceptionOnAddStorageWhenValidationErrorOccursAsync(
            Xeption validationException)
        {
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someStorage = CreateRandomApplicationStorage();

            var expected = new ApplicationClientValidationException(
                message: "Application client validation error occurred, fix the errors and try again.",
                innerException: validationException.InnerException as Xeption,
                data: (validationException.InnerException as Xeption).Data);

            this.applicationServiceMock
                .Setup(service => service.AddApplicationStorageAsync(someApplicationUuid, someStorage, It.IsAny<CancellationToken>()))
                .ThrowsAsync(validationException);

            ValueTask<ApplicationStorage> task = this.applicationClient.AddApplicationStorageAsync(someApplicationUuid, someStorage);

            ApplicationClientValidationException actual =
                await Assert.ThrowsAsync<ApplicationClientValidationException>(task.AsTask);

            actual.Should().BeEquivalentTo(expected);

            this.applicationServiceMock.Verify(service =>
                service.AddApplicationStorageAsync(someApplicationUuid, someStorage, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowClientValidationExceptionOnModifyStorageWhenValidationErrorOccursAsync(
            Xeption validationException)
        {
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someStorage = CreateRandomApplicationStorage();

            var expected = new ApplicationClientValidationException(
                message: "Application client validation error occurred, fix the errors and try again.",
                innerException: validationException.InnerException as Xeption,
                data: (validationException.InnerException as Xeption).Data);

            this.applicationServiceMock
                .Setup(service => service.ModifyApplicationStorageAsync(someApplicationUuid, someStorage, It.IsAny<CancellationToken>()))
                .ThrowsAsync(validationException);

            ValueTask<ApplicationStorage> task = this.applicationClient.ModifyApplicationStorageAsync(someApplicationUuid, someStorage);

            ApplicationClientValidationException actual =
                await Assert.ThrowsAsync<ApplicationClientValidationException>(task.AsTask);

            actual.Should().BeEquivalentTo(expected);

            this.applicationServiceMock.Verify(service =>
                service.ModifyApplicationStorageAsync(someApplicationUuid, someStorage, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowClientServiceExceptionOnAddStorageWhenExceptionOccursAsync()
        {
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someStorage = CreateRandomApplicationStorage();
            var exception = new Exception("Unexpected error.");

            this.applicationServiceMock
                .Setup(service => service.AddApplicationStorageAsync(someApplicationUuid, someStorage, It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            ValueTask<ApplicationStorage> task = this.applicationClient.AddApplicationStorageAsync(someApplicationUuid, someStorage);

            await Assert.ThrowsAsync<ApplicationClientServiceException>(task.AsTask);

            this.applicationServiceMock.Verify(service =>
                service.AddApplicationStorageAsync(someApplicationUuid, someStorage, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowClientServiceExceptionOnModifyStorageWhenExceptionOccursAsync()
        {
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someStorage = CreateRandomApplicationStorage();
            var exception = new Exception("Unexpected error.");

            this.applicationServiceMock
                .Setup(service => service.ModifyApplicationStorageAsync(someApplicationUuid, someStorage, It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            ValueTask<ApplicationStorage> task = this.applicationClient.ModifyApplicationStorageAsync(someApplicationUuid, someStorage);

            await Assert.ThrowsAsync<ApplicationClientServiceException>(task.AsTask);

            this.applicationServiceMock.Verify(service =>
                service.ModifyApplicationStorageAsync(someApplicationUuid, someStorage, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowClientValidationExceptionOnRemoveStorageWhenValidationErrorOccursAsync(
            Xeption validationException)
        {
            string someApplicationUuid = GetRandomString();
            string someStorageUuid = GetRandomString();

            var expected = new ApplicationClientValidationException(
                message: "Application client validation error occurred, fix the errors and try again.",
                innerException: validationException.InnerException as Xeption,
                data: (validationException.InnerException as Xeption).Data);

            this.applicationServiceMock
                .Setup(service => service.RemoveApplicationStorageAsync(someApplicationUuid, someStorageUuid, It.IsAny<CancellationToken>()))
                .ThrowsAsync(validationException);

            ValueTask task = this.applicationClient.RemoveApplicationStorageAsync(someApplicationUuid, someStorageUuid);

            ApplicationClientValidationException actual =
                await Assert.ThrowsAsync<ApplicationClientValidationException>(task.AsTask);

            actual.Should().BeEquivalentTo(expected);

            this.applicationServiceMock.Verify(service =>
                service.RemoveApplicationStorageAsync(someApplicationUuid, someStorageUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowClientServiceExceptionOnRemoveStorageWhenExceptionOccursAsync()
        {
            string someApplicationUuid = GetRandomString();
            string someStorageUuid = GetRandomString();
            var exception = new Exception("Unexpected error.");

            this.applicationServiceMock
                .Setup(service => service.RemoveApplicationStorageAsync(someApplicationUuid, someStorageUuid, It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            ValueTask task = this.applicationClient.RemoveApplicationStorageAsync(someApplicationUuid, someStorageUuid);

            await Assert.ThrowsAsync<ApplicationClientServiceException>(task.AsTask);

            this.applicationServiceMock.Verify(service =>
                service.RemoveApplicationStorageAsync(someApplicationUuid, someStorageUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.applicationServiceMock.VerifyNoOtherCalls();
        }
    }
}
