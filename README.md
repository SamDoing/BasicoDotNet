# Projeto de avaliacao  GRT

### Pontos relevantes
- Soft delete sem fazer o tracking (busca e atualizacao) foi utilizado pensando em evitar chamadas SQL
- Adicionado encapsulamento na entity para demostrar boas praticas, mas como e uma melhoria de uma api existente, pode ser considerado exagero.
- Criacao de covered index para aumentar velocidade evitar operacao O(n) (scan da tabela toda no pior dos casos)
- Data de modificacao e atualizacao foram adicionadas a entity como default null para evitar incompatibilidade com as entidades que antigas
- Segundo o requisito apenas a mensagem pode ser edita, portanto o PUT nao permite atualizacao de outros campos

### Pontos de melhorias (alinhar com negocio)
- Paginacao no endpoint de listagem