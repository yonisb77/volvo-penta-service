"""Röktest mot en körande app med riktig databas (SQL Server eller PostgreSQL).

Integrationstesterna i backend/tests kör mot en databas i minnet. Den översätter inte
frågorna till SQL, så ett fel som bara syns mot en riktig databas fångas här i stället.
Testet går igenom hela kedjan med alla tre rollerna och anropar varje endpoint minst en gång.

Kör: python .github/scripts/smoke.py http://localhost:8080
Databasen ska vara nyss skapad med demodatan, eftersom testet skapar råd och konton.
"""

import json
import sys
import urllib.error
import urllib.request
from datetime import date, timedelta

BASE = sys.argv[1].rstrip("/") if len(sys.argv) > 1 else "http://localhost:8080"
PASSWORD = "Demo123!"


def call(method, path, token=None, body=None, expect=200):
    data = json.dumps(body).encode() if body is not None else None
    request = urllib.request.Request(BASE + path, data=data, method=method)
    request.add_header("Accept", "application/json")
    if data is not None:
        request.add_header("Content-Type", "application/json")
    if token:
        request.add_header("Authorization", f"Bearer {token}")
    try:
        with urllib.request.urlopen(request) as response:
            status, text = response.status, response.read().decode()
    except urllib.error.HTTPError as error:
        status, text = error.code, error.read().decode()
    if status != expect:
        sys.exit(f"FEL: {method} {path} gav {status}, väntade {expect}\n{text[:500]}")
    print(f"ok  {status} {method} {path}")
    return json.loads(text) if text.startswith(("{", "[")) else None


def login(email, password=PASSWORD):
    return call("POST", "/api/auth/login", body={"email": email, "password": password})["token"]


def main():
    call("GET", "/api/health")
    call("GET", "/api/advice", expect=401)

    sara = login("sara.lindqvist@exempel.se")
    jonas = login("jonas.berg@exempel.se")
    maria = login("maria.sund@exempel.se")
    lina = login("lina.ek@exempel.se")

    # Analytikern: läsa, söka motor, skicka råd, statistik.
    call("GET", "/api/me", sara)
    dealers = call("GET", "/api/dealers", sara)
    norrkust = next(d["id"] for d in dealers if d["name"].startswith("Norrkust"))
    vastkust = next(d["id"] for d in dealers if d["name"].startswith("Västkust"))
    advice = call("GET", "/api/advice", sara)
    assert len(advice) >= 5, "för få råd i demodatan"
    call("GET", "/api/advice?status=Skickat", sara)
    call("GET", "/api/advice?overdue=true", sara)
    call("GET", f"/api/advice?dealerId={vastkust}", sara)
    call("GET", f"/api/advice/{advice[0]['id']}", sara)
    call("GET", "/api/engines/d13-2041187", sara)
    call("GET", "/api/engines/D13-2041187/advice", sara)
    call("GET", "/api/engines/FINNS-INTE", sara, expect=404)
    call("GET", "/api/stats", sara)
    due = (date.today() + timedelta(days=10)).isoformat()

    def new_advice(title):
        return call("POST", "/api/advice", sara, {
            "engineSerialNumber": "D13-2041187", "type": "Elsystem", "title": title,
            "description": "Spänningen faller vid start.", "recommendedCheck": "Mät laddningen.",
            "urgency": "Normal", "dueDate": due,
        }, expect=201)["id"]

    def update(title):
        return {"title": title, "description": "Spänningen faller vid start.",
                "recommendedCheck": "Mät laddningen.", "urgency": "Hog", "dueDate": due}

    # Kedjan: skicka, ändra, tilldela, rapportera, bedöma.
    first = new_advice("Röktest kedja")
    call("PUT", f"/api/advice/{first}", sara, update("Röktest kedja, ändrad"))
    call("GET", "/api/advice", jonas)
    technicians = call("GET", "/api/technicians", jonas)
    lina_id = next(t["id"] for t in technicians if t["email"] == "lina.ek@exempel.se")
    call("PUT", f"/api/advice/{first}/assignment", jonas, {"technicianId": lina_id})
    call("GET", "/api/advice", lina)
    call("GET", f"/api/advice/{first}", lina)
    call("GET", "/api/engines/D13-2041187/advice", lina)
    call("POST", f"/api/advice/{first}/report", lina,
         {"outcome": "FelBekraftat", "action": "Bytte batteri.", "hours": 1.5}, expect=201)
    call("PUT", f"/api/advice/{first}", sara, update("För sent"), expect=409)
    call("POST", f"/api/advice/{first}/assessment", sara, {"verdict": "Ratt"}, expect=201)

    # Avvisa och skicka om.
    second = new_advice("Röktest avvisa")
    call("POST", f"/api/advice/{second}/rejection", jonas, {"reason": "Fel återförsäljare."})
    call("POST", f"/api/advice/{second}/resend", sara, {"dealerId": vastkust}, expect=409)
    call("POST", f"/api/advice/{second}/resend", sara, {"dealerId": norrkust})
    call("GET", f"/api/advice/{second}", maria)
    call("GET", f"/api/advice/{second}", jonas, expect=404)

    # Teknikerkonton: lägga till, inaktivera, råd tillbaka till inkorgen.
    created = call("POST", "/api/technicians", jonas,
                   {"name": "Röktest Tekniker", "email": "roktest@exempel.se"}, expect=201)
    tech_id = created["technician"]["id"]
    temporary = created["temporaryPassword"]
    roktest = login("roktest@exempel.se", temporary)
    call("GET", "/api/advice", roktest, expect=403)
    call("POST", "/api/me/password", roktest,
         {"currentPassword": temporary, "newPassword": "Röktest123"}, expect=204)
    call("GET", "/api/advice", roktest)
    third = new_advice("Röktest inaktivera")
    call("PUT", f"/api/advice/{third}/assignment", jonas, {"technicianId": tech_id})
    call("PATCH", f"/api/technicians/{tech_id}", jonas, {"active": False})
    back = call("GET", f"/api/advice/{third}", jonas)
    assert back["status"] == "Skickat", "rådet gick inte tillbaka till inkorgen"
    call("PATCH", f"/api/technicians/{tech_id}", jonas, {"active": True})

    # Roller och andras data.
    call("GET", "/api/stats", jonas, expect=403)
    call("GET", "/api/technicians", sara, expect=403)
    call("GET", "/api/finns-inte", sara, expect=404)

    stats = call("GET", "/api/stats", sara)
    assert stats["accuracy"], "träffsäkerheten saknas trots en rapport"
    print("Röktestet gick igenom.")


if __name__ == "__main__":
    main()
