
import { Component, EventEmitter, Output } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from './auth.service';

type AuthMode = 'login' | 'register';

@Component({
  selector: 'dt-auth',
  templateUrl: './auth.component.html',
  styleUrls: ['./auth.component.css']
})
export class AuthComponent {
  @Output() loginSuccess = new EventEmitter<void>();

  mode: AuthMode = 'login';
  open = false;
  showPassword = false;
  loading = false;
  errorMessage = '';
  successMessage = '';

  fullName = '';
  email = '';
  phoneNumber = '';
  password = '';

  constructor(public auth: AuthService) {}

  openLogin(): void {
    this.mode = 'login';
    this.open = true;
    this.resetMessages();
  }

  openRegister(): void {
    this.mode = 'register';
    this.open = true;
    this.resetMessages();
  }

  close(): void {
    this.open = false;
    this.resetMessages();
  }

  switchMode(mode: AuthMode): void {
    this.mode = mode;
    this.resetMessages();
  }

  submit(): void {
    this.resetMessages();

    if (this.loading) {
      return;
    }

    // Registration
    if (this.mode === 'register') {
      if (!this.fullName.trim() || !this.phoneNumber.trim()) {
        this.errorMessage =
          'Please enter your name and mobile number.';
        return;
      }

      if (!/^[6-9][0-9]{9}$/.test(this.phoneNumber.trim())) {
        this.errorMessage =
          'Enter a valid 10-digit Indian mobile number.';
        return;
      }

      this.loading = true;

      this.auth.register({
        fullName: this.fullName.trim(),
        email: this.email.trim(),
        phoneNumber: this.phoneNumber.trim(),
        password: this.password
      }).subscribe({
        next: () => {
          this.loading = false;
          this.mode = 'login';
          this.password = '';
          this.successMessage =
            'Registration successful. Please log in.';
        },
        error: (error: HttpErrorResponse) => {
          this.loading = false;
          this.errorMessage = this.getErrorMessage(error);
        }
      });

      return;
    }

    // Login
    if (!this.email.trim() || !this.password) {
      this.errorMessage = 'Please enter your email and password.';
      return;
    }

    this.loading = true;

    this.auth.login({
      email: this.email.trim(),
      password: this.password
    }).subscribe({
      next: response => {
        this.loading = false;
        this.successMessage = `Welcome, ${response.fullName}!`;
        this.password = '';

        // Close the login modal after successful authentication.
        this.open = false;
        this.resetMessages();

        // Notify the parent component that login succeeded.
        this.loginSuccess.emit();
      },
      error: (error: HttpErrorResponse) => {
        this.loading = false;
        this.errorMessage = this.getErrorMessage(error);
      }
    });
  }

  logout(): void {
    this.auth.logout();
    this.open = false;
    this.resetMessages();
  }

  private resetMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  private getErrorMessage(error: HttpErrorResponse): string {
    if (error.status === 0) {
      return 'Cannot connect to DialTruck. Check that the backend is running.';
    }

    if (error.status === 401) {
      return 'Invalid email or password.';
    }

    if (error.status === 409) {
      return 'An account with this email already exists.';
    }

    const apiMessage = error.error?.message;
    if (apiMessage) {
      return apiMessage;
    }

    const validationErrors = error.error?.errors;
    if (Array.isArray(validationErrors) && validationErrors.length) {
      return validationErrors
        .map((item: { description?: string }) => item.description)
        .filter(Boolean)
        .join(' ');
    }

    return 'Something went wrong. Please try again.';
  }
}
