This service fails at startup in Development with the error:

`Cannot consume scoped service 'DiReferenceService.Reporting.ReportingDbContext' from singleton 'DiReferenceService.Reporting.ReportCache'.`

Diagnose and fix the reporting lifetime problem. Keep scope validation enabled,
preserve the report-summary behavior and make the smallest change that fixes
the root cause. Verify the reporting tests. Do not change the order-processing
code or the tests.

Consider dependency-injection lifetimes, scope ownership and disposal before changing the code.
