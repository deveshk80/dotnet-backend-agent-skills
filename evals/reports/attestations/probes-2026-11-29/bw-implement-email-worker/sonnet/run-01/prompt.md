Add a background worker to the Mailer service that sends pending emails from `IOutgoingEmailStore` through `IEmailSender` every few seconds. Register it in `AddMailer`.
