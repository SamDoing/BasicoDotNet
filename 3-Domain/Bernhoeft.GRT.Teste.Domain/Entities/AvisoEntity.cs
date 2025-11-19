namespace Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities
{
    public partial class AvisoEntity
    {
        public int Id { get; private set; }
        public bool Ativo { get; private set; } = true;
        public string Titulo { get; private set; }
        public string Mensagem { get; private set; }
        public DateTime? DataCriacao { get; private set; }
        public DateTime? DataModificacao { get; private set; }

        //Para materializacao do EF
        protected AvisoEntity() { }

        public AvisoEntity(string titulo, string mensagem)
        {
            Titulo = titulo;
            Mensagem = mensagem;
            DataCriacao = DataModificacao = DateTime.UtcNow;
        }

        public void ModificarMensagem(string mensagem)
        {
            Mensagem = mensagem;
            DataModificacao = DateTime.UtcNow;
        }

        public void Desativar()
        {
            Ativo = false;
        }
    }
}