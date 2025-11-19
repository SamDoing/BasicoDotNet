using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Bernhoeft.GRT.Teste.IntegrationTests.Seedwork;
using FluentAssertions;
using Xunit;

namespace Bernhoeft.GRT.Teste.IntegrationTests.AvisosControllerTests
{
    public class BuscarPorIdTests : HttpTestsBase
    {
        [Fact]
        public async Task BuscarPorId_ShouldReturnExpected()
        {
            #region Arrange
            var url = DefaultConfig.BaseUrl + "/api/v1/avisos/1";

            var expectedResult = new
            {
                Id = 1,
                Titulo = "Titulo 1",
                Mensagem = "Mensagem 1",
                Ativo = true,
                DataCriacao = "",
                DataModificacao = ""
            };

            var expectedResponse = new
            {
                Dados = expectedResult
            };
            #endregion

            #region Act
            var response = await _client.GetAsync(url);
            #endregion

            #region Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, expectedResponse);
            responseResult.Should().NotBeNull();

            var result = responseResult.Dados;

            result.Should().NotBeNull();
            result.Id.Should().Be(expectedResult.Id);
            result.Titulo.Should().BeEquivalentTo(expectedResult.Titulo);
            result.Mensagem.Should().BeEquivalentTo(expectedResult.Mensagem);
            result.Ativo.Should().Be(expectedResult.Ativo);
            result.DataCriacao.Should().NotBeNull();
            result.DataModificacao.Should().NotBeNull();
            #endregion
        }

        [Theory]
        [InlineData("99", HttpStatusCode.NotFound)]
        [InlineData("-1", HttpStatusCode.BadRequest)]
        [InlineData("0", HttpStatusCode.BadRequest)]
        public async Task BuscarPorId_ShouldReturnStatusCodeExpected(string id, HttpStatusCode expectedResult)
        {
            #region Arrange
            var url = DefaultConfig.BaseUrl + $"/api/v1/avisos/{id}";
            #endregion

            #region Act
            var response = await _client.GetAsync(url);
            #endregion

            #region Assert
            response.StatusCode.Should().Be(expectedResult);
            #endregion
        }

        [Fact]
        public async Task BuscarPorId_ShouldReturnBadRequestWithMessageExpected()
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
            var response = await _client.GetAsync(url);
            #endregion

            #region Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, expectedResult);
            responseResult.Should().BeEquivalentTo(expectedResult);
            #endregion
        }
    }
}
