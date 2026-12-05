# SeatHub

An event ticketing platform with live seat booking. It can be used by any company that has events and wants to manage its tickets correctly.

**Why?** A learning project to practise .NET, Angular, Docker and AWS on a domain with real concurrency problems.

## The domain

### Roles
- **Customer:** books tickets for events.
- **Organizer:** owns their events and only sees their own data.
- **Admin:** approves events.
- **Gate staff:** scans tickets at the door to validate them.

### Features
- **Venues:** each venue has a seat layout: sections, rows, seats.
- **Events:** go from Draft → PendingApproval → Published → OnSale → SoldOut → Completed. An event can be Cancelled, which refunds everyone.
- **Ticket tiers:** VIP, Standard and so on, each with its own price.
- **Seat holds:** selected seats are reserved for 10 minutes, then freed if not paid.
- **Orders and payments:** a fake payment provider. If a payment is retried, the customer is never charged twice.
- **Tickets:** a PDF with a QR code, stored in S3. Can be scanned only once.
- **Live seat map:** when a seat is held or paid, it turns grey instantly for everyone viewing the event.
- **Reports:** sales per event, tier and day, written in raw SQL with Dapper.

## The core problem

Two customers click the same seat at the same moment. Only one of them must get it.

## Status

- **Week 1:** Events API with read endpoints (`GET /api/events`, `GET /api/events/{id}`). Data is in memory for now.

## How to run

```
dotnet run --project src/SeatHub.Api
```

Then open `src/SeatHub.Api/SeatHub.Api.http` and send the requests.
