import { Component, ViewChild } from '@angular/core';

import { HttpErrorResponse } from '@angular/common/http';

import { PaymentOrder, PaymentService,PaymentHistoryItem } from './payment.service';

import { AuthService } from './auth.service';

import { CustomerDashboardComponent } from './customer-dashboard/customer-dashboard.component';

import {

  Booking,

  BookingService,

  CreateBookingRequest

} from './booking.service';

import { AuthComponent } from './auth.component';



/* Razorpay types */



interface RazorpaySuccessResponse {

  razorpay_order_id: string;

  razorpay_payment_id: string;

  razorpay_signature: string;

}



interface RazorpayOptions {

  key: string;

  amount: number;

  currency: string;

  name: string;

  description: string;

  order_id: string;

  handler: (response: RazorpaySuccessResponse) => void;

  modal?: {

    ondismiss?: () => void;

  };

  theme?: {

    color?: string;

  };

}



interface RazorpayInstance {

  open(): void;

}



declare global {

  interface Window {

    Razorpay?: new (

      options: RazorpayOptions

    ) => RazorpayInstance;

  }

}



@Component({

  selector: 'dt-root',

  templateUrl: './app.component.html'

})

export class AppComponent {

  @ViewChild(AuthComponent)

  authComponent?: AuthComponent;



  mobileMenuOpen = false;

  bookingOpen = false;

  myBookingsOpen = false;

  customerDashboardOpen = false;

  showMyBookings = false;

  adminDashboardOpen = false;

  paymentHistory: PaymentHistoryItem[] = [];

paymentHistoryVisible = false;

paymentHistoryLoading = false;

paymentHistoryError = '';



  payingBookingId: string | null = null;

paymentMessage = '';

paymentError = '';







  selectedService = 'Septic Tank Cleaning';

  service = 'Septic Tank Cleaning';



  propertyType = 'Residential';

  address = '';

  area = '';

  postalCode = '';

  description = '';

  preferredDate = ''; 
  leadsWorkspaceOpen = false;

  submitted = false;

  loading = false;

  bookingsLoading = false;



  errorMessage = '';

  successMessage = '';



  createdBooking: Booking | null = null;

  bookings: Booking[] = [];



  services = [

    {

      icon: '◉',

      title: 'Septic Tank Cleaning',

      text: 'Full suction and cleaning for homes, apartments and commercial properties.',

      tags: ['Residential', 'Commercial', 'All tank types']

    },

    {

      icon: '↗',

      title: 'Wastewater Block Cleaning',

      text: 'Clear blocked wastewater lines, sewer overflow and drainage blockages.',

      tags: ['Drain unblocking', 'Sewer lines', 'Emergency']

    },

    {

      icon: '⌁',

      title: 'Soap Pit Cleaning',

      text: 'Professional soap pit and grease trap cleaning for kitchens and housing complexes.',

      tags: ['Grease traps', 'Restaurants', 'Odour control']

    }

  ];



  areas = [

    'RS Puram',

    'Gandhipuram',

    'Saravanampatti',

    'Peelamedu',

    'Singanallur',

    'Ramanathapuram',

    'Ganapathy',

    'Vadavalli',

    'Kovaipudur',

    'Thudiyalur',

    'Kuniyamuthur',

    'Ondipudur',

    'Vellalore',

    'Sulur',

    'Kalapatti',

    'Neelambur'

  ];



  steps = [

    {

      n: '01',

      title: 'Tell us what you need',

      text: 'Share your area, tank size and the problem. We’ll ask a few quick questions.'

    },

    {

      n: '02',

      title: 'We find the right truck',

      text: 'Our team checks the service requirement and available truck network.'

    },

    {

      n: '03',

      title: 'Confirm the price',

      text: 'The operator inspects the job and confirms the scope and price before work begins.'

    },

    {

      n: '04',

      title: 'Service completed',

      text: 'Follow the work, then pay using your preferred supported payment method.'

    }

  ];
  constructor(
    public auth: AuthService,
    private bookingService: BookingService,
    private paymentService: PaymentService
  ) {
    // Restore the correct dashboard when a saved session is still valid.
    if (this.auth.isLoggedIn()) {
      this.closeLegacyModals();
      if (this.isAdmin()) {
        this.adminDashboardOpen = true;
        this.customerDashboardOpen = false;
      } else {
        this.adminDashboardOpen = false;
        this.customerDashboardOpen = true;
      }
    }
  }








  openBooking(

    serviceName = 'Septic Tank Cleaning'

  ): void {

    this.selectedService = serviceName;

    this.service = serviceName;



    this.submitted = false;

    this.createdBooking = null;

    this.errorMessage = '';

    this.successMessage = '';



    this.showMyBookings = false;

    this.bookingOpen = true;



    if (!this.auth.isLoggedIn()) {

      this.errorMessage =

        'Please log in or create an account before booking.';

    }

  }





isAdmin(): boolean {

  const user = this.auth.getCurrentUser();



  return !!user &&

    Array.isArray(user.roles) &&

    user.roles.includes('Admin');

}
  openAdminDashboard(): void {
    if (!this.auth.isLoggedIn()) {
      this.authComponent?.openLogin();
      return;
    }
    if (!this.isAdmin()) return;
    this.closeLegacyModals();
    this.adminDashboardOpen = true;
    this.customerDashboardOpen = false;
  }
  closeAdminDashboard(): void {
    // Keep the dashboard open until the admin logs out.
    if (this.auth.isLoggedIn() && this.isAdmin()) {
      this.adminDashboardOpen = true;
      this.customerDashboardOpen = false;
    }
  }


  closeBooking(): void {

    this.bookingOpen = false;

    this.errorMessage = '';

  }



  loginToBook(): void {

    this.authComponent?.openLogin();

  }



  submitBooking(): void {

    this.errorMessage = '';

    this.successMessage = '';



    if (this.loading) {

      return;

    }



    if (!this.auth.isLoggedIn()) {

      this.errorMessage =

        'Please log in before submitting your booking.';



      this.loginToBook();

      return;

    }



    if (

      !this.service.trim() ||

      !this.propertyType.trim() ||

      !this.address.trim() ||

      !this.area.trim()

    ) {

      this.errorMessage =

        'Please complete all required booking fields.';

      return;

    }



    if (

      this.postalCode &&

      !/^[0-9]{6}$/.test(this.postalCode.trim())

    ) {

      this.errorMessage =

        'Enter a valid 6-digit Indian PIN code.';

      return;

    }



    let preferredDate: string | undefined;



    if (this.preferredDate) {

      const selectedDate = new Date(

        `${this.preferredDate}T00:00:00`

      );



      const today = new Date();

      today.setHours(0, 0, 0, 0);



      if (

        Number.isNaN(selectedDate.getTime()) ||

        selectedDate < today

      ) {

        this.errorMessage =

          'Choose today or a future preferred date.';

        return;

      }



      // Interpret the selected date at 9:00 AM India time.

      preferredDate = new Date(

        `${this.preferredDate}T09:00:00+05:30`

      ).toISOString();

    }



    const request: CreateBookingRequest = {

      serviceName: this.service.trim(),

      propertyType: this.propertyType.trim(),

      address: this.address.trim(),

      area: this.area.trim(),

      postalCode: this.postalCode.trim() || undefined,

      description: this.description.trim() || undefined,

      preferredDate

    };



    this.loading = true;



    this.bookingService.createBooking(request).subscribe({

      next: (booking: Booking) => {

        this.loading = false;

        this.createdBooking = booking;

        this.submitted = true;



        this.successMessage =

          'Your booking request was submitted successfully.';

      },

      error: (error: HttpErrorResponse) => {

        this.loading = false;

        this.errorMessage = this.getBookingError(error);

      }

    });

  }

  openLeadsWorkspace(): void {
  if (!this.auth.isLoggedIn() || !this.isAdmin()) {
    return;
  }

  this.leadsWorkspaceOpen = true;
}

closeLeadsWorkspace(): void {
  this.leadsWorkspaceOpen = false;
}



  openMyBookings(): void {

    if (!this.auth.isLoggedIn()) {

      this.authComponent?.openLogin();

      return;

    }



    this.bookingOpen = true;

    this.showMyBookings = true;

    this.bookingsLoading = true;



    this.errorMessage = '';

    this.successMessage = '';

    this.bookings = [];



    this.bookingService.getMyBookings().subscribe({

      next: (bookings: Booking[]) => {

        this.bookings = bookings;

        this.bookingsLoading = false;

      },

      error: (error: HttpErrorResponse) => {

        this.bookingsLoading = false;

        this.errorMessage = this.getBookingError(error);

      }

    });

  }
  onLoginSuccess(): void {
    this.closeLegacyModals();
    if (!this.auth.isLoggedIn()) return;
    if (this.isAdmin()) {
      this.customerDashboardOpen = false;
      this.adminDashboardOpen = true;
    } else {
      this.adminDashboardOpen = false;
      this.customerDashboardOpen = true;
    }
  }
  closeCustomerDashboard(): void {
    // Keep the dashboard open until the customer logs out.
    if (this.auth.isLoggedIn() && !this.isAdmin()) {
      this.customerDashboardOpen = true;
      this.adminDashboardOpen = false;
    }
  }




  customerDashboardBookService(): void {
    // Keep the dashboard mounted behind the booking modal.
    this.openBooking();
  }



  customerDashboardViewBookings(): void {
    // Keep the dashboard mounted behind the bookings modal.
    this.openMyBookings();
  }



  customerDashboardViewPayments(): void {
    // Keep the dashboard mounted behind the payment history modal.
    this.openPaymentHistory();
  }
  customerDashboardLogout(): void {
    this.customerDashboardOpen = false;
    this.adminDashboardOpen = false;
    this.closeLegacyModals();
    this.auth.logout();
  }




  startNewBooking(): void {

    this.showMyBookings = false;

    this.submitted = false;

    this.createdBooking = null;



    this.errorMessage = '';

    this.successMessage = '';

  }



  scrollTo(id: string): void {

    document.getElementById(id)?.scrollIntoView({

      behavior: 'smooth'

    });



    this.mobileMenuOpen = false;

  }



  private closeLegacyModals(): void {

  this.bookingOpen = false;

  this.myBookingsOpen = false;

  this.showMyBookings = false;

  this.paymentHistoryVisible = false;

}



  private getBookingError(

    error: HttpErrorResponse

  ): string {

    if (error.status === 0) {

      return 'Cannot connect to DialTruck. Check that the backend is running.';

    }



    if (error.status === 401) {

      this.auth.logout();



      return 'Your session may have expired. Please log in again.';

    }



    if (error.status === 400) {

      return (

        error.error?.message ||

        'Please check your booking details and try again.'

      );

    }



    if (error.status === 403) {

      return 'You are not authorized to perform this action.';

    }



    return (

      error.error?.message ||

      'Unable to process your request. Please try again.'

    );

  }





openPaymentHistory(): void {

  if (!this.auth.isLoggedIn()) {

    this.loginToBook();

    return;

  }



  this.paymentHistoryVisible = true;

  this.paymentHistoryLoading = true;

  this.paymentHistoryError = '';

  this.paymentHistory = [];



  this.paymentService.getMyPayments().subscribe({

    next: (payments: PaymentHistoryItem[]) => {

      this.paymentHistory = payments;

      this.paymentHistoryLoading = false;

    },

    error: (error: HttpErrorResponse) => {

      this.paymentHistoryLoading = false;



      if (error.status === 401) {

        this.auth.logout();

        this.paymentHistoryError =

          'Your session expired. Please log in again.';

      } else {

        this.paymentHistoryError =

          error.error?.message ||

          'Unable to load payment history.';

      }

    }

  });

}



hidePaymentHistory(): void {

  this.paymentHistoryVisible = false;

  this.paymentHistoryError = '';

}







  payBooking(booking: Booking): void {

  this.paymentMessage = '';

  this.paymentError = '';



  if (this.payingBookingId) {

    return;

  }



  if (booking.status === 'Paid') {

    this.paymentMessage = 'This booking has already been paid.';

    return;

  }





  if (!this.auth.isLoggedIn()) {

    this.paymentError = 'Please log in before making a payment.';

    this.loginToBook();

    return;

  }



  if (booking.quotedAmount == null || booking.quotedAmount <= 0) {

    this.paymentError = 'A valid quotation is required before payment.';

    return;

  }



  if (booking.status === 'Cancelled' || booking.status === 'Completed') {

    this.paymentError = 'This booking cannot be paid for.';

    return;

  }



  this.payingBookingId = booking.id;



  this.paymentService.createOrder(booking.id).subscribe({

    next: (order: PaymentOrder) => {

      this.openRazorpayCheckout(order);

    },

    error: (error: HttpErrorResponse) => {

      this.payingBookingId = null;

      this.paymentError =

        error.error?.message || 'Unable to create a payment order.';

    }

  });

}





private escapeReceiptHtml(value: unknown): string {

  return String(value ?? '').replace(/[&<>"']/g, char => {

    const entities: { [key: string]: string } = {

      '&': '&amp;',

      '<': '&lt;',

      '>': '&gt;',

      '"': '&quot;',

      "'": '&#39;'

    };



    return entities[char];

  });

}



printPaymentReceipt(payment: PaymentHistoryItem): void {

  if (payment.status !== 'Paid' || !payment.razorpayPaymentId) {

    this.paymentError =

      'A verified payment is required to generate a receipt.';

    return;

  }



  const receiptWindow = window.open('', '_blank', 'width=800,height=700');



  if (!receiptWindow) {

    this.paymentError =

      'The receipt window was blocked. Allow pop-ups and try again.';

    return;

  }



  const money = new Intl.NumberFormat('en-IN', {

    style: 'currency',

    currency: payment.currency || 'INR'

  }).format(payment.amount);



  const paidDate = payment.paidAt

    ? new Date(payment.paidAt).toLocaleString('en-IN', {

        dateStyle: 'medium',

        timeStyle: 'short'

      })

    : 'Not available';



  const e = (value: unknown) => this.escapeReceiptHtml(value);



  receiptWindow.document.open();

  receiptWindow.document.write(`

    <!doctype html>

    <html lang="en">

    <head>

      <meta charset="utf-8">

      <meta name="viewport" content="width=device-width, initial-scale=1">

      <title>DialTruck Payment Receipt</title>

      <style>

        * { box-sizing: border-box; }

        body {

          margin: 0;

          padding: 32px;

          font-family: Arial, sans-serif;

          color: #203348;

          background: #f4f7f8;

        }

        .receipt {

          max-width: 680px;

          margin: 0 auto;

          padding: 36px;

          background: white;

          border: 1px solid #dce5e9;

          border-radius: 12px;

        }

        .brand { color: #00858a; font-size: 25px; font-weight: bold; }

        .subtitle { color: #64748b; }

        .status {

          display: inline-block;

          padding: 7px 14px;

          color: #087443;

          background: #e5f7ed;

          border-radius: 20px;

          font-weight: bold;

        }

        .amount { font-size: 30px; font-weight: bold; }

        .line {

          display: flex;

          justify-content: space-between;

          gap: 20px;

          padding: 13px 0;

          border-bottom: 1px solid #e5ebef;

        }

        .label { color: #64748b; }

        .value { text-align: right; overflow-wrap: anywhere; }

        .footer { margin-top: 28px; color: #64748b; font-size: 12px; }

        .print-button {

          display: block;

          margin: 20px auto;

          padding: 12px 22px;

          border: 0;

          border-radius: 6px;

          background: #00858a;

          color: white;

          cursor: pointer;

        }

        @media print {

          body { padding: 0; background: white; }

          .receipt { border: 0; border-radius: 0; }

          .print-button { display: none; }

        }

      </style>

    </head>

    <body>

      <main class="receipt">

        <div class="brand">DialTruck</div>

        <p class="subtitle">Service payment receipt</p>

        <hr>



        <p class="status">PAYMENT PAID</p>

        <p class="amount">${e(money)}</p>



        <div class="line">

          <span class="label">Service</span>

          <strong class="value">${e(payment.bookingService)}</strong>

        </div>

        <div class="line">

          <span class="label">Payment date</span>

          <span class="value">${e(paidDate)}</span>

        </div>

        <div class="line">

          <span class="label">Receipt reference</span>

          <span class="value">${e(payment.paymentId)}</span>

        </div>

        <div class="line">

          <span class="label">Booking reference</span>

          <span class="value">${e(payment.bookingId)}</span>

        </div>

        <div class="line">

          <span class="label">Razorpay payment ID</span>

          <span class="value">${e(payment.razorpayPaymentId)}</span>

        </div>

        <div class="line">

          <span class="label">Service address</span>

          <span class="value">${e(payment.bookingAddress)}</span>

        </div>

        <div class="line">

          <span class="label">Area</span>

          <span class="value">${e(payment.bookingArea)}</span>

        </div>



        <p class="footer">

          This receipt records the payment status returned by DialTruck.

          Keep the receipt reference for your records.

        </p>

        <button class="print-button" onclick="window.print()">

          Print / Save as PDF

        </button>

      </main>

    </body>

    </html>

  `);

  receiptWindow.document.close();

  receiptWindow.focus();

}





private openRazorpayCheckout(order: PaymentOrder): void {

  this.paymentService.loadCheckoutScript()

    .then(() => {

      if (!window.Razorpay) {

        throw new Error('Razorpay checkout is unavailable.');

      }



      const checkout = new window.Razorpay({

        key: order.keyId,

        amount: order.amount,

        currency: order.currency,

        name: 'DialTruck',

        description: order.serviceName,

        order_id: order.orderId,

        theme: {

          color: '#245c45'

        },

        handler: (response: RazorpaySuccessResponse) => {

          this.verifyRazorpayPayment(response);

        },

        modal: {

          ondismiss: () => {

            this.payingBookingId = null;

            this.paymentMessage = 'Payment checkout was closed.';

          }

        }

      });



      checkout.open();

    })

    .catch((error: Error) => {

      this.payingBookingId = null;

      this.paymentError = error.message;

    });

}



private verifyRazorpayPayment(

  response: RazorpaySuccessResponse

): void {

  this.paymentService.verifyPayment({

    orderId: response.razorpay_order_id,

    paymentId: response.razorpay_payment_id,

    signature: response.razorpay_signature

  }).subscribe({

    next: result => {

      this.payingBookingId = null;

      this.paymentMessage =

        result.message || 'Payment verified successfully.';



      // Refresh the booking history from the backend.

      this.openMyBookings();

    },

    error: (error: HttpErrorResponse) => {

      this.payingBookingId = null;

      this.paymentError =

        error.error?.message ||

        'Payment verification failed. Contact support before retrying.';

    }

  });

}

}