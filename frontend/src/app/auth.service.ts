
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../environments/environment';

export interface AuthResponse {
  accessToken: string;
  expiresAtUtc: string;
  fullName: string;
  email: string;
  roles: string[];
}

export interface RegisterRequest {
  fullName: string;
  email: string;
  phoneNumber: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = `${environment.apiBaseUrl}/api/auth`;
  private readonly tokenKey = 'dialtruck_access_token';
  private readonly userKey = 'dialtruck_user';

  constructor(private http: HttpClient) {}

  register(data: RegisterRequest): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/register`, data);
  }

  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.apiUrl}/login`, data)
      .pipe(
        tap(response => {
          localStorage.setItem(this.tokenKey, response.accessToken);
          localStorage.setItem(
            this.userKey,
            JSON.stringify({
              fullName: response.fullName,
              email: response.email,
              roles: response.roles,
              expiresAtUtc: response.expiresAtUtc
            })
          );
        })
      );
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  getCurrentUser(): {
    fullName: string;
    email: string;
    roles: string[];
    expiresAtUtc: string;
  } | null {
    const raw = localStorage.getItem(this.userKey);
    if (!raw) return null;

    try {
      const user = JSON.parse(raw);
      if (
        !user.expiresAtUtc ||
        new Date(user.expiresAtUtc).getTime() <= Date.now()
      ) {
        this.logout();
        return null;
      }

      return user;
    } catch {
      this.logout();
      return null;
    }
  }

  isLoggedIn(): boolean {
    return !!this.getToken() && !!this.getCurrentUser();
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
  }
}
