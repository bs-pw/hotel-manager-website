## Spis treści

- Procedury składowane
- Funkcje użytkownika
- Triggery
- Widoki materializowane
- Funkcje analityczne
- Opis powiązań i logiki

---

## Procedury składowane

### `insert_company`
Dodaje nową firmę jako klienta:
- Tworzy rekord w `client_t` (z językiem preferowanym).
- Tworzy rekord w `company_t` (z nazwą i NIP).
- Obsługuje wyjątki i rollback w razie błędu.

### `insert_person`
Dodaje nową osobę jako klienta:
- Tworzy rekord w `client_t` (z językiem preferowanym).
- Tworzy rekord w `person_t` (z imieniem, nazwiskiem, datą urodzenia, płcią).
- Obsługuje wyjątki i rollback w razie błędu.

### `each_month_update_price_analytics`
- Wstawia do tabeli `price_analytics` minimalną i maksymalną cenę dla każdego typu pokoju na początku każdego miesiąca (jeśli nie istnieje już rekord dla danego miesiąca).

---

## Funkcje użytkownika

### `refresh_on_company_change`, `refresh_on_person_change`, `refresh_on_client_change`
- Odświeżają widoki materializowane (`Company`, `Person`, `Client`) po zmianach w odpowiednich tabelach.

### `update_client_analytics`
- Po każdej nowej rezerwacji pokoju aktualizuje statystyki klienta (`client_analytics`): preferowany typ pokoju i liczbę rezerwacji.

### `update_payment_analytics`
- Po każdej nowej płatności aktualizuje statystyki płatności (`payment_analytics`): suma, liczba transakcji, średnia wartość.

### `update_price_analytics`
- Po każdej nowej cenie aktualizuje statystyki cen (`price_analytics`): minimalna i maksymalna cena dla typu pokoju.

### `hotel_occupancy`
- Zwraca procentowe obłożenie hotelu na dany dzień (liczba zajętych pokoi / liczba wszystkich pokoi).

---

## Triggery

### Widoki materializowane
- `update_client_view` — odświeża widok `Client` po zmianach w `client_t`.
- `update_company_view` — odświeża widok `Company` po zmianach w `company_t`.
- `update_person_view` — odświeża widok `Person` po zmianach w `person_t`.

### Analityka
- `client_analytics_trigger` — po każdej nowej rezerwacji pokoju aktualizuje analitykę klienta.
- `payment_analytics_trigger` — po każdej nowej płatności aktualizuje analitykę płatności.
- `price_analytics_trigger` — po każdej nowej cenie aktualizuje analitykę cen.

---

## Widoki materializowane

### `Client`
- Łączy dane z `client_t`, `company_t` i `person_t` w jeden widok klienta (firma lub osoba).

### `Company`
- Widok firmowych klientów (`company_t` + `client_t`).

### `Person`
- Widok osobowych klientów (`person_t` + `client_t`).

---

## Funkcje analityczne

### `update_client_analytics`
- Wyznacza preferowany typ pokoju klienta (najczęściej rezerwowany) i liczbę rezerwacji w danym miesiącu.

### `update_payment_analytics`
- Zlicza sumę wpłat, liczbę transakcji i średnią wartość transakcji dla każdej metody płatności w danym miesiącu.

### `update_price_analytics`
- Wyznacza minimalną i maksymalną cenę dla każdego typu pokoju w danym miesiącu.

### `hotel_occupancy`
- Oblicza procentowe obłożenie hotelu na dany dzień.

---

## Opis powiązań i logiki

- **Rezerwacje pokoi** (`room_reservation`) są powiązane z rezerwacjami (`reservation`) i pokojami (`room`).
- **Widoki materializowane** pozwalają na szybki dostęp do połączonych danych klientów, firm i osób.
- **Triggery** dbają o automatyczne odświeżanie widoków i aktualizację danych analitycznych po każdej zmianie w bazie.
- **Procedury** umożliwiają bezpieczne i atomowe dodawanie klientów (firm i osób).
- **Funkcje analityczne** pozwalają na bieżąco analizować preferencje klientów, skuteczność metod płatności i zmiany cen.

---

## Testy

W pliku `tests.sql` znajdują się testy sprawdzające poprawność działania procedur i triggerów, np.:
- Testy poprawności dodawania firmy i osoby.
- Testy odświeżania widoków po zmianach w danych.
- Testy działania triggerów analitycznych.

---

**Całość logiki zapewnia spójność, automatyzację i analitykę danych hotelowych na poziomie bazy.**