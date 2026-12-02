
import requests

BASE_URL = "http://localhost:5000"

passed = 0
failed = 0

def test(name, response, expected):
    global passed, failed

    if response.status_code == expected:
        print(f"[PASS] {name} - {response.status_code}")
        passed += 1
    else:
        print(f"[FAIL] {name} - {response.status_code}")
        failed += 1

print("===== KASPIAPP API TESTING =====")

# 1. Серверді тексеру
r = requests.get(BASE_URL)
test("Серверді тексеру", r, 200)

# 2. Шоттар тізімі
r = requests.get(BASE_URL + "/api/accounts")
test("Барлық шоттарды алу", r, 200)

# 3. Бір шотты алу
r = requests.get(BASE_URL + "/api/accounts/1001")
test("Шотты ID арқылы іздеу", r, 200)

# 4. Жаңа шот құру
new_account = {
    "owner": "TestUser",
    "phone": "700000003",
    "balance": 20000
}

r = requests.post(
    BASE_URL + "/api/accounts",
    json=new_account
)
test("Жаңа шот құру", r, 201)

# Жасалған шоттың ID нөмірі
account_id = r.json()["id"] if r.status_code == 201 else None

# 5. Шотты жаңарту
if account_id:
    update_data = {
        "owner": "UpdatedUser",
        "phone": "700000004"
    }

    r = requests.put(
        f"{BASE_URL}/api/accounts/{account_id}",
        json=update_data
    )
    test("Шотты жаңарту", r, 200)

# 6. Ақша аудару
transfer_data = {
    "fromAccountId": 1001,
    "toAccountId": 1002,
    "amount": 1000
}

r = requests.post(
    BASE_URL + "/api/transfers",
    json=transfer_data
)
test("Ақша аудару", r, 201)

# 7. Қате аударымды тексеру
bad_transfer = {
    "fromAccountId": 1001,
    "toAccountId": 1001,
    "amount": 1000
}

r = requests.post(
    BASE_URL + "/api/transfers",
    json=bad_transfer
)
test("Бір шотқа аударуға тыйым салу", r, 400)

# 8. Шотты жою
if account_id:
    r = requests.delete(
        f"{BASE_URL}/api/accounts/{account_id}"
    )
    test("Шотты жою", r, 204)

print("\n===== TEST RESULTS =====")
print("Өткен тесттер:", passed)
print("Қате тесттер:", failed)
print("Барлығы:", passed + failed)
