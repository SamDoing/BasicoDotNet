using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bernhoeft.GRT.Teste.Domain.Seedwork
{
    public static class Constantes
    {
        public static class ValidacoesRequisicao
        {
            public static class Erros
            {
                public const string ID_INVALIDO = "Id Inválido";

                public const string TITULO_NAO_PERMITIDO = "Alteração de titulo não é permitida";

                public readonly static string MENSAGEM_INVALIDA = $"Mensagem é obrigatória e deve possuir o tamanho maximo de {Restricoes.MENSAGEM_TAMANHO_MAXIMO}";

                public readonly static string TITULO_INVALIDO = $"Titulo é obrigatório e deve possuir o tamanho maximo de {Restricoes.TITULO_TAMANHO_MAXIMO}";
            }

            public static class Restricoes
            {
                public const int MENSAGEM_TAMANHO_MAXIMO = 2147483647;
                public const int TITULO_TAMANHO_MAXIMO = 50;
            }
        }
    }
}
