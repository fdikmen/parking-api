# Parking Garage API

A .NET 8 REST API for tracking cars in a parking garage and calculating parking fees.

## Requirements

- Docker with Docker Compose
- .NET 8 SDK (for local tests)

## Run

```bash
docker compose up --build
```

The API runs at `http://localhost:8080`.
Database migrations run at startup.

To stop the containers:

```bash
docker compose down
```

## Tests

```bash
dotnet test
```

## API examples

Enter a car:

```bash
curl -X POST http://localhost:8080/entries \
  -H "Content-Type: application/json" \
  -d '{"licensePlate":"  ab12 cd  "}'
```

Response:

```json
{"licensePlate":"AB12 CD","entryTime":"2026-12-09T14:45:35.8132765+00:00"}
```

Get the garage status:

```bash
curl http://localhost:8080/status
```

Response:

```json
{"capacity":50,"freeSpaces":49,"cars":[{"licensePlate":"AB12 CD","entryTime":"2026-12-09T14:45:35.813276+00:00"}]}
```

Exit a car:

```bash
curl -X POST http://localhost:8080/exits \
  -H "Content-Type: application/json" \
  -d '{"licensePlate":"ab12 cd"}'
```

Response:

```json
{"licensePlate":"AB12 CD","entryTime":"2026-12-09T14:45:35.813276+00:00","exitTime":"2026-12-09T14:45:35.907274+00:00","duration":"00:00:00.0939980","fee":0}
```

Duplicate entry:

```bash
curl -i -X POST http://localhost:8080/entries \
  -H "Content-Type: application/json" \
  -d '{"licensePlate":"duplicate-409"}'
```

Response:

```json
{"title":"License plate already inside","status":409,"detail":"A car with this license plate is already inside."}
```

Unknown exit:

```bash
curl -i -X POST http://localhost:8080/exits \
  -H "Content-Type: application/json" \
  -d '{"licensePlate":"UNKNOWN-404"}'
```

Response:

```json
{"title":"Car not inside","status":404,"detail":"The car is not inside the garage."}
```

## Fee rules

- The first 30 minutes are free.
- Parking after the free period costs EUR 2 per started hour.
- The fee is capped at EUR 15 per 24-hour period.

## HTTP error codes

| Code | Meaning |
|------|---------|
| 400 | Invalid or empty license plate |
| 404 | Car is not inside the garage |
| 409 | Garage is full or license plate is already inside |
| 409 | PostgreSQL serialization conflict |

## Configuration

The Docker Compose API uses these environment variables:

- `Garage__Capacity`: Number of parking spaces (default: `50`)
- `ConnectionStrings__Default`: PostgreSQL connection string
