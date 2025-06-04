CREATE TRIGGER update_client_view
AFTER INSERT OR UPDATE OR DELETE ON client_t
FOR EACH STATEMENT
EXECUTE FUNCTION refresh_on_client_change();

CREATE TRIGGER update_company_view
AFTER INSERT OR UPDATE OR DELETE ON company_t
FOR EACH STATEMENT
EXECUTE FUNCTION refresh_on_company_change();

CREATE TRIGGER update_person_view
AFTER INSERT OR UPDATE OR DELETE ON person_t
FOR EACH STATEMENT
EXECUTE FUNCTION refresh_on_person_change();


CREATE OR REPLACE TRIGGER client_analytics_trigger
AFTER INSERT ON room_reservation
FOR EACH ROW
EXECUTE FUNCTION update_client_analytics();

CREATE OR REPLACE TRIGGER payment_analytics_trigger
AFTER INSERT ON payment
FOR EACH ROW
EXECUTE FUNCTION update_payment_analytics();

CREATE OR REPLACE TRIGGER price_analytics_trigger
AFTER INSERT ON price
FOR EACH ROW
EXECUTE FUNCTION update_price_analytics();
