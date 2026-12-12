#!/usr/bin/env bash
# Запускає 4 запити (2 звичайні + 2 атаки) і друкує відповіді.
# Використання: ./run-checks.sh  (застосунок має працювати на http://localhost:5000)
BASE=${BASE:-http://localhost:5000}

req() {
  echo "### $1"
  echo "\$ $2"
  eval "$2"
  echo; echo
}

req "1. Звичайний пошук alice (має повернути лише її нотатки)" \
    "curl -s -w '\nHTTP %{http_code}' -G '$BASE/notes/search' -H 'X-User: alice' --data-urlencode 'q=мам'"
req "2. АТАКА SQL-ін'єкція: q=' OR 1=1 --" \
    "curl -s -w '\nHTTP %{http_code}' -G '$BASE/notes/search' -H 'X-User: alice' --data-urlencode \"q=' OR 1=1 --\""
req "3. Звичайний запит: alice відкриває свою нотатку №1" \
    "curl -s -w '\nHTTP %{http_code}' '$BASE/notes/1' -H 'X-User: alice'"
req "4. АТАКА IDOR: alice відкриває нотатку bob №3" \
    "curl -s -w '\nHTTP %{http_code}' '$BASE/notes/3' -H 'X-User: alice'"
req "5. Валідація: занадто довгий q (60 символів)" \
    "curl -s -w '\nHTTP %{http_code}' -G '$BASE/notes/search' -H 'X-User: alice' --data-urlencode 'q=$(printf 'a%.0s' {1..60})'"
