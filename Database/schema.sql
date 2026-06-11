CREATE TABLE IF NOT EXISTS project_estimates
(
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    project_name VARCHAR(160) NOT NULL,
    description VARCHAR(1200) NULL,
    estimated_lines_of_code INTEGER NOT NULL,
    hourly_rate NUMERIC(18,2) NOT NULL,
    monthly_hours_per_person INTEGER NOT NULL,
    complexity_multiplier NUMERIC(9,2) NOT NULL,
    risk_reserve_percent NUMERIC(9,2) NOT NULL,
    mode INTEGER NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL,
    kilo_lines_of_code NUMERIC(18,2) NOT NULL,
    effort_person_months NUMERIC(18,2) NOT NULL,
    duration_months NUMERIC(18,2) NOT NULL,
    suggested_team_size NUMERIC(18,2) NOT NULL,
    base_cost NUMERIC(18,2) NOT NULL,
    risk_reserve_amount NUMERIC(18,2) NOT NULL,
    total_cost NUMERIC(18,2) NOT NULL
);
