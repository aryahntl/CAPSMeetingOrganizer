
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

import { MeetingDashboardComponent } from './meeting-dashboard/meeting-dashboard.component';

const routes: Routes = [
  {
    path: '',
    redirectTo: 'MeetingDashboard',
    pathMatch: 'full'
  },
  {
    path: 'MeetingDashboard',
    component: MeetingDashboardComponent
  },
  {
    path: '**',
    redirectTo: 'MeetingDashboard'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
