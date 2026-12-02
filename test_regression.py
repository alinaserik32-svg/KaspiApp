
import requests
import pytest

BASE_URL = "http://localhost:5000"


# 1. Сервердің жұмысын тексеру
def test_server():
    response = requests.get(BASE_URL)
    assert response.status_code == 200


# 2. Шоттар тізімін алу
def test_get_accounts():
    response = requests.get(f"{BASE_URL}/api/accounts")
    assert response.status_code == 200
    assert isinstance(response.json(), list)


# 3. ID бойынша шотты табу
def test_get_account_by_id():
    response = requests.get(f"{BASE_URL}/api/accounts/1001")
    assert response.status_code == 200
    assert response.json()["id"] == 1001


# 4. Жоқ шотты іздеу
def test_account_not_found():
    response = requests.get(f"{BASE_URL}/api/accounts/999999")
    assert response.status_code == 404


# 5. Жаңа шот ашу және жою
def test_create_and_delete_account():
    account = {
        "owner": "RegressionTest",
        "phone": "700000099",
        "balance": 10000
    }

    create_response = requests.post(
        f"{BASE_URL}/api/accounts",
        json=account
    )

    print("STATUS:", create_response.status_code)
    print("RESPONSE:", create_response.text)

    assert create_response.status_code == 201

    account_id = create_response.json()["id"]

    delete_response = requests.delete(
        f"{BASE_URL}/api/accounts/{account_id}"
    )

    assert delete_response.status_code == 204


# 6. Қате аударымды тексеру
def test_invalid_transfer():
    transfer = {
        "fromAccountId": 1001,
        "toAccountId": 1001,
        "amount": 1000
    }

    response = requests.post(
        f"{BASE_URL}/api/transfers",
        json=transfer
    )

    assert response.status_code == 400
