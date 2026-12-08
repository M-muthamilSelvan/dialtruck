
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';
import { environment } from '../environments/environment';

export interface PaymentOrder {
  id: string;
  orderId: string;
  amount: number;
  currency: string;
  keyId: string;
  bookingId: string;
  serviceName: string;
}

export interface VerifyPaymentRequest {
  orderId: string;
  paymentId: string;
  signature: string;
}

export interface VerifyPaymentResponse {
  message: string;
  paymentId?: string;
  orderId?: string;
  razorpayPaymentId?: string;
  amount?: number;
  currency?: string;
  status?: string;
}


export interface PaymentHistoryItem {
  paymentId: string;
  bookingId: string;
  bookingService: string;
  bookingStatus: string;
  bookingAddress: string;
  bookingArea: string;
  razorpayOrderId: string;
  razorpayPaymentId: string | null;
  amount: number;
  currency: string;
  status: string;
  createdAt: string;
  paidAt: string | null;
}


@Injectable({
  providedIn: 'root'
})
export class PaymentService {
  private readonly apiUrl = `${environment.apiBaseUrl}/api/payments`;
  private checkoutScriptPromise?: Promise<void>;

  constructor(
    private http: HttpClient,
    private auth: AuthService
  ) {}

  private getHeaders(): HttpHeaders {
    const token = this.auth.getToken();

    if (!token) {
      throw new Error('Please log in before making a payment.');
    }

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  createOrder(bookingId: string): Observable<PaymentOrder> {
    return this.http.post<PaymentOrder>(
      `${this.apiUrl}/bookings/${encodeURIComponent(bookingId)}/order`,
      {},
      { headers: this.getHeaders() }
    );
  }

  verifyPayment(
    request: VerifyPaymentRequest
  ): Observable<VerifyPaymentResponse> {
    return this.http.post<VerifyPaymentResponse>(
      `${this.apiUrl}/verify`,
      request,
      { headers: this.getHeaders() }
    );
  }


getMyPayments(): Observable<PaymentHistoryItem[]> {
  return this.http.get<PaymentHistoryItem[]>(
    `${this.apiUrl}/my`,
    { headers: this.getHeaders() }
  );
}


  loadCheckoutScript(): Promise<void> {
    if (typeof window === 'undefined' || typeof document === 'undefined') {
      return Promise.reject(
        new Error('Razorpay checkout is available only in a browser.')
      );
    }

    if ((window as any).Razorpay) {
      return Promise.resolve();
    }

    if (this.checkoutScriptPromise) {
      return this.checkoutScriptPromise;
    }

    this.checkoutScriptPromise = new Promise<void>((resolve, reject) => {
      const scriptUrl =
        'https://checkout.razorpay.com/v1/checkout.js';

      let script = document.querySelector(
        `script[src="${scriptUrl}"]`
      ) as HTMLScriptElement | null;

      const resetPromise = (): void => {
        this.checkoutScriptPromise = undefined;
      };

      const handleLoad = (): void => {
        if ((window as any).Razorpay) {
          resolve();
        } else {
          resetPromise();
          reject(
            new Error('Razorpay checkout failed to initialize.')
          );
        }
      };

      const handleError = (): void => {
        resetPromise();
        reject(
          new Error('Unable to load Razorpay checkout. Check your internet connection.')
        );
      };

      if (script) {
        script.addEventListener('load', handleLoad, { once: true });
        script.addEventListener('error', handleError, { once: true });

        // Handle a script that has already loaded.
        if ((window as any).Razorpay) {
          resolve();
        }

        return;
      }

      script = document.createElement('script');
      script.src = scriptUrl;
      script.async = true;

      script.addEventListener('load', handleLoad, { once: true });
      script.addEventListener('error', handleError, { once: true });

      document.body.appendChild(script);
    });

    return this.checkoutScriptPromise;
  }
}
