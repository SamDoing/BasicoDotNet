using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Bernhoeft.GRT.Teste.IntegrationTests.Seedwork;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Xunit;

namespace Bernhoeft.GRT.Teste.IntegrationTests.AvisosControllerTests
{
    public class AtualizarPorIdTests : HttpTestsBase
    {
        private async Task<T> GetById<T>(int id, T anonType) where T : class
        {
            var url = DefaultConfig.BaseUrl + $"/api/v1/avisos/{id}";

            var response = await _client.GetAsync(url);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, anonType);
            responseResult.Should().NotBeNull();

            return responseResult;
        }

        private async Task<int> CreateAviso()
        {
            var json = @"{""Titulo"": ""tt"", ""Mensagem"": ""new""}";
            var body = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(DefaultConfig.BaseUrl + "/api/v1/avisos", body);
            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, new { Dados = new { Id = 0 } });

            return responseResult.Dados.Id;
        }

        [Fact]
        public async Task AtualizarPorId_ShouldReturnExpected()
        {
            #region Arrange
            var id = await CreateAviso();

            var url = DefaultConfig.BaseUrl + $"/api/v1/avisos/{id}";

            var body = new StringContent(@"{""Mensagem"": ""xpto""}", Encoding.UTF8, "application/json");

            var expectedResultBeforeUpdate = new
            {
                Dados = new {
                    Mensagem = "new",
                }
            };

            var expectedResultAfterUpdate = new
            {
                Dados = new
                {
                    Mensagem = "xpto",
                }
            };
            #endregion

            #region Act/Assert
            var responseBefore = await GetById(id, expectedResultBeforeUpdate);
            responseBefore.Should().BeEquivalentTo(expectedResultBeforeUpdate);

            var updateResponse = await _client.PutAsync(url, body);
            updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseAfter = await GetById(id, expectedResultAfterUpdate);
            responseAfter.Should().BeEquivalentTo(expectedResultAfterUpdate);
            #endregion
        }

        [Fact]
        public async Task AtualizarPorId_WhenIdIsInvalid_ShouldReturnBadRequestWithMessageExpected()
        {
            #region Arrange
            var url = DefaultConfig.BaseUrl + "/api/v1/avisos/0";

            var body = new StringContent(@"{""Mensagem"": ""new""}", Encoding.UTF8, "application/json");

            var expectedResult = new
            {
                Mensagens = new[] {
                    "Id Inválido"
                }
            };
            #endregion

            #region Act
            var response = await _client.PutAsync(url, body);
            #endregion

            #region Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, expectedResult);
            responseResult.Should().BeEquivalentTo(expectedResult);
            #endregion
        }

        [Fact]
        public async Task AtualizarPorId_WhenTituloIsPresent_ShouldReturnBadRequestWithMessageExpected()
        {
            #region Arrange
            var url = DefaultConfig.BaseUrl + "/api/v1/avisos/2";

            var json = $@"{{""Titulo"": ""tt"", ""Mensagem"": ""any""}}";
            var body = new StringContent(json, Encoding.UTF8, "application/json");

            var expectedResult = new
            {
                Mensagens = new[] {
                    "Alteração de titulo não é permitida"
                }
            };
            #endregion

            #region Act
            var response = await _client.PutAsync(url, body);
            #endregion

            #region Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, expectedResult);
            responseResult.Should().BeEquivalentTo(expectedResult);
            #endregion
        }
    }
}
