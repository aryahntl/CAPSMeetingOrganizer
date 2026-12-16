
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { LoginComponent } from './login/login.component';
import { LiveMeetingComponent } from './live-meeting/live-meeting.component';

import { MeetingDashboardComponent } from './meeting-dashboard/meeting-dashboard.component';

const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
  path: 'login',  component: LoginComponent},
  {
    path: 'meeting/join/:meetingCode',
    component: LiveMeetingComponent
},
  {
    path: 'MeetingDashboard',
    component: MeetingDashboardComponent
  },
  {
    path: '**', redirectTo:'login'}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
