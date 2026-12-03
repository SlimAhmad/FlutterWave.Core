using FluentAssertions;
using FlutterWave.Core.Models.Services.Foundations.ExternalFlutterWave.ExternalVirtualAccount;
using FlutterWave.Core.Models.Services.Foundations.FlutterWave.VirtualAccounts;
using Moq;

namespace FlutterWave.Core.Tests.Unit.Services.Foundations.VirtualAccounts
{
    public partial class VirtualAccountsServiceTests
    {
        [Theory]
        [InlineData("NGN")]
        [InlineData("ngn")]
        public async Task ShouldThrowValidationExceptionOnPostCreateNgnVirtualAccountWithoutBvnAsync(
            string ngnCurrency)
        {
            // given
            var invalidCreateVirtualAccounts = new CreateVirtualAccounts
            {
                Request = new CreateVirtualAccountRequest
                {
                    Bvn = null,
                    Currency = ngnCurrency,
                    Email = GetRandomString(),
                    FirstName = GetRandomString(),
                    IsPermanent = true,
                    LastName = GetRandomString(),
                    Narration = GetRandomString(),
                    PhoneNumber = GetRandomString(),
                    TxRef = GetRandomString()
                }
            };

            var invalidVirtualAccountsException = new InvalidVirtualAccountsException();

            invalidVirtualAccountsException.AddData(
                key: nameof(CreateVirtualAccountRequest.Bvn),
                values: "Value is required");

            var expectedVirtualAccountsValidationException =
                new VirtualAccountsValidationException(invalidVirtualAccountsException);

            // when
            ValueTask<CreateVirtualAccounts> createVirtualAccountsTask =
                this.virtualAccountsService.PostCreateVirtualAccountRequestAsync(invalidCreateVirtualAccounts);

            VirtualAccountsValidationException actualVirtualAccountsValidationException =
                await Assert.ThrowsAsync<VirtualAccountsValidationException>(
                    createVirtualAccountsTask.AsTask);

            // then
            actualVirtualAccountsValidationException.Should()
                .BeEquivalentTo(expectedVirtualAccountsValidationException);

            this.flutterWaveBrokerMock.Verify(broker =>
                broker.PostCreateVirtualAccountRequestAsync(
                    It.IsAny<ExternalCreateVirtualAccountRequest>()),
                        Times.Never);

            this.flutterWaveBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
        }
    }
}
