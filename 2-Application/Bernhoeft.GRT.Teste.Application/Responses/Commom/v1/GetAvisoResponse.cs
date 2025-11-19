using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;

namespace Bernhoeft.GRT.Teste.Application.Responses.Commom.v1
{
    public class AvisoResponse
    {
        public int Id { get; set; }
        public bool Ativo { get; set; }
        public string Titulo { get; set; }
        public string Mensagem { get; set; }
        public DateTime? DataCriacao { get; set; }
        public DateTime? DataModificacao { get; set; }

        public static implicit operator AvisoResponse(AvisoEntity entity)
        {
            var result = new AvisoResponse();

            result.FromEntity(entity);

            return result;
        }

        protected virtual void FromEntity(AvisoEntity entity)
        {
            Id = entity.Id;
            Ativo = entity.Ativo;
            Titulo = entity.Titulo;
            Mensagem = entity.Mensagem;
            DataCriacao = entity.DataCriacao;
            DataModificacao = entity.DataModificacao;
        }
    }
}