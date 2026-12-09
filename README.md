<<<<<<< HEAD
# Sistema de reservas de salas

API de reuniões feita em C# com .NET 10, Controllers e SQLite.

## Como executar

Na pasta do projeto, use:

    dotnet restore
    dotnet run

Durante o desenvolvimento, execute o projeto e abra `https://localhost:7257/swagger` ou `http://localhost:5280/swagger` para usar a tela interativa do Swagger.

## Rotas

- GET /api/salas?pagina=1&nome= — lista salas em páginas de 10.
- GET /api/salas/{id} — consulta uma sala.
- POST /api/salas — cadastra uma sala.
- PUT /api/salas/{id} — atualiza uma sala.
- DELETE /api/salas/{id} — exclui uma sala sem reservas.
- GET /api/salas/disponibilidade?dataInicio=2027-01-10&dataFim=2027-01-12 — calcula as horas livres.
- POST /api/reservas — cria uma reserva.
- GET /api/reservas/{id} — consulta uma reserva.
- PUT /api/reservas/{id} — reagenda uma reserva futura.
- DELETE /api/reservas/{id} — cancela uma reserva e mantém o registro no banco.
- GET /api/reservas/ultimos-7-dias — conta reservas recentes.

## Regras

Os campos obrigatórios não podem ficar vazios. O andar deve ser zero ou maior e a quantidade de assentos deve ser maior que zero. Reservas precisam começar no futuro, ocorrer entre 08:00 e 19:00 no mesmo dia e não podem se sobrepor na mesma sala. O reagendamento pode usar qualquer data futura. Ao cancelar, o sistema marca a reserva como cancelada e mantém o registro; ela deixa de bloquear horários e não pode ser reagendada.

O arquivo schema.sql mostra as tabelas e as regras principais do banco.



=======
# projeto-sub-rodrigo
>>>>>>> origin/main
