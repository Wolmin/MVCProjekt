# System rezerwacji warsztatów — dokumentacja projektu

**Autor:** Stanisław Witkowski · **Technologie:** .NET 10, ASP.NET Core MVC, EF Core 10 (SQLite), ASP.NET Core Identity, Bootstrap 5, JavaScript

## 1. Cel projektu

Aplikacja webowa w architekturze MVC do zapisów na warsztaty (np. ceramika, fotografia, kuchnia). Użytkownik przegląda ofertę i rezerwuje miejsce w wybranym terminie. Administrator zarządza warsztatami i terminami oraz zatwierdza albo odrzuca rezerwacje. Każdy termin ma limit miejsc, a system nie dopuszcza do nadrezerwacji.

## 2. Uruchomienie

```
cd Rezerwacje
dotnet ef database update   # opcjonalnie — migracje stosują się też przy starcie
dotnet run
```

Przy starcie `SeedData` tworzy role `Admin` i `User` oraz konta testowe:

| Rola | E-mail | Hasło |
|---|---|---|
| Admin | admin@warsztaty.pl | Admin123! |
| User | user@warsztaty.pl | User123! |

Nowe konta z formularza rejestracji automatycznie dostają rolę `User`.

## 3. Architektura

| Warstwa | Pliki |
|---|---|
| Model | `Models/` — `Service`, `TimeSlot`, `Reservation`, `AppUser`. `ViewModels/` — `ReservationFormViewModel`, `DashboardViewModel` |
| Dane | `Data/ApplicationDbContext.cs` (relacje i seed `HasData`), `Data/SeedData.cs` (role i konta), `Data/TimeSlotQueries.cs` (wolne terminy), `Data/Migrations/` |
| Kontrolery | `ServicesController`, `ReservationsController`, `Api/TimeSlotsApiController`. Obszar `Areas/Admin/Controllers`: `Dashboard`, `Services`, `TimeSlots`, `Reservations` |
| Widoki | `Views/` i `Areas/Admin/Views/` — Razor, wspólny `_Layout`, partiale `_ServiceCard`, `_StatusBadge`, `_ConfirmModal`, `_Alerts`, `_LoginPartial`, `_Form` |
| Identity | `Areas/Identity/Pages/Account` — polskie strony `Login`, `Register` i `AccessDenied` |
| Front-end | `wwwroot/css/site.css` (własny styl na Bootstrap 5), `wwwroot/js/site.js` |

**Routing:** trasa `admin` (`{area:exists}/{controller=Dashboard}/…`) obsługuje panel administratora. Trasa domyślna `{controller=Services}/{action=Index}/{id?}` obsługuje resztę aplikacji. API działa pod `GET /api/timeslots?serviceId=…` (routing atrybutowy). Panel jest chroniony atrybutem `[Authorize(Roles = "Admin")]`, a rezerwacje atrybutem `[Authorize]`.

## 4. Model danych

![Diagram bazy danych](img/diagram_bazy.png)

*Rys. 1. Diagram bazy danych (tabele aplikacji i tabele Identity powiązane z rolami)*

- **Service → TimeSlot (1:N):** warsztat ma wiele terminów. Usunięcie warsztatu usuwa jego terminy kaskadowo, ale kontroler blokuje usunięcie, jeśli istnieją rezerwacje.
- **TimeSlot → Reservation (1:N):** relacja z `DeleteBehavior.Restrict`, więc nie da się usunąć terminu, który ma rezerwacje.
- **AppUser → Reservation (1:N):** `AppUser` dziedziczy po `IdentityUser`.
- **Status rezerwacji:** enum `Pending`, `Approved`, `Rejected` albo `Cancelled`, zapisywany w bazie jako tekst (`HasConversion<string>()`).
- **Względem przykładowego modelu z treści zadania:** data i usługa rezerwacji pochodzą z encji `TimeSlot`. Dzięki temu terminy i limity miejsc mogą być zarządzane osobno.
- **Seed:** 4 warsztaty i 6 terminów (`HasData` w `OnModelCreating`, zapisane w migracji), a także role i konta (`SeedData`).

## 5. Moduły

### 5.1. Użytkownik

| Funkcja | Realizacja |
|---|---|
| Rejestracja i logowanie | ASP.NET Core Identity. Własne strony `Register` i `Login` przypisują rolę `User`. |
| Przeglądanie usług | `Services/Index` (karty z ceną i czasem trwania), `Services/Details` (najbliższe terminy z liczbą wolnych miejsc) |
| Rezerwacja | `Reservations/Create`: wybór warsztatu i terminu, uwagi. Nowa rezerwacja ma status `Pending`. |
| Moje rezerwacje | `Reservations/Index`: wszystkie rezerwacje użytkownika z kolorowym statusem |
| Edycja i anulowanie | `Edit` (zmiana terminu wymaga ponownego zatwierdzenia) i `Cancel` (status `Cancelled`). Obie akcje działają tylko dla własnych, aktywnych i przyszłych rezerwacji. |

### 5.2. Administrator (obszar `Admin`)

| Funkcja | Realizacja |
|---|---|
| Dashboard | Aktywne rezerwacje, rezerwacje do zatwierdzenia, nadchodzące terminy, liczba użytkowników, przychód z zatwierdzonych rezerwacji oraz tabela obłożenia warsztatów z paskami postępu |
| Zarządzanie usługami | CRUD warsztatów. Jeden widok `Form` obsługuje dodawanie i edycję. |
| Zarządzanie terminami | CRUD terminów: wybór warsztatu, data (`datetime-local`), liczba miejsc |
| Zatwierdzanie i odrzucanie | `Reservations/Index` z filtrem statusu. Przyciski Zatwierdź i Odrzuć działają dla rezerwacji `Pending`. |

### 5.3. JavaScript i dynamiczny interfejs

- **AJAX:** po zmianie warsztatu lista terminów pobiera się z `/api/timeslots` (`fetch`) bez przeładowania strony. Przy pierwszym wyświetleniu serwer renderuje ją sam (wspólna metoda `TimeSlotQueries.AvailableAsync`).
- **Modal Bootstrap:** potwierdza anulowanie rezerwacji i usuwanie warsztatów lub terminów. Formularze mają atrybut `data-confirm`.
- **Wybór daty:** pole `datetime-local` ma ustawione `min` na bieżący czas, a przed wysłaniem formularza skrypt sprawdza, czy termin jest w przyszłości.
- **Walidacja:** jQuery Validation Unobtrusive na podstawie atrybutów modelu oraz licznik znaków w polach tekstowych.

## 6. Walidacja i reguły biznesowe

- **Atrybuty modelu:** `[Required]`, `[StringLength]`, `[Range]` (cena 0–10000, czas 15–600 min, miejsca 1–100), z komunikatami po polsku.
- **Rezerwacja na serwerze:** termin musi należeć do wybranego warsztatu, być w przyszłości i mieć wolne miejsce. Ten sam użytkownik nie może mieć dwóch aktywnych rezerwacji w jednym terminie.
- **Termin na serwerze:** data musi być w przyszłości, a liczba miejsc nie może być mniejsza od liczby aktywnych rezerwacji.
- **Bezpieczeństwo:** wszystkie akcje POST mają `[ValidateAntiForgeryToken]`. Użytkownik widzi i zmienia tylko własne rezerwacje (filtr po `UserId`).

## 7. Zrzuty ekranu

![Oferta](img/z4_oferta.png)

*Rys. 2. Strona główna — oferta warsztatów*

![Szczegóły warsztatu](img/z4_szczegoly.png)

*Rys. 3. Szczegóły warsztatu z terminami i wolnymi miejscami*

![Rejestracja](img/z4_rejestracja.png)

*Rys. 4. Rejestracja (Identity)*

![Nowa rezerwacja](img/z4_nowa.png)

*Rys. 5. Formularz rezerwacji — terminy ładowane dynamicznie*

![Walidacja](img/z4_walidacja.png)

*Rys. 6. Walidacja po stronie serwera — próba ponownej rezerwacji tego samego terminu*

![Moje rezerwacje](img/z4_moje.png)

*Rys. 7. Moje rezerwacje — statusy, edycja i anulowanie*

![Dashboard](img/z4_dashboard.png)

*Rys. 8. Dashboard administratora*

![Rezerwacje admin](img/z4_admin_rez.png)

*Rys. 9. Zatwierdzanie i odrzucanie rezerwacji z filtrem statusu*

![Warsztaty admin](img/z4_admin_uslugi.png)

*Rys. 10. Zarządzanie warsztatami*

![Terminy admin](img/z4_admin_terminy.png)

*Rys. 11. Zarządzanie terminami*

![Formularz terminu](img/z4_admin_termin_form.png)

*Rys. 12. Dodawanie terminu (wybór daty)*

![Widok mobilny](img/z4_mobile.png)

*Rys. 13. Widok na telefonie (390 px)*

## 8. Zgodność z wymaganiami

| Wymaganie | Realizacja |
|---|---|
| Model (2–3 powiązane tabele) | `Services`, `TimeSlots` i `Reservations` powiązane z `AspNetUsers` |
| Controller (CRUD, routing, walidacja) | CRUD warsztatów, terminów i rezerwacji, obszar `Admin`, trasa API, `ModelState` |
| View (layout, partiale, formularze) | `_Layout`, partiale (`_ServiceCard`, `_StatusBadge`, `_ConfirmModal`, `_Alerts`, `_Form`), formularze z tag helperami |
| JavaScript | walidacja, AJAX, modal, `datetime-local`, licznik znaków |
| CSS | własny `site.css` (kolory, karty, `:hover`, statusy) oraz Bootstrap 5 |
| Entity Framework | migracja `InitialCreate`, relacje, seed `HasData` |
| Identity | logowanie i rejestracja, role `Admin` i `User`, `[Authorize]` |
| Rozszerzenia | AJAX z wersją API (`/api/timeslots` i JS `fetch`) |
