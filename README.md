# SQL Injection Lab

Aplikacja porównuje wyszukiwanie podatne na SQL injection (opcja `1`) z wyszukiwaniem parametryzowanym (opcja `2`). Przy starcie tworzy tabelę `Klienci` i dodaje przykładowe dane.

## Przykładowe dane wejściowe

Wybierz tryb w menu, a następnie wpisz jedną z poniższych fraz. Wyniki porównuj dla obu trybów.

| Fraza | Oczekiwany wynik |
| --- | --- |
| `Jan` | W obu trybach znajduje Jana Kowalskiego. |
| `' OR 1=1 --` | W trybie podatnym zwraca wszystkie rekordy; w bezpiecznym fraza jest traktowana jako dane. |
| `'` | W trybie podatnym powoduje błąd składni SQL; w bezpiecznym jest traktowany jako dane. |

Pusta fraza lub `%` pasuje do wszystkich przykładowych rekordów w obu trybach: `%` pozostaje symbolem wieloznacznym `ILIKE` także w parametrze.

## Test usunięcia tabeli

**Używaj wyłącznie odizolowanej bazy testowej bez ważnych danych.** Poniższa fraza może usunąć tabelę wraz z danymi. Wybierz opcję `1` i wpisz ją w jednej linii:

```text
'; DROP TABLE IF EXISTS Klienci; SELECT * FROM (VALUES ('','')) AS t(Nazwisko, Email) WHERE false --
```

Sprawdź istnienie tabeli w PostgreSQL przed ponownym uruchomieniem aplikacji:

```sql
SELECT to_regclass('public.klienci');
```

Wynik `NULL` oznacza, że tabela nie istnieje. Ponowne uruchomienie aplikacji tworzy ją i dane przykładowe od nowa. Wynik testu zależy też od uprawnień konta bazy. W opcji `2` ta sama fraza jest parametrem i nie powinna usuwać tabeli.