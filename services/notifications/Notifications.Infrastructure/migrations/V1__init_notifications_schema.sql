-- Notifications Engine DB Migration: Initial Schema

CREATE TABLE notification_preferences (
    id SERIAL PRIMARY KEY,
    user_id UUID NOT NULL,
    category VARCHAR(64) NOT NULL,
    channel VARCHAR(32) NOT NULL,
    enabled BOOLEAN NOT NULL DEFAULT TRUE,
    locale VARCHAR(16),
    quiet_hours JSONB,
    dnd BOOLEAN DEFAULT FALSE,
    optin BOOLEAN DEFAULT TRUE,
    legal BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

CREATE TABLE notifications (
    id SERIAL PRIMARY KEY,
    notif_id UUID NOT NULL,
    user_id UUID NOT NULL,
    type VARCHAR(64) NOT NULL,
    category VARCHAR(64),
    channel VARCHAR(32) NOT NULL,
    template_key VARCHAR(64),
    content JSONB,
    status VARCHAR(32) NOT NULL,
    delivered_at TIMESTAMP,
    read_at TIMESTAMP,
    dismissed_at TIMESTAMP,
    idempotency_key VARCHAR(128),
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

CREATE INDEX idx_notification_user_id ON notifications(user_id);
CREATE UNIQUE INDEX idx_notification_idempotency_key ON notifications(idempotency_key) WHERE idempotency_key IS NOT NULL;
CREATE INDEX idx_notification_status ON notifications(status);
CREATE INDEX idx_notification_preferences_user_id ON notification_preferences(user_id);
