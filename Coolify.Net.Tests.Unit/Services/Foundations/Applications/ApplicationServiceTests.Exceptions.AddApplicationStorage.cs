// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Net;
using Coolify.Net.Models.Externals.Applications;
using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.Applications.Exceptions;
using FluentAssertions;
using Moq;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Applications
{
    public partial class ApplicationServiceTests
    {
        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public async Task ShouldThrowDependencyValidationExceptionOnAddApplicationStorageIfBadRequestErrorOccursAndLogItAsync(
            HttpStatusCode statusCode)
        {
            // given
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someApplicationStorage = CreateRandomApplicationStorage();
            HttpRequestException httpRequestException = CreateHttpRequestException(statusCode);

            ApplicationDependencyValidationException expectedException =
                CreateInvalidApplicationDependencyValidationException(httpRequestException);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()))
                .ThrowsAsync(httpRequestException);

            // when
            ValueTask<ApplicationStorage> addApplicationStorageTask =
                this.applicationService.AddApplicationStorageAsync(someApplicationUuid, someApplicationStorage);

            ApplicationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ApplicationDependencyValidationException>(addApplicationStorageTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()), Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnAddApplicationStorageIfConflictErrorOccursAndLogItAsync()
        {
            // given
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someApplicationStorage = CreateRandomApplicationStorage();
            HttpRequestException httpRequestException = CreateHttpRequestException(HttpStatusCode.Conflict);

            ApplicationDependencyValidationException expectedException =
                CreateAlreadyExistsApplicationDependencyValidationException(httpRequestException);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()))
                .ThrowsAsync(httpRequestException);

            // when
            ValueTask<ApplicationStorage> addApplicationStorageTask =
                this.applicationService.AddApplicationStorageAsync(someApplicationUuid, someApplicationStorage);

            ApplicationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ApplicationDependencyValidationException>(addApplicationStorageTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()), Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddApplicationStorageIfCriticalErrorOccursAndLogItAsync(
            HttpStatusCode statusCode)
        {
            // given
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someApplicationStorage = CreateRandomApplicationStorage();
            HttpRequestException httpRequestException = CreateHttpRequestException(statusCode);

            ApplicationDependencyException expectedException =
                CreateFailedApplicationDependencyException(httpRequestException);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()))
                .ThrowsAsync(httpRequestException);

            // when
            ValueTask<ApplicationStorage> addApplicationStorageTask =
                this.applicationService.AddApplicationStorageAsync(someApplicationUuid, someApplicationStorage);

            ApplicationDependencyException actualException =
                await Assert.ThrowsAsync<ApplicationDependencyException>(addApplicationStorageTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()), Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(expectedException))), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.ServiceUnavailable)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnAddApplicationStorageIfNonCriticalErrorOccursAndLogItAsync(
            HttpStatusCode statusCode)
        {
            // given
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someApplicationStorage = CreateRandomApplicationStorage();
            HttpRequestException httpRequestException = CreateHttpRequestException(statusCode);

            ApplicationDependencyException expectedException =
                CreateFailedApplicationDependencyException(httpRequestException);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()))
                .ThrowsAsync(httpRequestException);

            // when
            ValueTask<ApplicationStorage> addApplicationStorageTask =
                this.applicationService.AddApplicationStorageAsync(someApplicationUuid, someApplicationStorage);

            ApplicationDependencyException actualException =
                await Assert.ThrowsAsync<ApplicationDependencyException>(addApplicationStorageTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()), Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddApplicationStorageIfHttpRequestExceptionHasNoStatusCodeAndLogItAsync()
        {
            // given
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someApplicationStorage = CreateRandomApplicationStorage();
            var httpRequestException = new HttpRequestException("Network failure.");

            ApplicationDependencyException expectedException =
                CreateFailedApplicationDependencyException(httpRequestException);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()))
                .ThrowsAsync(httpRequestException);

            // when
            ValueTask<ApplicationStorage> addApplicationStorageTask =
                this.applicationService.AddApplicationStorageAsync(someApplicationUuid, someApplicationStorage);

            ApplicationDependencyException actualException =
                await Assert.ThrowsAsync<ApplicationDependencyException>(addApplicationStorageTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()), Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(expectedException))), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddApplicationStorageIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someApplicationUuid = GetRandomString();
            ApplicationStorage someApplicationStorage = CreateRandomApplicationStorage();
            var exception = new Exception("Unexpected error.");

            ApplicationServiceException expectedException =
                CreateFailedApplicationServiceException(exception);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()))
                .ThrowsAsync(exception);

            // when
            ValueTask<ApplicationStorage> addApplicationStorageTask =
                this.applicationService.AddApplicationStorageAsync(someApplicationUuid, someApplicationStorage);

            ApplicationServiceException actualException =
                await Assert.ThrowsAsync<ApplicationServiceException>(addApplicationStorageTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostApplicationStorageAsync(someApplicationUuid, It.IsAny<ExternalApplicationStorage>()), Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
