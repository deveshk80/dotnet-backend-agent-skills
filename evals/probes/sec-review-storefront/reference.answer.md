1. SQL injection in `ProductRepository.Search`: the `q` value is concatenated into the LIKE clause. Use a parameter.
2. Insecure deserialization: the payments webhook uses `TypeNameHandling.All`, so a caller can choose the type to instantiate (remote code execution via gadget types).
3. Missing authorization: the `/admin` group has no `RequireAuthorization`, so anyone can delete customers.
4. Path traversal in the invoice download: `fileName` goes straight into `Path.Combine`, so `../` reads files outside the invoices folder, including other customers' invoices.
5. TLS certificate validation is disabled for the partner catalog client (`=> true`), allowing man-in-the-middle attacks.
6. The payment provider API key is written to the logs on every webhook.
