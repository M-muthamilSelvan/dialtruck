 import { Component, EventEmitter, OnInit, Output } from '@angular/core';

import { HttpErrorResponse } from '@angular/common/http';

import { FormsModule } from '@angular/forms';

import {
  AdminBooking,
  AdminCustomer,
  AdminLead,
  AdminPayment,
  AdminPaymentSummary,
  AdminService,
  AdminServiceCategory,
  SaveLeadRequest,
  SaveServiceCategoryRequest

} from './admin.service';

import { AuthService } from './auth.service';

@Component({

  selector: 'dt-admin-dashboard',

  templateUrl: './admin-dashboard.component.html',

  styleUrls: ['./admin-dashboard.component.css']

})

export class AdminDashboardComponent implements OnInit { 
  
  @Output() closeDashboard = new EventEmitter<void>();

  @Output() openLeadsWorkspace = new EventEmitter<void>();

  activeSection = 'overview';

  bookings: AdminBooking[] = [];

  loading = false;

  savingBookingId: string | null = null;

  errorMessage = '';

  successMessage = '';

  searchText = '';

  statusFilter = 'All';

    // LEAD MANAGEMENT
  leads: AdminLead[] = [];
  leadsLoading = false;
  leadSaving = false;
  leadErrorMessage = '';
  leadSuccessMessage = '';
  editingLeadId: string | null = null;
  leadActionId: string | null = null;

  leadSearchText = '';
  leadStatusFilter = 'All';
  leadTypeFilter = 'All';
  leadCityFilter = '';

  readonly leadStatuses = [
    'New',
    'Qualified',
    'Contacted',
    'Proposal Sent',
    'Won',
    'Lost',
    'Do Not Contact'
  ];

  readonly leadTypes = [
    'Apartment',
    'Construction',
    'Commercial',
    'Property Manager',
    'Other'
  ];

  readonly leadPriorities = ['Low', 'Medium', 'High'];

  leadForm: SaveLeadRequest = this.createEmptyLeadForm();

  private createEmptyLeadForm(): SaveLeadRequest {
    return {
      companyName: '',
      contactPerson: null,
      phoneNumber: null,
      email: null,
      leadType: 'Apartment',
      address: null,
      area: null,
      city: 'Coimbatore',
      postalCode: null,
      source: 'Manual',
      status: 'New',
      priority: 'Medium',
      notes: null,
      nextFollowUpAt: null
    };
  }

  customers: AdminCustomer[] = [];

  customersLoading = false;

  customerActionId: string | null = null;

  customerErrorMessage = '';

  customerSuccessMessage = '';

  customerSearchText = '';

    // SERVICE MANAGEMENT

  serviceCategories: AdminServiceCategory[] = [];

  servicesLoading = false;

  serviceSaving = false;

  serviceActionId: string | null = null;

  serviceErrorMessage = '';

  serviceSuccessMessage = '';

  editingServiceId: string | null = null;

  serviceForm: SaveServiceCategoryRequest = {

    name: '',

    description: '',

    isActive: true

  };

  payments: AdminPayment[] = [];

  paymentSummary: AdminPaymentSummary | null = null;

  paymentsLoading = false;

  paymentsError = '';

  paymentHistoryVisible = true;

  constructor(

    private adminService: AdminService,

    private auth: AuthService

  ) {}

  ngOnInit(): void {

    this.loadBookings();

    this.loadPayments();

    this.loadCustomers();

  }

  // NAVIGATION

        setActiveSection(section: string): void {
    this.activeSection = section;

    if (section === 'services') {
      this.loadServiceCategories();
    }

    if (section === 'leads') {
      this.loadLeads();
    }
  }

  // BOOKING SUMMARY

  get totalBookings(): number {

    return this.bookings.length;

  }

    get activeServiceCount(): number {

    return this.serviceCategories.filter(service => service.isActive).length;

  }

  get inactiveServiceCount(): number {

    return this.serviceCategories.filter(service => !service.isActive).length;

  }

  get pendingBookings(): number {

    return this.bookings.filter(

      booking => booking.status.toLowerCase() === 'pending'

    ).length;

  }

  get approvedBookings(): number {

    return this.bookings.filter(

      booking => booking.status.toLowerCase() === 'approved'

    ).length;

  }

  get rejectedBookings(): number {

    return this.bookings.filter(

      booking => booking.status.toLowerCase() === 'rejected'

    ).length;

  }

  // FILTER BOOKINGS

  get filteredBookings(): AdminBooking[] {

    const search = this.searchText.trim().toLowerCase();

    return this.bookings.filter(booking => {

      const matchesStatus =

        this.statusFilter === 'All' ||

        booking.status.toLowerCase() === this.statusFilter.toLowerCase();

      const matchesSearch =

        !search ||

        (booking.serviceName || '').toLowerCase().includes(search) ||

        (booking.area || '').toLowerCase().includes(search) ||

        (booking.address || '').toLowerCase().includes(search) ||

        String(booking.customerId ?? '').toLowerCase().includes(search);

      return matchesStatus && matchesSearch;

    });

  }

  // LOAD BOOKINGS

  loadBookings(): void {

    this.loading = true;

    this.errorMessage = '';

    this.successMessage = '';

    this.adminService.getBookings().subscribe({

      next: bookings => {

        this.bookings = bookings;

        this.loading = false;

      },

      error: (error: HttpErrorResponse) => {

        this.loading = false;

        if (error.status === 401) {

          this.auth.logout();

          this.errorMessage =

            'Your session expired. Log in again with the Admin account.';

        } else if (error.status === 403) {

          this.errorMessage =

            'Access denied. Your account must have the Admin role. Log out and log in again after assigning the role.';

        } else if (error.status === 0) {

          this.errorMessage =

            'Cannot connect to the API. Check that the backend is running.';

        } else {

          this.errorMessage =

            error.error?.message || 'Unable to load bookings.';

        }

      }

    });

  }

  // PAYMENT OVERVIEW AND TRANSACTIONS

  loadPayments(): void {

    this.paymentsLoading = true;

    this.paymentsError = '';

    this.adminService.getPayments().subscribe({

      next: (summary: AdminPaymentSummary) => {

        this.paymentSummary = summary;

        this.payments = summary.payments ?? [];

        this.paymentsLoading = false;

      },

      error: (error: HttpErrorResponse) => {

        this.paymentsLoading = false;

        if (error.status === 401) {

          this.auth.logout();

          this.paymentsError =

            'Your session expired. Please log in again.';

        } else if (error.status === 403) {

          this.paymentsError =

            'Admin access is required to view payments.';

        } else if (error.status === 0) {

          this.paymentsError =

            'Cannot connect to the payment API.';

        } else {

          this.paymentsError =

            error.error?.message || 'Unable to load payment history.';

        }

      }

    });

  }

  togglePaymentHistory(): void {

    this.paymentHistoryVisible = !this.paymentHistoryVisible;

  }

  get paidPaymentsCount(): number {

    return this.paymentSummary?.paidTransactions ?? 0;

  }

  get pendingPaymentsCount(): number {

    return this.paymentSummary?.pendingTransactions ?? 0;

  }

  get failedPaymentsCount(): number {

    return this.paymentSummary?.failedTransactions ?? 0;

  }

  get totalRevenue(): number {

    return this.paymentSummary?.totalRevenue ?? 0;

  }

  // CUSTOMER SUMMARY

  get totalCustomers(): number {

    return this.customers.length;

  }

  get activeCustomers(): number {

    return this.customers.filter(

      customer => customer.isActive

    ).length;

  }

  get inactiveCustomers(): number {

    return this.customers.filter(

      customer => !customer.isActive

    ).length;

  }

  // FILTER CUSTOMERS

  get filteredCustomers(): AdminCustomer[] {

    const search = this.customerSearchText.trim().toLowerCase();

    if (!search) {

      return this.customers;

    }

    return this.customers.filter(customer =>

      (customer.fullName || '').toLowerCase().includes(search) ||

      (customer.email || '').toLowerCase().includes(search) ||

      (customer.phoneNumber || '').toLowerCase().includes(search)

    );

  }

  // APPROVE BOOKING

  approveBooking(booking: AdminBooking): void {

    if (this.savingBookingId !== null) {

      return;

    }

    const amount = Number(booking.quotedAmount);

    if (!Number.isFinite(amount) || amount <= 0) {

      this.errorMessage = 'Enter a quotation greater than ₹0.';

      this.successMessage = '';

      return;

    }

    if (!confirm(

      `Approve "${booking.serviceName}" with a quotation of ₹${amount.toFixed(2)}?`

    )) {

      return;

    }

    this.savingBookingId = booking.id;

    this.errorMessage = '';

    this.successMessage = '';

    this.adminService.approveBooking(booking.id, amount).subscribe({

      next: () => {

        this.savingBookingId = null;

        this.successMessage =

          `Booking approved. Quotation: ₹${amount.toFixed(2)}.`;

        this.loadBookings();

      },

      error: (error: HttpErrorResponse) => {

        this.savingBookingId = null;

        this.errorMessage =

          error.error?.message || 'Unable to approve this booking.';

      }

    });

  }

  // REJECT BOOKING

  rejectBooking(booking: AdminBooking): void {

    if (this.savingBookingId !== null) {

      return;

    }

    if (!confirm(`Reject the booking for "${booking.serviceName}"?`)) {

      return;

    }

    this.savingBookingId = booking.id;

    this.errorMessage = '';

    this.successMessage = '';

    this.adminService.rejectBooking(booking.id).subscribe({

      next: () => {

        this.savingBookingId = null;

        this.successMessage = 'Booking rejected.';

        this.loadBookings();

      },

      error: (error: HttpErrorResponse) => {

        this.savingBookingId = null;

        this.errorMessage =

          error.error?.message || 'Unable to reject this booking.';

      }

    });

  }

  // CLOSE DASHBOARD

  close(): void {

    this.closeDashboard.emit();

  }

  // LOAD CUSTOMERS

  loadCustomers(): void {

    this.customersLoading = true;

    this.customerErrorMessage = '';

    this.adminService.getCustomers().subscribe({

      next: customers => {

        this.customers = customers;

        this.customersLoading = false;

      },

      error: (error: HttpErrorResponse) => {

        this.customersLoading = false;

        if (error.status === 401) {

          this.auth.logout();

          this.customerErrorMessage =

            'Your session expired. Please log in again.';

        } else if (error.status === 403) {

          this.customerErrorMessage =

            'Admin access is required to manage customers.';

        } else if (error.status === 0) {

          this.customerErrorMessage =

            'Cannot connect to the API. Check that the backend is running.';

        } else {

          this.customerErrorMessage =

            error.error?.message || 'Unable to load customers.';

        }

      }

    });

  }

  // ACTIVATE OR DEACTIVATE CUSTOMER

  toggleCustomerStatus(customer: AdminCustomer): void {

    if (this.customerActionId !== null) {

      return;

    }

    const nextStatus = !customer.isActive;

    const action = nextStatus ? 'activate' : 'deactivate';

    if (!confirm(

      `Are you sure you want to ${action} ${customer.fullName}'s account?`

    )) {

      return;

    }

    this.customerActionId = customer.id;

    this.customerErrorMessage = '';

    this.customerSuccessMessage = '';

    this.adminService

      .updateCustomerStatus(customer.id, nextStatus)

      .subscribe({

        next: () => {

          customer.isActive = nextStatus;

          this.customerActionId = null;

          this.customerSuccessMessage =

            `${customer.fullName}'s account has been ${

              nextStatus ? 'activated' : 'deactivated'

            }.`;

        },

        error: (error: HttpErrorResponse) => {

          this.customerActionId = null;

          this.customerErrorMessage =

            error.error?.message || 'Unable to update customer status.';

        }

      });

  }

  logout(): void {

  this.auth.logout();

}

  // LOAD SERVICE CATEGORIES

  loadServiceCategories(): void {

    this.servicesLoading = true;

    this.serviceErrorMessage = '';

    this.adminService.getServiceCategories().subscribe({

      next: services => {

        this.serviceCategories = services ?? [];

        this.servicesLoading = false;

      },

      error: (error: HttpErrorResponse) => {

        this.servicesLoading = false;

        if (error.status === 401) {

          this.auth.logout();

          return;

        }

        if (error.status === 403) {

          this.serviceErrorMessage =

            'Admin access is required to manage services.';

        } else if (error.status === 0) {

          this.serviceErrorMessage =

            'Cannot connect to the API. Check that the backend is running.';

        } else {

          this.serviceErrorMessage =

            error.error?.message || 'Unable to load services.';

        }

      }

    });

  }

  // CREATE OR UPDATE SERVICE

  saveServiceCategory(): void {

    const name = this.serviceForm.name.trim();

    const description = this.serviceForm.description.trim();

    if (name.length < 2 || name.length > 120) {

      this.serviceErrorMessage =

        'Service name must contain between 2 and 120 characters.';

      this.serviceSuccessMessage = '';

      return;

    }

    if (description.length < 3 || description.length > 600) {

      this.serviceErrorMessage =

        'Description must contain between 3 and 600 characters.';

      this.serviceSuccessMessage = '';

      return;

    }

    const request: SaveServiceCategoryRequest = {

      name,

      description,

      isActive: this.serviceForm.isActive

    };

    this.serviceSaving = true;

    this.serviceErrorMessage = '';

    this.serviceSuccessMessage = '';

    const operation = this.editingServiceId

      ? this.adminService.updateServiceCategory(

          this.editingServiceId,

          request

        )

      : this.adminService.createServiceCategory(request);

    operation.subscribe({

      next: () => {

        const wasEditing = this.editingServiceId !== null;

        this.serviceSaving = false;

        this.serviceSuccessMessage = wasEditing

          ? 'Service updated successfully.'

          : 'Service created successfully.';

        this.resetServiceForm();

        this.loadServiceCategories();

      },

      error: (error: HttpErrorResponse) => {

        this.serviceSaving = false;

        this.serviceErrorMessage =

          error.error?.message || 'Unable to save the service.';

      }

    });

  }

  // EDIT SERVICE

  editServiceCategory(service: AdminServiceCategory): void {

    this.editingServiceId = service.id;

    this.serviceForm = {

      name: service.name,

      description: service.description,

      isActive: service.isActive

    };

    this.serviceErrorMessage = '';

    this.serviceSuccessMessage = '';

  }

  // RESET THE SERVICE FORM

  resetServiceForm(): void {

    this.editingServiceId = null;

    this.serviceForm = {

      name: '',

      description: '',

      isActive: true

    };

  }

  // ACTIVATE OR DEACTIVATE A SERVICE

  toggleServiceCategoryStatus(service: AdminServiceCategory): void {

    if (this.serviceActionId !== null || this.serviceSaving) {

      return;

    }

    const nextStatus = !service.isActive;

    const action = nextStatus ? 'activate' : 'deactivate';

    if (!confirm(

      `Are you sure you want to ${action} "${service.name}"?`

    )) {

      return;

    }

    this.serviceActionId = service.id;

    this.serviceErrorMessage = '';

    this.serviceSuccessMessage = '';

    this.adminService

      .updateServiceCategoryStatus(service.id, nextStatus)

      .subscribe({

        next: () => {

          service.isActive = nextStatus;

          this.serviceActionId = null;

          this.serviceSuccessMessage =

            `"${service.name}" has been ${

              nextStatus ? 'activated' : 'deactivated'

            }.`;

        },

        error: (error: HttpErrorResponse) => {

          this.serviceActionId = null;

          this.serviceErrorMessage =

            error.error?.message || 'Unable to update service status.';

        }

      });

  }


  // LOAD LEADS

  loadLeads(): void {
    this.leadsLoading = true;
    this.leadErrorMessage = '';

    this.adminService.getLeads({
      search: this.leadSearchText,
      status: this.leadStatusFilter,
      city: this.leadCityFilter,
      leadType: this.leadTypeFilter
    }).subscribe({
      next: leads => {
        this.leads = leads ?? [];
        this.leadsLoading = false;
      },
      error: (error: HttpErrorResponse) => {
        this.leadsLoading = false;

        if (error.status === 401) {
          this.auth.logout();
          return;
        }

        this.leadErrorMessage =
          error.error?.message ||
          (error.status === 403
            ? 'Admin access is required to manage leads.'
            : error.status === 0
              ? 'Cannot connect to the API. Check the backend.'
              : 'Unable to load leads.');
      }
    });
  }

  // CREATE OR UPDATE A LEAD

  saveLead(): void {
    const companyName = this.leadForm.companyName.trim();
    const city = this.leadForm.city.trim();

    if (companyName.length < 2 || !city) {
      this.leadErrorMessage =
        'Enter a company name and city.';
      return;
    }

    if (
      this.leadForm.email &&
      !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.leadForm.email.trim())
    ) {
      this.leadErrorMessage = 'Enter a valid email address.';
      return;
    }

    const request: SaveLeadRequest = {
      ...this.leadForm,
      companyName,
      city,
      contactPerson: this.leadForm.contactPerson?.trim() || null,
      phoneNumber: this.leadForm.phoneNumber?.trim() || null,
      email: this.leadForm.email?.trim() || null,
      address: this.leadForm.address?.trim() || null,
      area: this.leadForm.area?.trim() || null,
      postalCode: this.leadForm.postalCode?.trim() || null,
      notes: this.leadForm.notes?.trim() || null,
      source: this.leadForm.source.trim() || 'Manual'
    };

    this.leadSaving = true;
    this.leadErrorMessage = '';
    this.leadSuccessMessage = '';

    const operation = this.editingLeadId
      ? this.adminService.updateLead(this.editingLeadId, request)
      : this.adminService.createLead(request);

    operation.subscribe({
      next: () => {
        this.leadSaving = false;
        this.leadSuccessMessage = this.editingLeadId
          ? 'Lead updated successfully.'
          : 'Lead created successfully.';

        this.resetLeadForm();
        this.loadLeads();
      },
      error: (error: HttpErrorResponse) => {
        this.leadSaving = false;
        this.leadErrorMessage =
          error.error?.message || 'Unable to save lead.';
      }
    });
  }

  editLead(lead: AdminLead): void {
    this.editingLeadId = lead.id;

    this.leadForm = {
      companyName: lead.companyName,
      contactPerson: lead.contactPerson,
      phoneNumber: lead.phoneNumber,
      email: lead.email,
      leadType: lead.leadType,
      address: lead.address,
      area: lead.area,
      city: lead.city,
      postalCode: lead.postalCode,
      source: lead.source,
      status: lead.status,
      priority: lead.priority,
      notes: lead.notes,
      nextFollowUpAt: lead.nextFollowUpAt
        ? lead.nextFollowUpAt.slice(0, 16)
        : null
    };

    this.leadErrorMessage = '';
    this.leadSuccessMessage = '';
  }

  resetLeadForm(): void {
    this.editingLeadId = null;
    this.leadForm = this.createEmptyLeadForm();
  }

  updateLeadStatus(lead: AdminLead, status: string): void {
    if (this.leadActionId !== null || lead.status === status) {
      return;
    }

    this.leadActionId = lead.id;
    this.leadErrorMessage = '';
    this.leadSuccessMessage = '';

    this.adminService.updateLeadStatus(lead.id, status).subscribe({
      next: () => {
        this.leadActionId = null;
        this.leadSuccessMessage =
          `${lead.companyName}: status updated to ${status}.`;
        this.loadLeads();
      },
      error: (error: HttpErrorResponse) => {
        this.leadActionId = null;
        this.leadErrorMessage =
          error.error?.message || 'Unable to update lead status.';
      }
    });
  }

  get totalLeads(): number {
    return this.leads.length;
  }

  get newLeadsCount(): number {
    return this.leads.filter(lead => lead.status === 'New').length;
  }

  get followUpLeadsCount(): number {
    return this.leads.filter(lead =>
      !!lead.nextFollowUpAt &&
      new Date(lead.nextFollowUpAt).getTime() <= Date.now() &&
      !['Won', 'Lost', 'Do Not Contact'].includes(lead.status)
    ).length;
  }


}