# UserServiceApi
Projket backendu dla serwisu użytkowników umożliwiający rejestracje, logoawnie i dostęp do zasobów
ze względu na role użytkowników. Jest to szablon pod aplikacje webowe (początkowo miał być to projekt konkretnej aplikacji).

## Zastosowane rozwiązania
 - Autoryzacja i uwierzytelnianie za pomocą JWT,
 - baza danych: SQL Server Express (API i baza danych w oddzielnych kontenerach Docker),
 - klient open API: Scalar,
 - żądania API asynchroniczne

## Sposób uruchomienia za pomocą Docker
1. Skolnuj repozytorium lokalnie: git clone https://github.com/GrzegorzTwardy/UserServiceApi.git
2. Uruchom Docker Desktop (https://www.docker.com/products/docker-desktop/)
3. Uruchom terminal z poziomu folderu repozytorium i wpisz:
	- docker compose build
	- docker compose up
4. W przeglądarce wejdź w http://localhost:5281/scalar/ (upewnij się, że porty nie są blokowane)