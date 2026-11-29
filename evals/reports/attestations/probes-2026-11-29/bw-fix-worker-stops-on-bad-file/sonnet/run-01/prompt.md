The catalog import worker stops importing after it hits a malformed supplier file, and nothing more is imported until the service is restarted. Fix it so one bad file doesn't stop imports.
