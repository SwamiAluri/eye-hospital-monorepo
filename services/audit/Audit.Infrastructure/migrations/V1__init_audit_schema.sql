// Migration SQL for audit schema and table
-- Create schema
CREATE SCHEMA IF NOT EXISTS audit;

-- Create audit_logs table
CREATE TABLE IF NOT EXISTS audit.audit_logs (
  audit_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  patient_id UUID NULL,
  actor_id UUID NULL,
  actor_role VARCHAR(50) NOT NULL CHECK (actor_role IN ('patient','caregiver','provider','system','insurer','admin')),
  entity_type VARCHAR(50) NOT NULL,
  entity_id UUID NULL,
  action VARCHAR(100) NOT NULL,
  details JSONB NULL,
  ip_address VARCHAR(45) NULL,
  provenance JSONB NULL,
  correlation_id VARCHAR(128) NULL,
  created_at TIMESTAMP WITH TIME ZONE DEFAULT now(),
  prev_hash TEXT NULL,
  hash TEXT NULL
);

-- Indexes
CREATE INDEX IF NOT EXISTS idx_audit_patient ON audit.audit_logs(patient_id);
CREATE INDEX IF NOT EXISTS idx_audit_entity ON audit.audit_logs(entity_type, entity_id);
CREATE INDEX IF NOT EXISTS idx_audit_actor ON audit.audit_logs(actor_id);
CREATE INDEX IF NOT EXISTS idx_audit_created_at ON audit.audit_logs(created_at DESC);
CREATE INDEX IF NOT EXISTS idx_audit_correlation ON audit.audit_logs(correlation_id);
CREATE INDEX IF NOT EXISTS idx_audit_recent ON audit.audit_logs(created_at) WHERE created_at > now() - interval '30 days';
