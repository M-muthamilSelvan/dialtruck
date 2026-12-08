import { Component, EventEmitter, Output } from '@angular/core';

type LeadStatus =
  | 'New' | 'Qualified' | 'Contacted'
  | 'Proposal Sent' | 'Won' | 'Lost';

interface WorkspaceLead {
  id: number;
  company: string;
  contact: string;
  city: string;
  type: string;
  status: LeadStatus;
  priority: 'High' | 'Medium' | 'Low';
  source: string;
  email: string;
  phone: string;
  notes: string;
}

interface DemoProposal {
  id: number;
  leadId: number;
  title: string;
  amount: number;
  status: 'Draft' | 'Sent' | 'Accepted' | 'Rejected';
  createdAt: string;
}

interface DemoFollowUp {
  id: number;
  leadId: number;
  title: string;
  dueDate: string;
  type: string;
  completed: boolean;
  notes: string;
}

@Component({
  selector: 'dt-leads-workspace',
  templateUrl: './leads-workspace.component.html',
  styleUrls: ['./leads-workspace.component.css']
})
export class LeadsWorkspaceComponent {
  @Output() closeWorkspace = new EventEmitter<void>();

  readonly pages = [
    'Overview', 'Map Search', 'All Leads', 'Pipeline',
    'Proposals', 'Follow-ups', 'Reports', 'Settings'
  ];

  readonly stages: LeadStatus[] = [
    'New', 'Qualified', 'Contacted', 'Proposal Sent', 'Won', 'Lost'
  ];

  activePage = 'Overview';
  proposalLead = 'ABC Builders';
  proposalTemplate = 'DialTruck Partnership v1';
  proposalChannel = 'Email (test mode)';
  proposalRecipient = 'Project Coordinator (Demo)';
  proposalSubject = 'Partnership Proposal — DialTruck';
  proposalMessage = 'We would like to introduce our services and explore a potential partnership with your organisation.';


  searchText = '';
  city = 'Coimbatore';
  category = 'Apartment';
  radius = '10 km';
  searched = false;
  selected: number[] = [];
  notice = '';
  editingLeadId: number | null = null;
  showLeadForm = false;
  showProposalForm = false;
  showFollowUpForm = false;
  reportStatus = 'All';
  reportCity = 'All';
  reportFrom = '';
  reportTo = '';

  settings = {
    defaultCity: 'Coimbatore',
    defaultPriority: 'Medium',
    reminders: true,
    emailNotifications: true,
    demoMode: true
  };

  leadForm = this.emptyLeadForm();
  proposalForm = { leadId: 1, title: '', amount: 0 };
  followUpForm = {
    leadId: 1,
    title: '',
    dueDate: this.dateOffset(1),
    type: 'Call',
    notes: ''
  };

  leads: WorkspaceLead[] = [
    {
      id: 1, company: 'Sunrise Residency', contact: 'Association Manager',
      city: 'Coimbatore', type: 'Apartment', status: 'New',
      priority: 'High', source: 'Demo data',
      email: 'manager@sunrise.example', phone: '+91 90000 10001',
      notes: 'Interested in regular transport services.'
    },
    {
      id: 2, company: 'Orchid Homes', contact: 'Property Manager',
      city: 'Coimbatore', type: 'Apartment', status: 'Contacted',
      priority: 'Medium', source: 'Demo data',
      email: 'property@orchid.example', phone: '+91 90000 10002',
      notes: 'Follow up about monthly requirements.'
    },
    {
      id: 3, company: 'ABC Builders', contact: 'Project Coordinator',
      city: 'Coimbatore', type: 'Construction', status: 'Proposal Sent',
      priority: 'High', source: 'Demo data',
      email: 'projects@abc.example', phone: '+91 90000 10003',
      notes: 'Quotation shared for construction transport.'
    },
    {
      id: 4, company: 'Greenfield Commercial', contact: 'Facility Manager',
      city: 'Coimbatore', type: 'Commercial', status: 'Qualified',
      priority: 'Medium', source: 'Demo data',
      email: 'facility@greenfield.example', phone: '+91 90000 10004',
      notes: 'Qualified for a business transport proposal.'
    },
    {
      id: 5, company: 'Lakeview Community', contact: 'Association Secretary',
      city: 'Coimbatore', type: 'Apartment', status: 'Won',
      priority: 'Low', source: 'Demo data',
      email: 'secretary@lakeview.example', phone: '+91 90000 10005',
      notes: 'Demo opportunity marked as won.'
    },
    {
      id: 6, company: 'Metro Build Projects', contact: 'Site Manager',
      city: 'Coimbatore', type: 'Construction', status: 'New',
      priority: 'High', source: 'Demo data',
      email: 'site@metrobuild.example', phone: '+91 90000 10006',
      notes: 'Potential site logistics customer.'
    }
  ];

  proposals: DemoProposal[] = [
    { id: 1, leadId: 3, title: 'Construction transport package',
      amount: 75000, status: 'Sent', createdAt: this.today() }
  ];

  followUps: DemoFollowUp[] = [
    { id: 1, leadId: 1, title: 'Introductory call',
      dueDate: this.dateOffset(-1), type: 'Call',
      completed: false, notes: 'Discuss transport requirements.' },
    { id: 2, leadId: 2, title: 'Check monthly requirements',
      dueDate: this.dateOffset(1), type: 'Email',
      completed: false, notes: 'Request expected monthly volume.' },
    { id: 3, leadId: 3, title: 'Follow up on proposal',
      dueDate: this.dateOffset(2), type: 'Call',
      completed: false, notes: 'Ask for feedback on quotation.' }
  ];

  constructor() {
    this.restoreDemoState();
  }

  private emptyLeadForm() {
    return {
      company: '', contact: '', city: 'Coimbatore',
      type: 'Apartment', status: 'New' as LeadStatus,
      priority: 'Medium' as 'High' | 'Medium' | 'Low',
      email: '', phone: '', notes: ''
    };
  }

  private today(): string {
    return new Date().toISOString().slice(0, 10);
  }

  private dateOffset(days: number): string {
    const date = new Date();
    date.setDate(date.getDate() + days);
    return date.toISOString().slice(0, 10);
  }

  get totalLeads(): number { return this.leads.length; }

  get contactedCount(): number {
    return this.leads.filter(x =>
      ['Contacted', 'Proposal Sent', 'Won'].includes(x.status)
    ).length;
  }

  get proposalCount(): number {
    return this.proposals.filter(x =>
      ['Sent', 'Accepted'].includes(x.status)
    ).length;
  }

  get wonCount(): number {
    return this.leads.filter(x => x.status === 'Won').length;
  }

  get conversionRate(): number {
    return this.totalLeads
      ? Math.round(this.wonCount / this.totalLeads * 100) : 0;
  }

  get openFollowUps(): DemoFollowUp[] {
    return this.followUps.filter(x => !x.completed);
  }

  get overdueFollowUps(): DemoFollowUp[] {
    return this.openFollowUps.filter(x => x.dueDate < this.today());
  }

  // Compatibility getter for the existing HTML template.
  get filteredLeads(): WorkspaceLead[] {
    if (this.activePage === 'Map Search') {
      return this.demoSearchResults;
    }

    return this.visibleLeads.filter(lead =>
      this.activePage !== 'Pipeline' || lead.status !== 'Lost'
    );
  }

  get visibleLeads(): WorkspaceLead[] {
    const q = this.searchText.trim().toLowerCase();

    return this.leads.filter(lead => {
      const matchesText = !q ||
        `${lead.company} ${lead.contact} ${lead.city} ${lead.type} ${lead.email}`
          .toLowerCase().includes(q);
      const matchesStatus = this.reportStatus === 'All' ||
        lead.status === this.reportStatus;
      const matchesCity = this.reportCity === 'All' ||
        lead.city === this.reportCity;
      const matchesFrom = !this.reportFrom ||
        lead.status && this.reportFrom <= this.today();
      const matchesTo = !this.reportTo ||
        this.today() <= this.reportTo;

      return matchesText && matchesStatus && matchesCity &&
        matchesFrom && matchesTo;
    });
  }

  get demoSearchResults(): WorkspaceLead[] {
    const q = this.city.trim().toLowerCase();

    return this.leads.filter(lead =>
      (!q || lead.city.toLowerCase().includes(q) ||
       q.includes(lead.city.toLowerCase())) &&
      (this.category === 'All categories' || lead.type === this.category)
    );
  }

  get pipelineTotal(): number {
    return this.leads.filter(x => x.status !== 'Lost').length;
  }

  get reportCities(): string[] {
    return [...new Set(this.leads.map(x => x.city))];
  }

  leadName(id: number): string {
    return this.leads.find(x => x.id === id)?.company ?? 'Unknown lead';
  }

  getLead(id: number): WorkspaceLead | undefined {
    return this.leads.find(x => x.id === id);
  }

  stageCount(stage: LeadStatus): number {
    return this.leads.filter(x => x.status === stage).length;
  }

  stageLeads(stage: LeadStatus): WorkspaceLead[] {
    return this.leads.filter(x => x.status === stage);
  }

  stageWidth(stage: LeadStatus): number {
    return this.totalLeads
      ? this.stageCount(stage) / this.totalLeads * 100 : 0;
  }

  get followUpsCount(): number {
    return this.leads.filter(lead =>
      lead.priority === 'High' &&
      !['Won', 'Lost'].includes(lead.status)
    ).length;
  }

  changeDemoStage(lead: WorkspaceLead, status: string): void {
    lead.status = status as WorkspaceLead['status'];
  }

  previewDemoProposal(): void {
    alert('Demo proposal preview updated. No message was sent.');
  }

  downloadDemoProposal(): void {
    const content = [
      'DialTruck — Demo Proposal',
      `Lead: ${this.proposalLead}`,
      `Template: ${this.proposalTemplate}`,
      `Channel: ${this.proposalChannel}`,
      `Recipient: ${this.proposalRecipient}`,
      `Subject: ${this.proposalSubject}`,
      '',
      this.proposalMessage,
      '',
      'DEMO ONLY — not sent to any recipient.'
    ].join('\\n');

    const blob = new Blob([content], { type: 'text/plain;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'dialtruck-demo-proposal.txt';
    a.click();
    URL.revokeObjectURL(url);
  }

  hasLeadsForStage(stage: string): boolean {
    return this.filteredLeads.some(lead => lead.status === stage);
  }

  countForStage(stage: string): number {
    return this.filteredLeads.filter(lead => lead.status === stage).length;
  }

  setPage(page: string): void {
    this.activePage = page;
    this.searchText = '';
    this.notice = '';
  }

  runDemoSearch(): void {
    this.searched = true;
    this.selected = [];
    this.notice = `Demo search completed for ${this.city || 'Coimbatore'}. These are fictional sample records, not live map results.`;
  }

  toggleSelection(id: number): void {
    this.selected = this.selected.includes(id)
      ? this.selected.filter(x => x !== id)
      : [...this.selected, id];
  }

  importSelectedDemoLeads(): void {
    const selectedLeads = this.demoSearchResults.filter(x =>
      this.selected.includes(x.id)
    );

    let added = 0;
    selectedLeads.forEach(source => {
      const exists = this.leads.some(x =>
        x.company.toLowerCase() === source.company.toLowerCase() &&
        x.city.toLowerCase() === source.city.toLowerCase()
      );

      if (!exists) {
        this.leads.push({
          ...source,
          id: this.nextId(),
          status: 'New',
          source: 'Demo map import'
        });
        added++;
      }
    });

    this.persist();
    this.notice = `${added} demo lead(s) added. Existing matching leads were skipped.`;
    this.selected = [];
  }

  openNewLead(): void {
    this.editingLeadId = null;
    this.leadForm = this.emptyLeadForm();
    this.showLeadForm = true;
  }

  editLead(lead: WorkspaceLead): void {
    this.editingLeadId = lead.id;
    this.leadForm = {
      company: lead.company, contact: lead.contact, city: lead.city,
      type: lead.type, status: lead.status, priority: lead.priority,
      email: lead.email, phone: lead.phone, notes: lead.notes
    };
    this.showLeadForm = true;
  }

  saveLead(): void {
    if (!this.leadForm.company.trim() || !this.leadForm.contact.trim()) {
      this.notice = 'Company and contact name are required.';
      return;
    }

    if (this.editingLeadId !== null) {
      const index = this.leads.findIndex(x => x.id === this.editingLeadId);
      if (index >= 0) {
        this.leads[index] = {
          ...this.leads[index], ...this.leadForm,
          source: this.leads[index].source
        };
      }
      this.notice = 'Demo lead updated.';
    } else {
      this.leads.unshift({
        id: this.nextId(), ...this.leadForm, source: 'Manually added demo'
      });
      this.notice = 'Demo lead created.';
    }

    this.showLeadForm = false;
    this.persist();
  }

  deleteLead(lead: WorkspaceLead): void {
    if (!confirm(`Delete demo lead "${lead.company}"?`)) return;
    this.leads = this.leads.filter(x => x.id !== lead.id);
    this.proposals = this.proposals.filter(x => x.leadId !== lead.id);
    this.followUps = this.followUps.filter(x => x.leadId !== lead.id);
    this.persist();
    this.notice = 'Demo lead and its related demo records were deleted.';
  }

  changeLeadStatus(lead: WorkspaceLead, status: string): void {
    lead.status = status as LeadStatus;
    this.persist();
    this.notice = `${lead.company} moved to ${status}.`;
  }

  openNewProposal(leadId?: number): void {
    this.proposalForm = {
      leadId: leadId ?? this.leads[0]?.id ?? 0,
      title: '', amount: 0
    };
    this.showProposalForm = true;
  }

  saveProposal(): void {
    if (!this.proposalForm.leadId || !this.proposalForm.title.trim() ||
        this.proposalForm.amount <= 0) {
      this.notice = 'Choose a lead, enter a title, and enter an amount greater than zero.';
      return;
    }

    const proposal: DemoProposal = {
      id: this.nextProposalId(),
      leadId: Number(this.proposalForm.leadId),
      title: this.proposalForm.title.trim(),
      amount: Number(this.proposalForm.amount),
      status: 'Draft',
      createdAt: this.today()
    };

    this.proposals.unshift(proposal);
    this.showProposalForm = false;
    this.persist();
    this.notice = 'Proposal saved as a demo draft. Nothing has been sent to a customer.';
  }

  changeProposalStatus(proposal: DemoProposal, status: DemoProposal['status']): void {
    proposal.status = status;

    const lead = this.getLead(proposal.leadId);
    if (lead && status === 'Sent') lead.status = 'Proposal Sent';
    if (lead && status === 'Accepted') lead.status = 'Won';

    this.persist();
    this.notice = `Demo proposal status changed to ${status}.`;
  }

  deleteProposal(proposal: DemoProposal): void {
    if (!confirm('Delete this demo proposal?')) return;
    this.proposals = this.proposals.filter(x => x.id !== proposal.id);
    this.persist();
    this.notice = 'Demo proposal deleted.';
  }

  openNewFollowUp(leadId?: number): void {
    this.followUpForm = {
      leadId: leadId ?? this.leads[0]?.id ?? 0,
      title: '', dueDate: this.dateOffset(1), type: 'Call', notes: ''
    };
    this.showFollowUpForm = true;
  }

  saveFollowUp(): void {
    if (!this.followUpForm.leadId || !this.followUpForm.title.trim() ||
        !this.followUpForm.dueDate) {
      this.notice = 'Choose a lead, activity title and due date.';
      return;
    }

    this.followUps.unshift({
      id: this.nextFollowUpId(),
      leadId: Number(this.followUpForm.leadId),
      title: this.followUpForm.title.trim(),
      dueDate: this.followUpForm.dueDate,
      type: this.followUpForm.type,
      notes: this.followUpForm.notes,
      completed: false
    });

    this.showFollowUpForm = false;
    this.persist();
    this.notice = 'Demo follow-up scheduled.';
  }

  toggleFollowUp(activity: DemoFollowUp): void {
    activity.completed = !activity.completed;
    this.persist();
    this.notice = activity.completed
      ? 'Follow-up marked completed.' : 'Follow-up reopened.';
  }

  deleteFollowUp(activity: DemoFollowUp): void {
    if (!confirm('Delete this demo follow-up?')) return;
    this.followUps = this.followUps.filter(x => x.id !== activity.id);
    this.persist();
    this.notice = 'Demo follow-up deleted.';
  }

  get proposalValue(): number {
    return this.proposals.reduce((sum, item) => sum + item.amount, 0);
  }

  get wonValue(): number {
    return this.proposals
      .filter(x => x.status === 'Accepted')
      .reduce((sum, item) => sum + item.amount, 0);
  }

  exportDemoCsv(): void {
    const rows = [
      ['Company', 'Contact', 'City', 'Type', 'Status', 'Priority',
       'Source', 'Email', 'Phone', 'Notes'],
      ...this.visibleLeads.map(x => [
        x.company, x.contact, x.city, x.type, x.status, x.priority,
        x.source, x.email, x.phone, x.notes
      ])
    ];

    this.downloadCsv('dialtruck-demo-leads.csv', rows);
  }

  exportProposalsCsv(): void {
    const rows = [
      ['Proposal ID', 'Lead', 'Title', 'Amount', 'Status', 'Created'],
      ...this.proposals.map(x => [
        x.id, this.leadName(x.leadId), x.title, x.amount, x.status, x.createdAt
      ])
    ];
    this.downloadCsv('dialtruck-demo-proposals.csv', rows);
  }

  exportFollowUpsCsv(): void {
    const rows = [
      ['Lead', 'Activity', 'Type', 'Due date', 'Completed', 'Notes'],
      ...this.followUps.map(x => [
        this.leadName(x.leadId), x.title, x.type, x.dueDate,
        x.completed ? 'Yes' : 'No', x.notes
      ])
    ];
    this.downloadCsv('dialtruck-demo-follow-ups.csv', rows);
  }

  private downloadCsv(filename: string, rows: unknown[][]): void {
    const csv = rows.map(row =>
      row.map(value =>
        `"${String(value ?? '').replace(/"/g, '""')}"`
      ).join(',')
    ).join('\r\n');

    const blob = new Blob(['\uFEFF', csv], {
      type: 'text/csv;charset=utf-8;'
    });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
  }

  saveSettings(): void {
    this.persist();
    this.notice = 'Demo workspace preferences saved in this browser.';
  }

  resetDemoData(): void {
    if (!confirm('Reset all demo leads, proposals and follow-ups to their original sample data?')) return;

    localStorage.removeItem('dialtruck-leads-workspace-demo-v1');
    this.leads = [];
    this.proposals = [];
    this.followUps = [];
    this.notice = 'Demo data reset. Reload the workspace to restore the original examples.';
  }

  private nextId(): number {
    return Math.max(0, ...this.leads.map(x => x.id)) + 1;
  }

  private nextProposalId(): number {
    return Math.max(0, ...this.proposals.map(x => x.id)) + 1;
  }

  private nextFollowUpId(): number {
    return Math.max(0, ...this.followUps.map(x => x.id)) + 1;
  }

  private persist(): void {
    localStorage.setItem('dialtruck-leads-workspace-demo-v1', JSON.stringify({
      leads: this.leads,
      proposals: this.proposals,
      followUps: this.followUps,
      settings: this.settings
    }));
  }

  private restoreDemoState(): void {
    try {
      const raw = localStorage.getItem('dialtruck-leads-workspace-demo-v1');
      if (!raw) return;

      const saved = JSON.parse(raw);
      if (Array.isArray(saved.leads)) this.leads = saved.leads;
      if (Array.isArray(saved.proposals)) this.proposals = saved.proposals;
      if (Array.isArray(saved.followUps)) this.followUps = saved.followUps;
      if (saved.settings) this.settings = { ...this.settings, ...saved.settings };
    } catch {
      localStorage.removeItem('dialtruck-leads-workspace-demo-v1');
    }
  }

  trackByCompany(_index: number, lead: WorkspaceLead): number {
    return lead.id;
  }
}
