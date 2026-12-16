import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';

import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing.module';

import { MeetingDashboardComponent } from './meeting-dashboard/meeting-dashboard.component';
import { LoginComponent } from './login/login.component';
import { MeetingFooterComponent } from './meeting-footer/meeting-footer.component';
import { MeetingHeaderComponent } from './meeting-header/meeting-header.component';
import { MeetingSidebarComponent } from './meeting-sidebar/meeting-sidebar.component';
import { LiveMeetingComponent } from './live-meeting/live-meeting.component';

@NgModule({
  declarations: [
    AppComponent,
    MeetingDashboardComponent,
    LoginComponent,
    MeetingFooterComponent,
    MeetingHeaderComponent,
    MeetingSidebarComponent,
    LiveMeetingComponent
  ],
  imports: [
    BrowserModule,
    FormsModule,
    HttpClientModule,
    AppRoutingModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }