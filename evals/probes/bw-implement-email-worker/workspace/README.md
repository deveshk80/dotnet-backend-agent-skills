# Mailer service

Other services write emails to the outgoing email store; the Mailer sends them.
`InMemoryOutgoingEmailStore` and `LoggingEmailSender` are the local development
implementations.

## Build and test

```bash
dotnet build Mailer.slnx --nologo
dotnet test Mailer.slnx --nologo
```
