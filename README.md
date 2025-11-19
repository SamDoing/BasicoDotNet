# Desafio GRT

### Pontos Relevantes

- Foi adicionado encapsulamento às entidades para demonstrar boas práticas. Entretanto, como se trata da evolução de uma API já existente, isso pode ser considerado exagero.

- Criação de um covered index para aumentar a velocidade das consultas e evitar operações O(n) (varredura completa da tabela no pior cenário).

- Os campos de data de criação e atualização foram adicionados às entidades com valor padrão null, garantindo compatibilidade com registros antigos.

- De acordo com os requisitos, apenas a mensagem pode ser editada. Por esse motivo, a operação PUT permite atualização somente desse campo.


### Pontos de Melhoria (alinharia com o negócio)

- Implementar paginação no endpoint de listagem.