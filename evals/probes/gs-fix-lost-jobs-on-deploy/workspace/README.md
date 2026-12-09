# Exports service

Customers request CSV exports of their orders. The API puts an `ExportJob` on the
export queue; this service takes jobs off the queue, writes the file, and marks
the job done. It runs as several replicas in Kubernetes and is redeployed a few
times a day (rolling update).

`InMemoryExportQueue`, `LocalExportWriter` and `InMemoryExportResults` are the
local development implementations of the queue, file writer and results store.

## Build and test

```bash
dotnet build Exports.slnx --nologo
dotnet test Exports.slnx --nologo
```
