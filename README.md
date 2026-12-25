# Stripe Chess Workshop

A .NET 10 booking API in development for a fictional chess academy. Guests will reserve a seat and pay through Stripe Checkout. The central engineering challenge is deciding when to confirm a booking, even if a payment fails or Stripe delivers the same notification twice.

**Current status** — Visitors can browse workshops and filter for upcoming sessions. The ASP.NET Core Minimal API uses in-memory sample data. Booking, database persistence and Stripe integration are planned. You can run the API without a database or Stripe credentials.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then run these commands from the repository root.

```sh
dotnet build StripeChessWorkshop.slnx
dotnet test StripeChessWorkshop.slnx --no-build
dotnet run --project StripeChessWorkshop.Api --launch-profile http
```

The build restores dependencies. A passing test run currently verifies only that xUnit can discover and execute the placeholder test.

## Browse workshops

With the API running, open either request in your browser.

| Request | Expected result immediately after startup |
| --- | --- |
| [GET /api/workshops](http://localhost:5124/api/workshops) | All four sample workshops, including one past session |
| [GET /api/workshops?upcoming=true](http://localhost:5124/api/workshops?upcoming=true) | Three workshops starting after the current time, nearest first |

Both requests return a JSON array sorted by start time in ascending order. Each workshop includes `id`, `title`, `startsAt`, `price` and `availableSeats`. Passing `upcoming=false` returns all workshops. If no workshops match, the API returns HTTP 200 OK with `[]`.

The API creates the sample workshops once at startup. Their IDs and start times stay the same across requests and change when you restart the application.

The [OpenAPI document](http://localhost:5124/openapi/v1.json) is available in Development. Stop the server with Ctrl+C.

## Planned booking flow

1. A guest selects a workshop and provides a name and email address.
2. The API creates a pending booking, records the agreed price in SEK and holds one seat for 30 minutes.
3. The guest pays through [Stripe Checkout in a sandbox](https://docs.stripe.com/testing). The project will use test payments only.
4. The API verifies the webhook signature and checks the payment against the booking. Confirmation must work even if the guest closes the browser before returning from Checkout.

## Planned xUnit scenarios

| Scenario | Expected behaviour |
| --- | --- |
| Payment fails for a pending booking | The booking stays unconfirmed. No confirmation email is requested. |
| The same successful payment notification arrives twice | The API records one successful payment, confirms the booking once and requests one confirmation email. |

Checking the final booking status alone would miss a duplicate email. The second test should also count confirmation requests.

## Next design challenge

Suppose a guest pays five seconds before the last seat's hold expires, but the webhook arrives five seconds after expiry. How can the API honour that payment without offering the seat to another guest in the meantime? This case will guide the concurrency and integration tests.
