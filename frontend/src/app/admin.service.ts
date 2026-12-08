
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';
import { environment } from '../environments/environment';


export interface AdminBooking {
  id: string;
  customerId: string;
  serviceName: string;
  propertyType: string;
  address: string;
  area: string;
  postalCode?: string | null;
  description?: string | null;
  preferredDate?: string | null;
  status: string;
  quotedAmount?: number | null;
  createdAt: string;
}

export interface AdminProposal {
  id: string;
  leadId: string;
  projectId: string | null;
  proposalNumber: string;
  leadName: string;
  projectName: string | null;
  title: string;
  subject: string;
  content: string;
  amount: number;
  validUntil: string | null;
  status: string;
  recipientName: string | null;
  recipientEmail: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface SaveProposalRequest {
  leadId: string;
  projectId: string | null;
  title: string;
  subject: string;
  content: string;
  amount: number;
  validUntil: string | null;
  recipientName: string | null;
  recipientEmail: string | null;
}

export interface ProposalTemplate {
  id: string;
  templateName: string;
  subject: string;
  content: string;
  isActive: boolean;
}

export interface ProposalDocumentHistory {
  id: string;
  proposalId: string;
  version: number;
  fileName: string;
  contentType: string;
  fileSize: number;
  generatedBy: string | null;
  createdAt: string;
}

export interface ProposalSendHistory {
  id: string;
  recipient: string;
  channel: string;
  sendStatus: string;
  providerMessageId: string | null;
  errorMessage: string | null;
  createdAt: string;
  sentAt: string | null;
}


export interface LeadContact {
  id: string;
  leadId: string;
  fullName: string;
  roleTitle: string | null;
  phoneNumber: string | null;
  email: string | null;
  sourceUrl: string | null;
  verificationStatus: 'Unverified' | 'Verified' | 'Unavailable';
  isPrimary: boolean;
  doNotContact: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface SaveLeadContactRequest {
  fullName: string;
  roleTitle: string | null;
  phoneNumber: string | null;
  email: string | null;
  sourceUrl: string | null;
  verificationStatus: 'Unverified' | 'Verified' | 'Unavailable';
  isPrimary: boolean;
  doNotContact: boolean;
}

export interface LeadProject {
  id: string;
  leadId: string;
  projectName: string;
  projectType: 'Residential' | 'Commercial' | 'Mixed Use' | 'Other';
  projectStatus:
    | 'Planned'
    | 'Under Construction'
    | 'Completed'
    | 'On Hold'
    | 'Unknown';
  address: string | null;
  area: string | null;
  city: string;
  sourceUrl: string | null;
  source: string;
  lastVerifiedAt: string | null;
  notes: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface SaveLeadProjectRequest {
  projectName: string;
  projectType: LeadProject['projectType'];
  projectStatus: LeadProject['projectStatus'];
  address: string | null;
  area: string | null;
  city: string;
  sourceUrl: string | null;
  source: string | null;
  lastVerifiedAt: string | null;
  notes: string | null;
}

export interface LeadActivity {
  id: string;
  leadId: string;
  activityType:
    | 'Call'
    | 'Email'
    | 'WhatsApp'
    | 'Meeting'
    | 'Site Visit'
    | 'Note'
    | 'Proposal'
    | 'Follow-up'
    | 'System';
  subject: string;
  details: string | null;
  contactName: string | null;
  actorUserId: string | null;
  occurredAt: string | null;
  nextFollowUpAt: string | null;
  completed: boolean;
  createdAt: string;
}

export interface SaveLeadActivityRequest {
  activityType: LeadActivity['activityType'];
  subject: string;
  details: string | null;
  contactName: string | null;
  occurredAt: string | null;
  nextFollowUpAt: string | null;
  completed: boolean;
}



export interface AdminPayment {
  id: string;
  bookingId: string;
  customerId: string;
  customerName: string;
  customerEmail: string;
  bookingService: string;
  bookingAddress: string;
  bookingArea: string;
  razorpayOrderId: string;
  razorpayPaymentId: string | null;
  status: string;
  amount: number;
  currency: string;
  createdAt: string;
  paidAt: string | null;
}


export interface AdminLead {
  id: string;
  companyName: string;
  contactPerson: string | null;
  phoneNumber: string | null;
  email: string | null;
  leadType: string;
  address: string | null;
  area: string | null;
  city: string;
  postalCode: string | null;
  source: string;
  status: string;
  priority: string;
  notes: string | null;
  nextFollowUpAt: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface SaveLeadRequest {
  companyName: string;
  contactPerson: string | null;
  phoneNumber: string | null;
  email: string | null;
  leadType: string;
  address: string | null;
  area: string | null;
  city: string;
  postalCode: string | null;
  source: string;
  status: string;
  priority: string;
  notes: string | null;
  nextFollowUpAt: string | null;
}

export interface UpdateLeadStatusRequest {
  status: string;
}


export interface AdminPaymentSummary {
  totalTransactions: number;
  paidTransactions: number;
  pendingTransactions: number;
  failedTransactions: number;
  totalRevenue: number;
  payments: AdminPayment[];
}

export interface AdminCustomer {
  id: string;
  fullName: string;
  email: string | null;
  phoneNumber: string | null;
  createdAt: string;
  isActive: boolean;
}

export interface UpdateCustomerStatusRequest {
  isActive: boolean;
}

export interface AdminServiceCategory {
  id: string;
  name: string;
  slug: string;
  description: string;
  isActive: boolean;
  createdAt: string;
}

export interface SaveServiceCategoryRequest {
  name: string;
  description: string;
  isActive: boolean;
}

export interface UpdateServiceCategoryStatusRequest {
  isActive: boolean;
}


export interface ApproveBookingRequest {
  quotedAmount: number;
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private readonly apiUrl = `${environment.apiBaseUrl}/api/admin`;

  constructor(
    private http: HttpClient,
    private auth: AuthService
  ) {}

  private getOptions() {
    const token = this.auth.getToken();

    if (!token) {
      throw new Error('Please log in with an administrator account.');
    }

    return {
      headers: new HttpHeaders({
        Authorization: `Bearer ${token}`
      })
    };
  }

  getBookings(): Observable<AdminBooking[]> {
    return this.http.get<AdminBooking[]>(
      `${this.apiUrl}/bookings`,
      this.getOptions()
    );
  }


getPayments(): Observable<AdminPaymentSummary> {
  return this.http.get<AdminPaymentSummary>(
    `${this.apiUrl}/payments`,
    this.getOptions()
  );
}

getCustomers(): Observable<AdminCustomer[]> {
  return this.http.get<AdminCustomer[]>(
    `${this.apiUrl}/customers`,
    this.getOptions()
  );
}

updateCustomerStatus(
  customerId: string,
  isActive: boolean
): Observable<unknown> {
  return this.http.put(
    `${this.apiUrl}/customers/${encodeURIComponent(customerId)}/status`,
    { isActive } satisfies UpdateCustomerStatusRequest,
    this.getOptions()
  );
}


  approveBooking(
    bookingId: string,
    quotedAmount: number
  ): Observable<unknown> {
    return this.http.put(
      `${this.apiUrl}/bookings/${encodeURIComponent(bookingId)}/approve`,
      { quotedAmount } satisfies ApproveBookingRequest,
      this.getOptions()
    );
  }

  rejectBooking(bookingId: string): Observable<unknown> {
    return this.http.put(
      `${this.apiUrl}/bookings/${encodeURIComponent(bookingId)}/reject`,
      {},
      this.getOptions()
    );

    
  }


    // Get all service categories, including inactive services.
  getServiceCategories(): Observable<AdminServiceCategory[]> {
    return this.http.get<AdminServiceCategory[]>(
      `${this.apiUrl}/services`,
      this.getOptions()
    );
  }

  // Create a new service category.
  createServiceCategory(
    request: SaveServiceCategoryRequest
  ): Observable<AdminServiceCategory> {
    return this.http.post<AdminServiceCategory>(
      `${this.apiUrl}/services`,
      request,
      this.getOptions()
    );
  }

  // Update an existing service category.
  updateServiceCategory(
    id: string,
    request: SaveServiceCategoryRequest
  ): Observable<AdminServiceCategory> {
    return this.http.put<AdminServiceCategory>(
      `${this.apiUrl}/services/${encodeURIComponent(id)}`,
      request,
      this.getOptions()
    );
  }

  // Activate or deactivate a service category.
  updateServiceCategoryStatus(
    id: string,
    isActive: boolean
  ): Observable<unknown> {
    return this.http.patch(
      `${this.apiUrl}/services/${encodeURIComponent(id)}/status`,
      { isActive } satisfies UpdateServiceCategoryStatusRequest,
      this.getOptions()
    );
  }

  // ---------- PROPOSAL MANAGEMENT ----------

getProposals(search?: string, status?: string) {
  let params = new URLSearchParams();

  if (search?.trim()) params.set('search', search.trim());
  if (status && status !== 'All') params.set('status', status);

  const query = params.toString();

  return this.http.get<AdminProposal[]>(
    `${this.apiUrl}/proposals${query ? `?${query}` : ''}`,
    this.getOptions()
  );
}

getProposal(id: string) {
  return this.http.get<AdminProposal>(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}`,
    this.getOptions()
  );
}

createProposal(request: SaveProposalRequest) {
  return this.http.post(
    `${this.apiUrl}/proposals`,
    request,
    this.getOptions()
  );
}

updateProposal(id: string, request: SaveProposalRequest) {
  return this.http.put(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}`,
    request,
    this.getOptions()
  );
}

deleteProposal(id: string) {
  return this.http.delete(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}`,
    this.getOptions()
  );
}

getProposalTemplates() {
  return this.http.get<ProposalTemplate[]>(
    `${this.apiUrl}/proposal-templates`,
    this.getOptions()
  );
}

requestProposalApproval(id: string) {
  return this.http.post(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}/request-approval`,
    {},
    this.getOptions()
  );
}

approveProposal(id: string, comments: string) {
  return this.http.patch(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}/approve`,
    { comments },
    this.getOptions()
  );
}

rejectProposal(id: string, comments: string) {
  return this.http.patch(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}/reject`,
    { comments },
    this.getOptions()
  );
}

getProposalDocuments(id: string) {
  return this.http.get<ProposalDocumentHistory[]>(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}/documents`,
    this.getOptions()
  );
}

getProposalSendHistory(id: string) {
  return this.http.get<ProposalSendHistory[]>(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}/send-history`,
    this.getOptions()
  );
}

sendProposal(id: string) {
  return this.http.post(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}/send`,
    {},
    this.getOptions()
  );
}

downloadProposalPdf(id: string) {
  return this.http.get(
    `${this.apiUrl}/proposals/${encodeURIComponent(id)}/download`,
    {
      ...this.getOptions(),
      responseType: 'blob'
    }
  );
}


  getLeads(filters?: {
    search?: string;
    status?: string;
    city?: string;
    leadType?: string;
  }): Observable<AdminLead[]> {
    let params = new URLSearchParams();

    if (filters?.search?.trim()) {
      params.set('search', filters.search.trim());
    }
    if (filters?.status && filters.status !== 'All') {
      params.set('status', filters.status);
    }
    if (filters?.city?.trim()) {
      params.set('city', filters.city.trim());
    }
    if (filters?.leadType && filters.leadType !== 'All') {
      params.set('leadType', filters.leadType);
    }

    const query = params.toString();

    return this.http.get<AdminLead[]>(
      `${this.apiUrl}/leads${query ? `?${query}` : ''}`,
      this.getOptions()
    );
  }

  createLead(request: SaveLeadRequest): Observable<AdminLead> {
    return this.http.post<AdminLead>(
      `${this.apiUrl}/leads`,
      request,
      this.getOptions()
    );
  }

  updateLead(
    id: string,
    request: SaveLeadRequest
  ): Observable<AdminLead> {
    return this.http.put<AdminLead>(
      `${this.apiUrl}/leads/${encodeURIComponent(id)}`,
      request,
      this.getOptions()
    );
  }


  // ---------- LEAD CONTACTS ----------

  getLeadContacts(leadId: string): Observable<LeadContact[]> {
    return this.http.get<LeadContact[]>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/contacts`,
      this.getOptions()
    );
  }

  createLeadContact(
    leadId: string,
    request: SaveLeadContactRequest
  ): Observable<LeadContact> {
    return this.http.post<LeadContact>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/contacts`,
      request,
      this.getOptions()
    );
  }

  updateLeadContact(
    leadId: string,
    contactId: string,
    request: SaveLeadContactRequest
  ): Observable<LeadContact> {
    return this.http.put<LeadContact>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/contacts/${encodeURIComponent(contactId)}`,
      request,
      this.getOptions()
    );
  }

  deleteLeadContact(
    leadId: string,
    contactId: string
  ): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/contacts/${encodeURIComponent(contactId)}`,
      this.getOptions()
    );
  }

  // ---------- BUILDER PROJECTS ----------

  getLeadProjects(leadId: string): Observable<LeadProject[]> {
    return this.http.get<LeadProject[]>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/projects`,
      this.getOptions()
    );
  }

  createLeadProject(
    leadId: string,
    request: SaveLeadProjectRequest
  ): Observable<LeadProject> {
    return this.http.post<LeadProject>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/projects`,
      request,
      this.getOptions()
    );
  }

  updateLeadProject(
    leadId: string,
    projectId: string,
    request: SaveLeadProjectRequest
  ): Observable<LeadProject> {
    return this.http.put<LeadProject>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/projects/${encodeURIComponent(projectId)}`,
      request,
      this.getOptions()
    );
  }

  deleteLeadProject(
    leadId: string,
    projectId: string
  ): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/projects/${encodeURIComponent(projectId)}`,
      this.getOptions()
    );
  }

  // ---------- ACTIVITY TIMELINE ----------

  getLeadActivities(
    leadId: string,
    completed?: boolean
  ): Observable<LeadActivity[]> {
    let url =
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/activities`;

    if (completed !== undefined) {
      url += `?completed=${completed}`;
    }

    return this.http.get<LeadActivity[]>(url, this.getOptions());
  }

  createLeadActivity(
    leadId: string,
    request: SaveLeadActivityRequest
  ): Observable<LeadActivity> {
    return this.http.post<LeadActivity>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/activities`,
      request,
      this.getOptions()
    );
  }

  completeLeadActivity(
    leadId: string,
    activityId: string
  ): Observable<LeadActivity> {
    return this.http.patch<LeadActivity>(
      `${this.apiUrl}/leads/${encodeURIComponent(leadId)}/activities/${encodeURIComponent(activityId)}/complete`,
      {},
      this.getOptions()
    );
  }


  updateLeadStatus(
    id: string,
    status: string
  ): Observable<unknown> {
    return this.http.patch(
      `${this.apiUrl}/leads/${encodeURIComponent(id)}/status`,
      { status } satisfies UpdateLeadStatusRequest,
      this.getOptions()
    );
  }

}
