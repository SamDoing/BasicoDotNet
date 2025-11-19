using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Bernhoeft.GRT.Teste.IntegrationTests.Seedwork;
using FluentAssertions;
using Microsoft.OpenApi.Any;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Xunit;

namespace Bernhoeft.GRT.Teste.IntegrationTests.AvisosControllerTests
{
    public class DeletarPorIdTests : HttpTestsBase
    {
        private async Task<int> CreateAviso()
        {
            var json = @"{""Titulo"": ""tt"", ""Mensagem"": ""new""}";
            var body = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(DefaultConfig.BaseUrl + "/api/v1/avisos", body);
            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, new { Dados = new { Id = 0 } });

            return responseResult.Dados.Id;
        }

        [Fact]
        public async Task DeletarPorId_ShouldReturnExpected()
        {
            #region Arrange
            var id = await CreateAviso();

            var url = DefaultConfig.BaseUrl + $"/api/v1/avisos/{id}";
            #endregion

            #region Act/Assert
            var updateResponse = await _client.DeleteAsync(url);
            updateResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var response = await _client.GetAsync(DefaultConfig.BaseUrl + $"/api/v1/avisos/{id}");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            #endregion
        }

        [Fact]
        public async Task DeletarPorId_WhenIdIsInvalid_ShouldReturnBadRequestWithMessageExpected()
        {
            #region Arrange
            var url = DefaultConfig.BaseUrl + "/api/v1/avisos/0";

            var expectedResult = new
            {
                Mensagens = new[] {
                    "Id Inválido"
                }
            };
            #endregion

            #region Act
            var response = await _client.DeleteAsync(url);
            #endregion

            #region Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, expectedResult);
            responseResult.Should().BeEquivalentTo(expectedResult);
            #endregion
        }
    }
}
