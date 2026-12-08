import { environment } from '../../environments/environment';

import { Component, EventEmitter, Output } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../auth.service';
import { Booking, BookingService } from '../booking.service';
import { HttpClient } from '@angular/common/http';
import { CreateBookingRequest } from '../booking.service';
import {
  PaymentHistoryItem,
  PaymentOrder,
  PaymentService
} from '../payment.service';


type CustomerSection =
  | 'overview'
  | 'booking'
  | 'bookings'
  | 'payments'
  | 'profile'
  | 'support';

@Component({
  selector: 'dt-customer-dashboard',
  templateUrl: './customer-dashboard.component.html',
  styleUrls: ['./customer-dashboard.component.css']
})
export class CustomerDashboardComponent {
  @Output() closeDashboard = new EventEmitter<void>();
  @Output() bookService = new EventEmitter<void>();
  @Output() viewBookings = new EventEmitter<void>();
  @Output() viewPayments = new EventEmitter<void>();
  @Output() logoutRequested = new EventEmitter<void>();

  activeSection: CustomerSection = 'overview';

  bookings: Booking[] = [];
  bookingsLoading = false;
  bookingsError = '';

  services: Array<{
  id: string;
  name: string;
  slug: string;
  description: string;
}> = [];

servicesLoading = false;
servicesError = '';
bookingSubmitting = false;
bookingSuccess = '';
bookingError = '';
createdBookingId = '';

// Payment history
payments: PaymentHistoryItem[] = [];
paymentsLoading = false;
paymentsError = '';
paymentMessage = '';
paymentError = '';
payingBookingId: string | null = null;

// Expose the booking records to the payment section.
eligibleBookings: Booking[] = [];

get totalPayments(): number {
  return this.payments.length;
}

get successfulPayments(): number {
  return this.payments.filter(
    payment => payment.status?.toLowerCase() === 'paid'
  ).length;
}

get totalPaidAmount(): number {
  return this.payments
    .filter(payment => payment.status?.toLowerCase() === 'paid')
    .reduce((total, payment) => total + payment.amount, 0);
}

bookingForm: CreateBookingRequest = {
  serviceName: '',
  propertyType: '',
  address: '',
  area: '',
  postalCode: '',
  description: '',
  preferredDate: ''
};

get minimumBookingDate(): string {
  const tomorrow = new Date();
  tomorrow.setDate(tomorrow.getDate() + 1);

  const year = tomorrow.getFullYear();
  const month = String(tomorrow.getMonth() + 1).padStart(2, '0');
  const day = String(tomorrow.getDate()).padStart(2, '0');

  return `${year}-${month}-${day}`;
}

  constructor(
  public auth: AuthService,
  private bookingService: BookingService,
  private http: HttpClient,
  private paymentService: PaymentService
) {}

  get customerName(): string {
    return this.auth.getCurrentUser()?.fullName || 'Customer';
  }

  get customerEmail(): string {
    return this.auth.getCurrentUser()?.email || '';
  }

  get totalBookings(): number {
    return this.bookings.length;
  }

  get pendingBookings(): number {
    return this.bookings.filter(b =>
      ['Pending', 'Requested', 'AwaitingQuotation'].includes(b.status)
    ).length;
  }

   selectSection(section: CustomerSection): void {
  this.activeSection = section;

  if (section === 'bookings') {
    this.loadBookings();
  }

  if (section === 'payments') {
    this.loadCustomerPayments();
  }
}

  requestBooking(): void {
  this.activeSection = 'booking';

  if (this.services.length === 0 && !this.servicesLoading) {
    this.loadServices();
  }

  this.bookingError = '';
  this.bookingSuccess = '';
}

  requestBookings(): void {
    this.selectSection('bookings');
  }

  requestPayments(): void {
    this.activeSection = 'payments';
  }

  loadBookings(): void {
    if (!this.auth.isLoggedIn() || this.bookingsLoading) {
      return;
    }

    this.bookingsLoading = true;
    this.bookingsError = '';

    this.bookingService.getMyBookings().subscribe({
      next: bookings => {
        this.bookings = bookings || [];
        this.bookingsLoading = false;
      },
      error: (error: HttpErrorResponse) => {
        this.bookingsLoading = false;

        if (error.status === 401) {
          this.bookingsError =
            'Your session expired. Please log in again.';
        } else if (error.status === 0) {
          this.bookingsError =
            'Cannot connect to DialTruck. Check that the backend is running.';
        } else {
          this.bookingsError =
            error.error?.message || 'Unable to load your bookings.';
        }
      }
    });
  }

  refreshBookings(): void {
    this.loadBookings();
  }

  requestPaymentsFromParent(): void {
    this.viewPayments.emit();
  }

  logout(): void {
    this.logoutRequested.emit();
  }

  close(): void {
    this.closeDashboard.emit();
  }

  loadServices(): void {
  this.servicesLoading = true;
  this.servicesError = '';

  this.http.get<typeof this.services>(
    `${environment.apiBaseUrl}/api/services`
  ).subscribe({
    next: services => {
      this.services = services ?? [];
      this.servicesLoading = false;

      if (
        this.services.length > 0 &&
        !this.services.some(
          service => service.name === this.bookingForm.serviceName
        )
      ) {
        this.bookingForm.serviceName = this.services[0].name;
      }
    },
    error: error => {
      this.servicesLoading = false;
      this.servicesError =
        error.error?.message || 'Unable to load available services.';
    }
  });
}

submitCustomerBooking(): void {
  if (this.bookingSubmitting) {
    return;
  }

  this.bookingError = '';
  this.bookingSuccess = '';
  this.createdBookingId = '';

  const request: CreateBookingRequest = {
    serviceName: this.bookingForm.serviceName.trim(),
    propertyType: this.bookingForm.propertyType.trim(),
    address: this.bookingForm.address.trim(),
    area: this.bookingForm.area.trim(),
    postalCode: this.bookingForm.postalCode?.trim() || undefined,
    description: this.bookingForm.description?.trim() || undefined,
    preferredDate: this.bookingForm.preferredDate
      ? new Date(
          `${this.bookingForm.preferredDate}T12:00:00`
        ).toISOString()
      : undefined
  };

  if (!request.serviceName || !request.propertyType ||
      !request.address || !request.area) {
    this.bookingError = 'Please complete all required fields.';
    return;
  }

  this.bookingSubmitting = true;

  this.bookingService.createBooking(request).subscribe({
    next: booking => {
      this.bookingSubmitting = false;
      this.createdBookingId = booking.id;
      this.bookingSuccess =
        'Your booking request was submitted successfully.';

      this.bookings = [booking, ...this.bookings];

      this.bookingForm = {
        serviceName: this.services[0]?.name || '',
        propertyType: '',
        address: '',
        area: '',
        postalCode: '',
        description: '',
        preferredDate: ''
      };
    },
    error: error => {
      this.bookingSubmitting = false;

      this.bookingError =
        error.error?.message ||
        'Unable to submit your booking. Please try again.';
    }
  });
}

loadCustomerPayments(): void {
  if (!this.auth.isLoggedIn() || this.paymentsLoading) {
    return;
  }

  this.paymentsLoading = true;
  this.paymentsError = '';
  this.paymentMessage = '';
  this.paymentError = '';

  this.paymentService.getMyPayments().subscribe({
    next: payments => {
      this.payments = payments ?? [];
      this.paymentsLoading = false;
    },
    error: (error: HttpErrorResponse) => {
      this.paymentsLoading = false;

      if (error.status === 401) {
        this.paymentsError = 'Your session expired. Please log in again.';
      } else if (error.status === 0) {
        this.paymentsError =
          'Cannot connect to DialTruck. Check that the backend is running.';
      } else {
        this.paymentsError =
          error.error?.message || 'Unable to load payment history.';
      }
    }
  });

  this.bookingService.getMyBookings().subscribe({
    next: bookings => {
      this.eligibleBookings = (bookings ?? []).filter(booking =>
        booking.quotedAmount != null &&
        booking.quotedAmount > 0 &&
        !['Cancelled', 'Completed', 'Paid'].includes(booking.status)
      );
    },
    error: () => {
      // Payment history remains visible even if bookings cannot be loaded.
      this.eligibleBookings = [];
    }
  });
}

refreshCustomerPayments(): void {
  if (this.paymentsLoading) {
    return;
  }

  this.loadCustomerPayments();
}


payForBooking(booking: Booking): void {
  if (this.payingBookingId) {
    return;
  }

  if (!this.auth.isLoggedIn()) {
    this.paymentError = 'Please log in before making a payment.';
    return;
  }

  if (
    !booking.quotedAmount ||
    booking.quotedAmount <= 0 ||
    ['Cancelled', 'Completed', 'Paid'].includes(booking.status)
  ) {
    this.paymentError = 'This booking is not eligible for payment.';
    return;
  }

  this.paymentError = '';
  this.paymentMessage = '';
  this.payingBookingId = booking.id;

  this.paymentService.createOrder(booking.id).subscribe({
    next: (order: PaymentOrder) => {
      this.openCustomerRazorpayCheckout(order);
    },
    error: (error: HttpErrorResponse) => {
      this.payingBookingId = null;
      this.paymentError =
        error.error?.message || 'Unable to create a payment order.';
    }
  });
}

private async openCustomerRazorpayCheckout(
  order: PaymentOrder
): Promise<void> {
  try {
    await this.paymentService.loadCheckoutScript();

    const RazorpayConstructor = (window as any).Razorpay;

    if (!RazorpayConstructor) {
      throw new Error('Razorpay checkout failed to initialize.');
    }

    const checkout = new RazorpayConstructor({
      key: order.keyId,
      amount: order.amount,
      currency: order.currency,
      name: 'DialTruck',
      description: order.serviceName,
      order_id: order.orderId,
      theme: {
        color: '#008b8b'
      },
      handler: (response: {
        razorpay_order_id: string;
        razorpay_payment_id: string;
        razorpay_signature: string;
      }) => {
        this.paymentService.verifyPayment({
          orderId: response.razorpay_order_id,
          paymentId: response.razorpay_payment_id,
          signature: response.razorpay_signature
        }).subscribe({
          next: result => {
            this.payingBookingId = null;
            this.paymentMessage =
              result.message || 'Payment verified successfully.';

            this.loadCustomerPayments();
            this.loadBookings();
          },
          error: (error: HttpErrorResponse) => {
            this.payingBookingId = null;
            this.paymentError =
              error.error?.message ||
              'Payment verification failed. Contact support before retrying.';
          }
        });
      },
      modal: {
        ondismiss: () => {
          this.payingBookingId = null;
          this.paymentMessage = 'Payment checkout was closed.';
        }
      }
    });

    checkout.open();
  } catch (error) {
    this.payingBookingId = null;
    this.paymentError = error instanceof Error
      ? error.message
      : 'Unable to open Razorpay checkout.';
  }
}

printCustomerReceipt(payment: PaymentHistoryItem): void {
  if (
    payment.status?.toLowerCase() !== 'paid' ||
    !payment.razorpayPaymentId
  ) {
    this.paymentError =
      'A verified payment is required to generate a receipt.';
    return;
  }

  const receiptWindow = window.open(
    '',
    '_blank',
    'width=800,height=700'
  );

  if (!receiptWindow) {
    this.paymentError =
      'The receipt window was blocked. Allow pop-ups and try again.';
    return;
  }

  const escapeHtml = (value: unknown): string =>
    String(value ?? '').replace(/[&<>"']/g, char => ({
      '&': '&amp;',
      '<': '&lt;',
      '>': '&gt;',
      '"': '&quot;',
      "'": '&#39;'
    })[char] ?? char);

  const amount = new Intl.NumberFormat('en-IN', {
    style: 'currency',
    currency: payment.currency || 'INR'
  }).format(payment.amount);

  receiptWindow.document.write(`
    <!doctype html>
    <html lang="en">
    <head>
      <meta charset="utf-8">
      <title>DialTruck Payment Receipt</title>
      <style>
        body {
          font-family: Arial, sans-serif;
          max-width: 720px;
          margin: 40px auto;
          padding: 24px;
          color: #203348;
        }
        h1 { color: #008b8b; }
        .row {
          display: flex;
          justify-content: space-between;
          gap: 20px;
          padding: 14px 0;
          border-bottom: 1px solid #ddd;
        }
        .success { color: #087443; font-weight: bold; }
        button {
          margin-top: 24px;
          padding: 12px 20px;
          border: 0;
          background: #008b8b;
          color: white;
          cursor: pointer;
        }
        @media print {
          button { display: none; }
        }
      </style>
    </head>
    <body>
      <h1>DialTruck</h1>
      <h2>Payment Receipt</h2>
      <p class="success">Payment verified</p>

      <div class="row">
        <span>Service</span>
        <strong>${escapeHtml(payment.bookingService)}</strong>
      </div>

      <div class="row">
        <span>Amount paid</span>
        <strong>${escapeHtml(amount)}</strong>
      </div>

      <div class="row">
        <span>Payment ID</span>
        <strong>${escapeHtml(payment.razorpayPaymentId)}</strong>
      </div>

      <div class="row">
        <span>Order ID</span>
        <strong>${escapeHtml(payment.razorpayOrderId)}</strong>
      </div>

      <div class="row">
        <span>Paid at</span>
        <strong>${escapeHtml(
          payment.paidAt
            ? new Date(payment.paidAt).toLocaleString('en-IN')
            : 'Not available'
        )}</strong>
      </div>

      <div class="row">
        <span>Address</span>
        <strong>${escapeHtml(payment.bookingAddress)}</strong>
      </div>

      <button onclick="window.print()">Print / Save as PDF</button>
    </body>
    </html>
  `);

  receiptWindow.document.close();
}
 
}
