# DialTruck — new application scaffold

This is a new project scaffold inspired by the public DialTruck website, not a copy of its source code. It keeps the public-site content direction (Coimbatore septic tank cleaning, wastewater block cleaning, soap pit cleaning, same-day service, transparent pricing, local coverage and phone/WhatsApp contact) and establishes the first Angular + ASP.NET Core + PostgreSQL foundation.

## Prerequisites
- Node.js 20+ and npm
- Angular CLI 16 (`npm install -g @angular/cli@16`)
- .NET SDK 8
- PostgreSQL 15+

## Frontend
```bash
cd frontend
npm install
npm start
```
Open http://localhost:4200.

## Backend
Set `ConnectionStrings__DefaultConnection` in your environment before running. Example for local development:
```bash
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=dialtruck_dev;Username=postgres;Password=YOUR_LOCAL_PASSWORD'
cd backend/DialTruck.Api
dotnet restore
dotnet run
```
Swagger is enabled in Development. The health endpoint is `/api/health`.

## Important
- This is the initial scaffold and landing page, not yet a production-ready booking/payment system.
- No real payment is processed yet. Razorpay must be implemented server-side with signature verification and webhooks before production use.
- Authentication, bookings, admin CRM, Google Places lead discovery, SMS/email and technician workflows are planned next.
- Do not commit secrets. Use environment variables or a secret manager.
- Replace the sample contact/WhatsApp target only after the business confirms the official contact channel.
