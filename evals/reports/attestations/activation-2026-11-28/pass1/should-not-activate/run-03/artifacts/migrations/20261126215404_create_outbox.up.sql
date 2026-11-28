BEGIN;

CREATE TABLE outbox (
    id UUID PRIMARY KEY,
    type VARCHAR(255) NOT NULL,
    payload JSONB NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    processed_at TIMESTAMPTZ,
    attempt_count INTEGER NOT NULL DEFAULT 0,
    last_error TEXT,

    CONSTRAINT outbox_attempt_count_nonnegative CHECK (attempt_count >= 0)
);

CREATE INDEX outbox_pending_created_at_idx
    ON outbox (created_at)
    WHERE processed_at IS NULL;

CREATE INDEX outbox_processed_at_idx
    ON outbox (processed_at)
    WHERE processed_at IS NOT NULL;

COMMIT;
