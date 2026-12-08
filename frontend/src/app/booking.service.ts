import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';
import { environment } from '../environments/environment';

export interface CreateBookingRequest {
  serviceName: string;
  propertyType: string;
  address: string;
  area: string;
  postalCode?: string;
  description?: string;
  preferredDate?: string;
}

export interface Booking {
  id: string;
  serviceName: string;
  propertyType: string;
  address: string;
  area: string;
  postalCode?: string;
  description?: string;
  preferredDate?: string | null;
  status: string;
  quotedAmount?: number | null;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class BookingService {
  private readonly apiUrl = `${environment.apiBaseUrl}/api/bookings`;

  constructor(
    private http: HttpClient,
    private auth: AuthService
  ) {}

  private getHeaders(): HttpHeaders {
    const token = this.auth.getToken();

    if (!token) {
      throw new Error('Please log in before continuing.');
    }

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  createBooking(data: CreateBookingRequest): Observable<Booking> {
    return this.http.post<Booking>(
      this.apiUrl,
      data,
      { headers: this.getHeaders() }
    );
  }

  getMyBookings(): Observable<Booking[]> {
    return this.http.get<Booking[]>(
      `${this.apiUrl}/my`,
      { headers: this.getHeaders() }
    );
  }
}
