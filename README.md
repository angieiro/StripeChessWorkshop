# Stripe Chess Workshop

A .NET 10 booking API in development for a fictional chess academy. Guests will reserve a seat and pay through Stripe Checkout. The central engineering challenge is deciding when to confirm a booking, even if a payment fails or Stripe delivers the same notification twice.

**Current status** — The ASP.NET Core Minimal API and xUnit projects are set up. The API serves the template weather forecast endpoint, and the test project contains one empty test. Booking, persistence and Stripe integration are still planned. No database or Stripe credentials are needed to run the project today.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then run these commands from the repository root.

```sh
dotnet build StripeChessWorkshop.slnx
dotnet test StripeChessWorkshop.slnx --no-build
dotnet run --project StripeChessWorkshop.Api --launch-profile http
```

The build restores dependencies. A passing test run currently verifies only that xUnit can discover and execute the placeholder test.

With the API running, open [the sample endpoint](http://localhost:5124/weatherforecast) to see five forecasts in JSON. The [OpenAPI document](http://localhost:5124/openapi/v1.json) is available in Development. Stop the server with Ctrl+C.

## Planned booking flow

1. A guest selects a workshop and provides a name and email address.
2. The API creates a pending booking, records the agreed price in SEK and holds one seat for 30 minutes.
3. The guest pays through [Stripe Checkout in a sandbox](https://docs.stripe.com/testing). The project will use test payments only.
4. The API verifies the webhook signature and checks the payment against the booking. Confirmation must work even if the guest closes the browser before returning from Checkout.

## First two xUnit scenarios

| Scenario | Expected behaviour |
| --- | --- |
| Payment fails for a pending booking | The booking stays unconfirmed. No confirmation email is requested. |
| The same successful payment notification arrives twice | The API records one successful payment, confirms the booking once and requests one confirmation email. |

Checking the final booking status alone would miss a duplicate email. The second test should also count confirmation requests.

## Next design challenge

Suppose a guest pays five seconds before the last seat's hold expires, but the webhook arrives five seconds after expiry. How can the API honour that payment without offering the seat to another guest in the meantime? This case will guide the concurrency and integration tests.
