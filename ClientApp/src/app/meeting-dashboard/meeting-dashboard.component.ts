
import { Component, OnInit } from '@angular/core';
import { Api } from '../services/api';

interface Meeting {
  MeetingId: number;
  OrganizationID: number;
  MeetingCode: string;
  Title: string;
  Description: string;
  MeetingType: string;
  Status: string;
  ScheduledStartAt: string;
  ScheduledEndAt: string | null;
  TimeZoneId: string;
  CreatedByExternalUserId: string;
  CreatedByName: string;
  CreatedByEmail: string;
  RequireModeration: boolean;
  AllowGuestAccess: boolean;
  AllowQuestions: boolean;
  AllowVoting: boolean;
  StartedAt?: string | null;
  EndedAt?: string | null;
  CancelledAt?: string | null;
  CreatedAt?: string;
  UpdatedAt?: string;
}

@Component({
  selector: 'app-meeting-dashboard',
  templateUrl: './meeting-dashboard.component.html',
  styleUrls: ['./meeting-dashboard.component.css']
})
export class MeetingDashboardComponent implements OnInit {

  meetings: Meeting[] = [];
  filteredMeetings: Meeting[] = [];
  selectedMeeting: Meeting | null = null;

  organizationID: number = 0;

  loading: boolean = false;
  saving: boolean = false;

  errorMessage: string = '';
  successMessage: string = '';

  searchText: string = '';
  activeFilter: string = 'All';

  showForm: boolean = false;
  isEditMode: boolean = false;

  meetingTypes: string[] = [
    'General',
    'Training',
    'Review',
    'Board Meeting',
    'Town Hall',
    'Other'
  ];

  statuses: string[] = [
    'Scheduled',
    'Live',
    'Completed',
    'Cancelled'
  ];

  form: any = this.getEmptyForm();

  constructor(private api: Api) { }

  ngOnInit(): void {

    this.organizationID = Number(
      localStorage.getItem('currentOrgID') ||
      localStorage.getItem('OrganizationID') ||
      0
    );

    if (this.organizationID > 0) {
      this.form.OrganizationID = this.organizationID;
      this.loadMeetings();
    } else {
      this.errorMessage = 'Organization ID not found. Please select an organization.';
    }
  }

  // Initial meeting form
  private getEmptyForm(): any {
    return {
      MeetingId: 0,
      OrganizationID: 0,
      MeetingCode: '',
      Title: '',
      Description: '',
      MeetingType: 'General',
      Status: 'Scheduled',
      ScheduledStartAt: this.toDateTimeLocal(new Date()),
      ScheduledEndAt: '',
      TimeZoneId: Intl.DateTimeFormat().resolvedOptions().timeZone || 'Asia/Kolkata',
      CreatedByExternalUserId:
        localStorage.getItem('UserID') ||
        localStorage.getItem('userID') ||
        localStorage.getItem('ExternalUserId') || '',
      CreatedByName:
        localStorage.getItem('UserName') ||
        localStorage.getItem('userName') || '',
      CreatedByEmail:
        localStorage.getItem('Email') ||
        localStorage.getItem('email') || '',
      RequireModeration: false,
      AllowGuestAccess: true,
      AllowQuestions: true,
      AllowVoting: false
    };
  }

  // Load meetings from API
  loadMeetings(): void {

    if (!this.organizationID) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    const url = 'MeetingSelectAll?organizationID=' +
      encodeURIComponent(String(this.organizationID));

    this.api.postUrlData(url, {}).subscribe(
      (response: any) => {

        this.meetings =
          response && response.MeetingList
            ? response.MeetingList
            : [];

        this.applyFilters();
        this.loading = false;
      },
      (error: any) => {
        this.loading = false;
        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to load meetings.'
        );
      }
    );
  }

  // Search and status filtering
  applyFilters(): void {

    const search = (this.searchText || '').trim().toLowerCase();

    this.filteredMeetings = this.meetings.filter((meeting: Meeting) => {

      const matchesSearch =
        !search ||
        (meeting.Title || '').toLowerCase().indexOf(search) >= 0 ||
        (meeting.MeetingCode || '').toLowerCase().indexOf(search) >= 0 ||
        (meeting.MeetingType || '').toLowerCase().indexOf(search) >= 0 ||
        (meeting.CreatedByName || '').toLowerCase().indexOf(search) >= 0;

      const status = (meeting.Status || '').toLowerCase();

      let matchesFilter = true;

      if (this.activeFilter === 'Upcoming') {
        matchesFilter = status === 'scheduled' || status === 'upcoming';
      } else if (this.activeFilter === 'Live') {
        matchesFilter = status === 'live';
      } else if (this.activeFilter === 'Completed') {
        matchesFilter = status === 'completed' || status === 'ended';
      } else if (this.activeFilter === 'Cancelled') {
        matchesFilter = status === 'cancelled';
      }

      return matchesSearch && matchesFilter;
    });

    this.filteredMeetings.sort((a: Meeting, b: Meeting) =>
      new Date(a.ScheduledStartAt).getTime() -
      new Date(b.ScheduledStartAt).getTime()
    );
  }

  setFilter(filter: string): void {
    this.activeFilter = filter;
    this.applyFilters();
  }

  // Open create form
  openCreateForm(): void {

    this.isEditMode = false;
    this.selectedMeeting = null;

    this.form = this.getEmptyForm();
    this.form.OrganizationID = this.organizationID;
    this.form.MeetingCode = this.generateMeetingCode();

    this.showForm = true;
    this.clearMessages();
  }

  // Open edit form
  openEditForm(meeting: Meeting): void {

    this.isEditMode = true;
    this.selectedMeeting = meeting;

    this.form = {
      MeetingId: meeting.MeetingId,
      OrganizationID: meeting.OrganizationID || this.organizationID,
      MeetingCode: meeting.MeetingCode || '',
      Title: meeting.Title || '',
      Description: meeting.Description || '',
      MeetingType: meeting.MeetingType || 'General',
      Status: meeting.Status || 'Scheduled',
      ScheduledStartAt: this.toDateTimeLocal(meeting.ScheduledStartAt),
      ScheduledEndAt: meeting.ScheduledEndAt
        ? this.toDateTimeLocal(meeting.ScheduledEndAt)
        : '',
      TimeZoneId: meeting.TimeZoneId || 'Asia/Kolkata',
      CreatedByExternalUserId: meeting.CreatedByExternalUserId || '',
      CreatedByName: meeting.CreatedByName || '',
      CreatedByEmail: meeting.CreatedByEmail || '',
      RequireModeration: !!meeting.RequireModeration,
      AllowGuestAccess: !!meeting.AllowGuestAccess,
      AllowQuestions: !!meeting.AllowQuestions,
      AllowVoting: !!meeting.AllowVoting
    };

    this.showForm = true;
    this.clearMessages();
  }

  closeForm(): void {
    if (!this.saving) {
      this.showForm = false;
    }
  }

  // Insert or update meeting
  saveMeeting(): void {

    if (!this.form.Title || !this.form.Title.trim()) {
      this.errorMessage = 'Please enter a meeting title.';
      return;
    }

    if (!this.form.ScheduledStartAt) {
      this.errorMessage = 'Please select meeting start date and time.';
      return;
    }

    if (!this.form.CreatedByExternalUserId) {
      this.errorMessage = 'Created By User ID is missing.';
      return;
    }

    const payload: any = {
      MeetingId: this.isEditMode ? Number(this.form.MeetingId) : 0,
      OrganizationID: Number(this.organizationID),
      MeetingCode: this.form.MeetingCode || this.generateMeetingCode(),
      Title: this.form.Title.trim(),
      Description: this.form.Description || '',
      MeetingType: this.form.MeetingType || 'General',
      Status: this.form.Status || 'Scheduled',
      ScheduledStartAt: new Date(this.form.ScheduledStartAt).toISOString(),
      ScheduledEndAt: this.form.ScheduledEndAt
        ? new Date(this.form.ScheduledEndAt).toISOString()
        : null,
      TimeZoneId: this.form.TimeZoneId || 'Asia/Kolkata',
      CreatedByExternalUserId: this.form.CreatedByExternalUserId,
      CreatedByName: this.form.CreatedByName || '',
      CreatedByEmail: this.form.CreatedByEmail || '',
      RequireModeration: !!this.form.RequireModeration,
      AllowGuestAccess: !!this.form.AllowGuestAccess,
      AllowQuestions: !!this.form.AllowQuestions,
      AllowVoting: !!this.form.AllowVoting
    };

    this.saving = true;
    this.errorMessage = '';

    const endpoint = this.isEditMode
      ? 'MeetingUpdate'
      : 'MeetingInsert';

    this.api.postUrlData(endpoint, payload).subscribe(
      (response: any) => {

        this.saving = false;
        this.showForm = false;

        this.successMessage = this.isEditMode
          ? 'Meeting updated successfully.'
          : 'Meeting created successfully.';

        this.loadMeetings();
      },
      (error: any) => {

        this.saving = false;

        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to save meeting.'
        );
      }
    );
  }

  // Delete meeting
  deleteMeeting(meeting: Meeting): void {

    if (!confirm('Delete "' + meeting.Title + '"?')) {
      return;
    }

    const url = 'MeetingDelete?meetingId=' +
      encodeURIComponent(String(meeting.MeetingId));

    this.api.postUrlData(url, {}).subscribe(
      (response: any) => {
        this.successMessage = 'Meeting deleted successfully.';
        this.loadMeetings();
      },
      (error: any) => {
        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to delete meeting.'
        );
      }
    );
  }

  // View meeting details
  viewMeeting(meeting: Meeting): void {
    this.selectedMeeting = meeting;
  }

  closeDetails(): void {
    this.selectedMeeting = null;
  }

  // Dashboard counters
  getCount(filter: string): number {

    if (filter === 'All') {
      return this.meetings.length;
    }

    return this.meetings.filter((meeting: Meeting) => {

      const status = (meeting.Status || '').toLowerCase();

      if (filter === 'Upcoming') {
        return status === 'scheduled' || status === 'upcoming';
      }

      if (filter === 'Live') {
        return status === 'live';
      }

      if (filter === 'Completed') {
        return status === 'completed' || status === 'ended';
      }

      if (filter === 'Cancelled') {
        return status === 'cancelled';
      }

      return false;
    }).length;
  }

  getStatusClass(status: string): string {

    const value = (status || '').toLowerCase();

    if (value === 'live') {
      return 'status-live';
    }

    if (value === 'completed' || value === 'ended') {
      return 'status-completed';
    }

    if (value === 'cancelled') {
      return 'status-cancelled';
    }

    return 'status-scheduled';
  }

  // Date formatting
  formatDate(value: string): string {

    if (!value) {
      return '—';
    }

    const date = new Date(value);

    if (isNaN(date.getTime())) {
      return '—';
    }

    return date.toLocaleDateString([], {
      day: '2-digit',
      month: 'short',
      year: 'numeric'
    });
  }

  formatTime(value: string): string {

    if (!value) {
      return '—';
    }

    const date = new Date(value);

    if (isNaN(date.getTime())) {
      return '—';
    }

    return date.toLocaleTimeString([], {
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  trackByMeeting(index: number, meeting: Meeting): number {
    return meeting.MeetingId;
  }

  // Generate meeting code
  private generateMeetingCode(): string {
    return 'CAPS-' + new Date().getTime().toString(36).toUpperCase();
  }

  // Convert date to datetime-local input format
  private toDateTimeLocal(value: any): string {

    if (!value) {
      return '';
    }

    const date = new Date(value);

    if (isNaN(date.getTime())) {
      return '';
    }

    const local = new Date(
      date.getTime() - date.getTimezoneOffset() * 60000
    );

    return local.toISOString().slice(0, 16);
  }

  // API error handling
  private getErrorMessage(error: any, fallback: string): string {

    if (error && error.error) {

      if (typeof error.error === 'string') {
        return error.error;
      }

      if (error.error.message) {
        return error.error.message;
      }

      if (error.error.title) {
        return error.error.title;
      }
    }

    return fallback;
  }

  clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

}
