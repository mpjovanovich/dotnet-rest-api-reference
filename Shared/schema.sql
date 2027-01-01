CREATE TABLE IF NOT EXISTS regions (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS birds (
    id INTEGER PRIMARY KEY,
    common_name TEXT NOT NULL UNIQUE,
    species TEXT NOT NULL UNIQUE,
    image_url TEXT NOT NULL
);

-- A bird can live in many regions, and a region can have many birds.
CREATE TABLE IF NOT EXISTS bird_regions (
    bird_id INTEGER NOT NULL REFERENCES birds (id),
    region_id INTEGER NOT NULL REFERENCES regions (id),
    PRIMARY KEY (bird_id, region_id)
);
