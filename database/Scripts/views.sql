CREATE MATERIALIZED VIEW Client ( client_id, preferred_language_language_id, company_name, tax_id, first_name, last_name, date_of_birth, gender ) AS
SELECT
    client_t.client_id,
    client_t.preferred_language_language_id,
    company_t.company_name,
    company_t.tax_id,
    person_t.first_name,
    person_t.last_name,
    person_t.date_of_birth,
    person_t.gender
FROM
         client_t
    LEFT JOIN company_t ON client_t.client_id = company_t.client_id
    LEFT JOIN person_t ON client_t.client_id = person_t.client_id 
;
CREATE UNIQUE INDEX client_index ON client (client_id ASC);

CREATE MATERIALIZED VIEW Company ( client_id, preferred_language_language_id, company_name, tax_id ) AS
SELECT
    client_t.client_id,
    client_t.preferred_language_language_id,
    company_t.company_name,
    company_t.tax_id
FROM
         company_t
    INNER JOIN client_t ON client_t.client_id = company_t.client_id 
;
CREATE UNIQUE INDEX company_index ON company (client_id ASC);

CREATE MATERIALIZED VIEW Person ( client_id, preferred_language_language_id, first_name, last_name, date_of_birth, gender ) AS
SELECT
    client_t.client_id,
    client_t.preferred_language_language_id,
    person_t.first_name,
    person_t.last_name,
    person_t.date_of_birth,
    person_t.gender
FROM
         person_t
    LEFT JOIN client_t ON client_t.client_id = person_t.client_id 
;
CREATE UNIQUE INDEX person_index ON person (client_id ASC);