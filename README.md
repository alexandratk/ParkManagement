## Setup and Running Locally

This starts both the SQL Server database and the API together:

```bash
docker-compose up --build -d
```

The API will be available at **http://localhost:8080**.

On first start the API applies any pending EF Core migrations automatically before accepting requests.

### Database credentials

| Setting | Value |
|---|---|
| Host | `127.0.0.1:11433` |
| Database | `ParkManagement` |
| Username | `sa` |
| Password | `ParkManagement_2026!` |

---

## Seed Data
After database seed, you would get Park with Id: `7828e551-bd7c-4b73-88cc-9c5ed2529b8e` and 10 parking slots

---

## assupmtions

- **Multiple parks exist** The system is designed to support multiple park facilities. This is why `parkId` is a required field on both the `GET /Parking` (get park info) and `POST /Parking` (take a parking space) endpoints - requests must be scoped to a specific park. The exit endpoint (`POST /Parking/exit`) does not require a `parkId` because a vehicle registration number uniquely identifies the active assignment across the system.

---

## questions

**Duration / reservation at entry time:**
The acceptance criteria do not specify whether the parking duration needs to be declared when a vehicle enters. Currently the endpoint takes no expected duration - the charge is calculated purely at exit based on elapsed time. Some clarification would be needed:

- Should the entry request accept an **expected end time** (or expected duration), and should an additional charge be calculated if the vehicle stays beyond that?
- Alternatively, should the system offer **predefined duration tiers** (e.g. 1 hour, 2 hours, all day) that the caller selects at entry, with overstay penalties applied at exit?

This would affect both the `POST /Parking` request schema and the exit charge calculation logic.
