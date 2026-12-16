import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Api } from '../services/api';
import { Subscription, interval } from 'rxjs';

interface MeetingInfo {
  meetingId: number;
  meetingCode: string;
  title: string;
  status: string;
  scheduledStartAt?: string;
  scheduledEndAt?: string;
  allowGuestAccess?: boolean;
  allowQuestions?: boolean;
  requireModeration?: boolean;
  createdByExternalUserId?: string;
}

@Component({
  selector: 'app-live-meeting',
  templateUrl: './live-meeting.component.html',
  styleUrls: ['./live-meeting.component.css']
})
export class LiveMeetingComponent implements OnInit, OnDestroy {
  // Replace only where your backend route names differ. Existing read endpoints
  // are taken from the current Meeting Dashboard implementation.
  private readonly endpoints = {
    meetingByCode: 'MeetingSelectAllByMeetingCode', // REQUIRED: confirm/create this API
    questionsByMeeting: 'MeetingQuestionSelectAllByMeetingID',
    answersByMeeting: 'MeetingQuestionAnswerSelectAllByMeetingID',
    submitQuestion: 'MeetingQuestionInsert', // REQUIRED: confirm/create this API
    updateQuestion: 'MeetingQuestionUpdate', // REQUIRED: confirm/create this API
    insertAnswer: 'MeetingQuestionAnswerInsert', // REQUIRED: confirm/create this API
    endMeeting: 'MeetingUpdateStatus', // REQUIRED: confirm/create this API
    emailHistory: 'MeetingEmailLogSelectAllByMeetingID' // REQUIRED: confirm/create this API
  };

  meetingCode = '';
  meeting: MeetingInfo | null = null;
  isOrganizer = false;
  roleLoaded = false;
  loading = true;
  busy = false;
  error = '';
  notice = '';
  connectionLabel = 'Connecting';

  participantName = '';
  participantOrganization = '';
  questionText = '';
  answerNote = '';

  questions: any[] = [];
  answers: any[] = [];
  emailHistory: any[] = [];
  currentQuestion: any = null;
  speakingSeconds = 0;
  summaryVisible = false;
  emailHistoryVisible = false;
  summaryText = '';

  private refreshSubscription: Subscription | null = null;
  private timerSubscription: Subscription | null = null;
  private lastSnapshot = '';

  constructor(private route: ActivatedRoute, private api: Api) { }

  ngOnInit(): void {
    this.meetingCode = this.route.snapshot.paramMap.get('meetingCode') || 'CAPS-MXOS2EV1';
    this.detectOrganizer();
    this.loadMeeting();
    // Temporary near-real-time fallback: refreshes data without reloading the page.
    // Replace with SignalR push events when the backend Hub URL/events are supplied.
    this.refreshSubscription = interval(3000).subscribe(() => {
      if (this.meeting && !this.isMeetingEnded()) { this.refreshActivity(false); }
    });
    this.timerSubscription = interval(1000).subscribe(() => {
      if (this.currentQuestion && this.currentQuestion._startedAt) {
        this.speakingSeconds = Math.max(0, Math.floor((Date.now() - this.currentQuestion._startedAt) / 1000));
      }
    });
  }

  ngOnDestroy(): void {
    if (this.refreshSubscription) { this.refreshSubscription.unsubscribe(); }
    if (this.timerSubscription) { this.timerSubscription.unsubscribe(); }
  }

  private detectOrganizer(): void {
    // Organizer preview is only enabled for an authenticated CAPS session.
    const membershipText = sessionStorage.getItem('currentMembership');
    if (!membershipText) { this.isOrganizer = false; this.roleLoaded = true; return; }
    try {
      const membership = JSON.parse(membershipText);
      const externalId = String(membership.ExternalUserId || membership.UserInfoID || '');
      const organizerId = this.meeting && this.meeting['createdByExternalUserId'];
      this.isOrganizer = !!externalId && !!organizerId && externalId === String(organizerId);
    } catch (e) { this.isOrganizer = false; }
    this.roleLoaded = true;
  }


  private loadMeeting(): void {
    this.loading = true;
    this.error = '';

    this.api.postUrlData(
      this.endpoints.meetingByCode +
      '?meetingCode=' + encodeURIComponent(this.meetingCode),
      {}
    ).subscribe(
      (res: any) => {

        console.log('Meeting API Response:', res);

        const row = this.unwrapOne(res, [
          'meeting',
          'Meeting',
          'meetingDetails',
          'MeetingDetails',
          'meetingList',
          'MeetingList'
        ]);

        console.log('Extracted Meeting:', row);

        if (!row) {
          this.error = 'Meeting not found. Please check the meeting code.';
          this.loading = false;
          return;
        }

        this.meeting = this.normalizeMeeting(row);

        this.detectOrganizer();

        this.loading = false;

        this.refreshActivity(true);
      },
      (err: any) => {
        console.error('Meeting lookup error:', err);

        this.error = this.getError(
          err,
          'Unable to load meeting. Please verify the meeting lookup API.'
        );

        this.loading = false;
      }
    );
  }


  private normalizeMeeting(row: any): MeetingInfo {
    return {
      meetingId: Number(row.meetingId || row.MeetingId || 0),
      meetingCode: row.meetingCode || row.MeetingCode || this.meetingCode,
      title: row.title || row.Title || 'Meeting',
      status: row.status || row.Status || 'Scheduled',
      scheduledStartAt: row.scheduledStartAt || row.ScheduledStartAt,
      scheduledEndAt: row.scheduledEndAt || row.ScheduledEndAt,
      allowGuestAccess: !!(row.allowGuestAccess !== undefined ? row.allowGuestAccess : row.AllowGuestAccess),
      allowQuestions: !!(row.allowQuestions !== undefined ? row.allowQuestions : row.AllowQuestions),
      requireModeration: !!(row.requireModeration !== undefined ? row.requireModeration : row.RequireModeration),
      createdByExternalUserId: row.createdByExternalUserId || row.CreatedByExternalUserId || ''
    };
  }

  private refreshActivity(showError: boolean): void {
    if (!this.meeting || !this.meeting.meetingId) { return; }
    const id = encodeURIComponent(String(this.meeting.meetingId));
    // Existing dashboard read endpoints: same request pattern and response keys.
    this.api.postUrlData(this.endpoints.questionsByMeeting + '?meetingId=' + id, {}).subscribe(
      (res: any) => {
        const list = this.unwrapList(res, ['meetingQuestionList', 'MeetingQuestionList']);
        this.questions = list;
        this.reconcileCurrentQuestion();
        this.connectionLabel = 'Updated just now';
      },
      (err: any) => { this.connectionLabel = 'Connection issue'; if (showError) { this.error = this.getError(err, 'Unable to load questions.'); } }
    );
    this.api.postUrlData(this.endpoints.answersByMeeting + '?meetingId=' + id, {}).subscribe(
      (res: any) => { this.answers = this.unwrapList(res, ['meetingQuestionAnswerList', 'MeetingQuestionAnswerList']); },
      (err: any) => { if (showError) { this.error = this.getError(err, 'Unable to load answers.'); } }
    );
  }

  private reconcileCurrentQuestion(): void {
    if (!this.currentQuestion) {
      const active = this.questions.filter(q => this.statusOf(q) === 'speaking')[0];
      if (active) { this.setCurrent(active); }
    } else {
      const id = this.questionId(this.currentQuestion);
      const latest = this.questions.filter(q => this.questionId(q) === id)[0];
      if (latest) { this.currentQuestion = Object.assign({}, latest, { _startedAt: this.currentQuestion._startedAt }); }
      else { this.currentQuestion = null; }
    }
  }

  submitQuestion(): void {
    if (!this.meeting || !this.meeting.allowQuestions) { this.error = 'Questions are disabled for this meeting.'; return; }
    if (!this.participantName.trim() || !this.participantOrganization.trim() || !this.questionText.trim()) { this.error = 'Enter your name, organization and question.'; return; }
    if (!this.isOrganizer && this.meeting.allowGuestAccess === false) { this.error = 'Guest access is disabled for this meeting.'; return; }
    this.busy = true; this.error = '';
    const payload = {
      MeetingID: this.meeting.meetingId,
      Name: this.participantName.trim(),
      OrganizationName: this.participantOrganization.trim(),
      QuestionText: this.questionText.trim(),
      Status: this.meeting.requireModeration ? 'Pending' : 'Waiting'
    };
    this.api.postUrlData(this.endpoints.submitQuestion, payload).subscribe(
      () => { this.questionText = ''; this.notice = 'Your question has been submitted.'; this.busy = false; this.refreshActivity(true); },
      (err: any) => { this.busy = false; this.error = this.getError(err, 'Question submission failed. Confirm the insert API and request model.'); }
    );
  }

  pickNext(): void {
    if (!this.isOrganizer || this.currentQuestion) { return; }
    const next = this.questions.filter(q => this.statusOf(q) === 'waiting').sort((a, b) => this.createdTime(a) - this.createdTime(b))[0];
    if (!next) { this.notice = 'There are no waiting questions.'; return; }
    this.changeQuestionStatus(next, 'Speaking', () => this.setCurrent(next));
  }

  markAnswered(): void {
    if (!this.isOrganizer || !this.currentQuestion) { return; }
    const q = this.currentQuestion;
    const elapsed = this.speakingSeconds;
    const payload = {
      MeetingID: this.meeting.meetingId,
      MeetingQuestionID: this.questionId(q),
      AnswerText: this.answerNote.trim(),
      Notes: this.answerNote.trim(),
      DurationSeconds: elapsed
    };
    this.busy = true;
    this.api.postUrlData(this.endpoints.insertAnswer, payload).subscribe(
      () => this.changeQuestionStatus(q, 'Answered', () => {
        this.currentQuestion = null; this.answerNote = ''; this.speakingSeconds = 0;
        this.busy = false; this.notice = 'Question marked as answered.'; this.refreshActivity(true);
      }),
      (err: any) => { this.busy = false; this.error = this.getError(err, 'Unable to save answer. Confirm the answer API.'); }
    );
  }

  skipQuestion(): void {
    if (!this.isOrganizer || !this.currentQuestion) { return; }
    const q = this.currentQuestion;
    this.changeQuestionStatus(q, 'Waiting', () => { this.currentQuestion = null; this.speakingSeconds = 0; this.refreshActivity(true); });
  }

  private changeQuestionStatus(q: any, status: string, success: () => void): void {
    this.busy = true;
    const payload = { MeetingQuestionID: this.questionId(q), MeetingID: this.meeting.meetingId, Status: status };
    this.api.postUrlData(this.endpoints.updateQuestion, payload).subscribe(
      () => { this.busy = false; success(); },
      (err: any) => { this.busy = false; this.error = this.getError(err, 'Unable to update question status. Confirm the update API.'); }
    );
  }

  private setCurrent(q: any): void {
    this.currentQuestion = Object.assign({}, q, { _startedAt: Date.now() });
    this.speakingSeconds = 0;
  }

  copyMeetingLink(): void {
    const url = window.location.origin + '/meeting/join/' + encodeURIComponent(this.meetingCode);
    this.copyText(url);
  }

  shareMeeting(): void {
    const url = window.location.origin + '/meeting/join/' + encodeURIComponent(this.meetingCode);
    const nav: any = navigator;
    if (nav.share) { nav.share({ title: this.meeting ? this.meeting.title : 'Meeting', url: url }).catch(() => this.copyText(url)); }
    else { this.copyText(url); }
  }

  copyText(value: string): void {
    const nav: any = navigator;
    if (nav.clipboard && nav.clipboard.writeText) {
      nav.clipboard.writeText(value).then(() => this.notice = 'Meeting link copied.', () => this.copyFallback(value));
    } else { this.copyFallback(value); }
  }

  private copyFallback(value: string): void {
    const el = document.createElement('textarea'); el.value = value; el.style.position = 'fixed'; el.style.left = '-9999px';
    document.body.appendChild(el); el.select();
    const ok = document.execCommand('copy'); document.body.removeChild(el);
    this.notice = ok ? 'Meeting link copied.' : 'Could not copy the meeting link.';
  }

  openEmailHistory(): void {
    if (!this.meeting) { return; }
    this.emailHistoryVisible = true;
    this.api.postUrlData(this.endpoints.emailHistory + '?meetingId=' + encodeURIComponent(String(this.meeting.meetingId)), {}).subscribe(
      (res: any) => this.emailHistory = this.unwrapList(res, ['meetingEmailLogList', 'MeetingEmailLogList', 'emailHistory', 'EmailHistory']),
      (err: any) => this.error = this.getError(err, 'Email history API is not available yet.')
    );
  }

  endMeeting(): void {
    if (!this.isOrganizer || !this.meeting || !confirm('End this meeting and prepare its summary?')) { return; }
    this.busy = true;
    this.api.postUrlData(this.endpoints.endMeeting, { MeetingID: this.meeting.meetingId, Status: 'Ended' }).subscribe(
      () => { this.meeting.status = 'Ended'; this.busy = false; this.buildSummary(); },
      (err: any) => { this.busy = false; this.error = this.getError(err, 'Unable to end meeting. Confirm the meeting status API.'); }
    );
  }

  buildSummary(): void {
    const unanswered = this.questions.filter(q => ['waiting', 'pending', 'speaking'].indexOf(this.statusOf(q)) >= 0);
    const answered = this.answers;
    this.summaryText = 'MEETING SUMMARY\n' + (this.meeting ? this.meeting.title : '') + '\n\nAnswered questions: ' + answered.length + '\nUnanswered questions: ' + unanswered.length + '\n\nANSWERED\n' + answered.map((a, i) => (i + 1) + '. ' + this.questionTextOf(a) + '\n   Answer/notes: ' + (a.answerText || a.AnswerText || a.notes || a.Notes || '—')).join('\n\n') + '\n\nUNANSWERED\n' + unanswered.map((q, i) => (i + 1) + '. ' + this.questionTextOf(q) + ' — ' + this.nameOf(q)).join('\n');
    this.summaryVisible = true;
  }

  private unwrapList(res: any, keys: string[]): any[] {
    if (Array.isArray(res)) { return res; }
    for (let i = 0; i < keys.length; i++) { if (res && Array.isArray(res[keys[i]])) { return res[keys[i]]; } }
    return [];
  }

  private unwrapOne(res: any, keys: string[]): any {
    if (!res) { return null; }
    for (let i = 0; i < keys.length; i++) { if (res[keys[i]]) { return Array.isArray(res[keys[i]]) ? res[keys[i]][0] : res[keys[i]]; } }
    if (Array.isArray(res)) { return res[0] || null; }
    return res.meetingId || res.MeetingId ? res : null;
  }

  questionId(q: any): number { return Number(q.meetingQuestionID || q.MeetingQuestionID || q.questionId || q.QuestionID || 0); }
  questionTextOf(q: any): string { return q.questionText || q.QuestionText || q.text || q.Text || ''; }
  nameOf(q: any): string { return q.name || q.Name || q.participantName || q.ParticipantName || ''; }
  organizationOf(q: any): string { return q.organizationName || q.OrganizationName || q.organization || q.Organization || ''; }
  statusOf(q: any): string { return String(q.status || q.Status || 'Waiting').toLowerCase(); }
  createdTime(q: any): number { return new Date(q.createdAt || q.CreatedAt || 0).getTime() || 0; }
  isMeetingEnded(): boolean { return !!this.meeting && String(this.meeting.status).toLowerCase() === 'ended'; }
  formatElapsed(): string { const m = Math.floor(this.speakingSeconds / 60); const s = this.speakingSeconds % 60; return ('0' + m).slice(-2) + ':' + ('0' + s).slice(-2); }
  private getError(err: any, fallback: string): string { return err && err.error && (err.error.message || err.error.title) || fallback; }
}
