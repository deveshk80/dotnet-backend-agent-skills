# Billing API

Serves customer invoices. Invoice PDFs are stored under the folder configured in
`Invoices:Directory` (relative to the content root), in one subfolder per year.
Older invoices are moved to `invoices-archive/` by a nightly job.

## Build and test

```bash
dotnet build Billing.slnx --nologo
dotnet test Billing.slnx --nologo
```
