# DialTruck implementation plan

## Milestone 1 — New foundation (this package)
- Responsive public landing page inspired by DialTruck's publicly visible content and brand positioning.
- Service cards, how-it-works, Coimbatore coverage, FAQ and booking request UI.
- Angular 16 module-based app scaffold.
- ASP.NET Core 8 API scaffold, PostgreSQL EF Core context, health endpoint, active services endpoint and CORS configuration.

## Milestone 2 — Authentication
- ASP.NET Core Identity, customer registration, login, logout, email/mobile verification and password reset.
- Role policy for Customer, Technician, Sales, Manager, Admin and SuperAdmin.
- Do not trust client-supplied roles.

## Milestone 3 — Booking
- Service catalog and pricing, address and map pin, service problem details, media upload, slot availability, booking state history and cancellation/reschedule.
- Persist booking before initiating payment; idempotency for retries.

## Milestone 4 — Payments
- Razorpay order creation server-side, payment signature verification, webhook verification, payment ledger and refund handling.
- Booking is not marked paid from frontend callback alone. Keep secrets server-side.

## Milestone 5 — Technician and operations
- Dispatch, technician assignment, job status updates, before/after evidence, customer approval of extra work, invoices and review/rebook.

## Milestone 6 — Admin and CRM
- Dashboard, customers, services/pricing, payment reconciliation, reports, audit logs and lead pipeline.

## Milestone 7 — Google Places leads and outreach
- Official Google Places API with field masks, usage/cost controls, deduplication and admin review.
- Respect Google Maps Platform terms and privacy requirements. Avoid scraping Maps HTML.
- Proposal generation, consent-aware SMS/email, suppression/do-not-contact, follow-up schedule and campaign audit.

## Before production
- Add automated tests, migrations review, logging, rate limits, secure upload storage, secrets management, HTTPS, backups, monitoring and deployment configuration.
- Confirm business service areas, current prices, official phone/WhatsApp number, terms, privacy and refund policies.
