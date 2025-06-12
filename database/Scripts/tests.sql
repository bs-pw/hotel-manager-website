-- Test insert_company
DO $$
DECLARE
    v_company_id INT;
    v_client_id INT;
BEGIN
    CALL insert_company(1, 'TestCorp1', '123456781');
    
    SELECT company_t.client_id
    INTO v_company_id
    FROM company_t
    WHERE company_name = 'TestCorp1';

    SELECT client_t.client_id
    INTO v_client_id
    FROM client_t inner JOIN company_t ON client_t.client_id = company_t.client_id
    WHERE company_name = 'TestCorp1';


    IF v_company_id IS NULL OR v_client_id IS NULL THEN
        RAISE EXCEPTION 'Test insert_company FAILED: company not inserted.';
    ELSE
        RAISE NOTICE 'Test insert_company PASSED.';
    END IF;
    rollback;
END;
$$;

-- Test insert_person
DO $$
DECLARE
    v_person_id INT;
    v_client_id INT;
BEGIN

INSERT INTO preferred_language (language_name)
VALUES
    ('Polish');
    CALL insert_person(1, 'Jan1', 'Kowalski', DATE '1990-01-01', 'Male');

    SELECT person_t.client_id
    INTO v_person_id
    FROM person_t
    WHERE first_name = 'Jan1' AND last_name = 'Kowalski';

    SELECT client_t.client_id
    INTO v_client_id
    FROM client_t
    WHERE preferred_language_language_id = 1;
    IF v_person_id IS NULL OR v_client_id IS NULL THEN
        RAISE EXCEPTION 'Test insert_person FAILED: person not inserted.';
    ELSE
        RAISE NOTICE 'Test insert_person PASSED.';
    END IF;
    rollback;
END;
$$;

-- Test: trigger update_client_view (refresh_on_client_change)
DO $$
DECLARE
    
    v_person_id INT;
    v_company_id INT;
    v_client_id1 INT;
    v_client_id2 INT;
BEGIN
    CALL insert_person(1, 'Jan2', 'Kowalski', DATE '1990-01-01', 'Male');
    CALL insert_company(1, 'TestCorp2', '123456782');
    SELECT client_id
    INTO v_person_id
    FROM person
    WHERE first_name = 'Jan2' AND last_name = 'Kowalski';

    SELECT client_id
    INTO v_client_id1
    FROM client
    WHERE first_name='Jan2' AND last_name='Kowalski';
    
    SELECT client_id
    INTO v_company_id
    FROM company
    WHERE company_name='TestCorp2';

    SELECT client_id
    INTO v_client_id2
    FROM client
    WHERE company_name='TestCorp2';
    
    IF v_person_id IS NULL OR v_client_id1 IS NULL OR v_company_id  IS NULL OR v_client_id2 IS NULL THEN
        RAISE EXCEPTION 'Test update_client_view FAILED: Client view not refreshed after client_t insert.';
    ELSE
        RAISE NOTICE 'Test update_client_view PASSED.';
    END IF;
    
    rollback;
END;
$$;
-- Test: trigger update_client_view (refresh_on_client_change)
DO $$
DECLARE
    
    v_person INT;
    v_company INT;
    v_client1 INT;
    v_client2 INT;
BEGIN
    CALL insert_person(1, 'Jan2', 'Kowalski', DATE '1990-01-01', 'Male');
    CALL insert_company(1, 'TestCorp23', '123456782');
    
    UPDATE client_t c
    SET preferred_language_language_id = 2
    FROM person_t p
    WHERE c.client_id = p.client_id
      AND p.first_name = 'Jan2'
      AND p.last_name = 'Kowalski';

    UPDATE client_t c
    SET preferred_language_language_id = 2
    FROM company_t o
    WHERE c.client_id = o.client_id
      AND o.company_name = 'TestCorp23';

    
    SELECT preferred_language_language_id
    INTO v_person
    FROM person
    WHERE first_name = 'Jan2' AND last_name = 'Kowalski';

    SELECT preferred_language_language_id
    INTO v_client1
    FROM client
    WHERE first_name='Jan2' AND last_name='Kowalski';
    
    SELECT preferred_language_language_id
    INTO v_company
    FROM company
    WHERE company_name='TestCorp23';

    SELECT preferred_language_language_id
    INTO v_client2
    FROM client
    WHERE company_name='TestCorp23';
    
    IF v_person!=2 OR v_client1!=2 OR v_company!=2 OR v_client2!=2 THEN
        RAISE EXCEPTION 'Test update_client_view FAILED: Client view not refreshed after client_t update.';
    ELSE
        RAISE NOTICE 'Test update_client_view PASSED.';
    END IF;
    
    rollback;
END;
$$;


-- Test: trigger update_person_view (refresh_on_person_change)
DO $$
DECLARE
    
    v_person INT;
    v_client1 INT;
BEGIN
    CALL insert_person(1, 'Jan2', 'Kowalski', DATE '1990-01-01', 'Male');
    
    
    SELECT count(*)
    INTO v_person
    FROM person
    WHERE first_name = 'Jan2' AND last_name = 'Kowalski';

    SELECT count(*)
    INTO v_client1
    FROM client
    WHERE first_name='Jan2' AND last_name='Kowalski';
    
    IF v_person!=1 OR v_client1!=1  THEN
        RAISE EXCEPTION 'Test1 update_person_view FAILED: Client view not refreshed after person_t insert.';
    ELSE
        RAISE NOTICE 'Test1 update_person_view PASSED.';
    END IF;
    
    UPDATE person_t p
    SET last_name = 'Nowak'
    FROM client_t c
    WHERE c.client_id = p.client_id
      AND p.first_name = 'Jan2'
      AND p.last_name = 'Kowalski';

    
    SELECT count(*)
    INTO v_person
    FROM person
    WHERE first_name = 'Jan2' AND last_name = 'Nowak';

    SELECT count(*)
    INTO v_client1
    FROM client
    WHERE first_name='Jan2' AND last_name='Nowak';
    
    IF v_person!=1 OR v_client1!=1  THEN
        RAISE EXCEPTION 'Test2 update_person_view FAILED: Client view not refreshed after person_t update.';
    ELSE
        RAISE NOTICE 'Test2 update_person_view PASSED.';
    END IF;
    
    rollback;
END;
$$;


