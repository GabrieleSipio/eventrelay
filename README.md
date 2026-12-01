# EventRelay

![CI](https://github.com/GabrieleSipio/eventrelay/actions/workflows/ci.yml/badge.svg)

quando un sistema deve avvisare altri sistemi ("ordine pagato", "pratica approvata", "macchina in allarme"), una chiamata HTTP diretta si perde alla prima rete instabile o al primo endpoint giù. EventRelay accetta l'evento in pochi millisecondi e garantisce che arrivi, prima o poi, a ogni destinatario.

## Status

In sviluppo, ancora rimane la base prima degli altri sviluppi

## Tech stack

.NET 10, ASP.NET Core minimal APIs, Aspire 17, SQL Server, RabbitMQ, xUnit v3, GitHub Actions

## Run locally

### Prerequisites
.NET 10 SDK, Docker Desktop, Visual Studio 2026 o un altro IDE.


## Architecture decisions

- [ADR-001: Record architecture decisions](docs/adr/0001-record-architecture-decisions.md)

## License

MIT
