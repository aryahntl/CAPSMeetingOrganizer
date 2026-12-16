
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = environment.capsLoginUrl + 'vedantalogin';

  constructor(private http: HttpClient) {}

  login(credentials: any): Observable<any> {

    const params = new HttpParams()
      .set('userName', credentials.userName)
      .set('password', credentials.password);

    return this.http.post(
      this.apiUrl,
      null,
      { params: params }
    );
  }

  isLoggedIn(): boolean {
    return !!sessionStorage.getItem('capsToken');
  }

  getCurrentMembership(): any {

    const membership = sessionStorage.getItem('currentMembership');

    return membership ? JSON.parse(membership) : null;
  }

  getMemberships(): any[] {

    const memberships = sessionStorage.getItem('capsMemberships');

    return memberships ? JSON.parse(memberships) : [];
  }

  logout(): void {

    sessionStorage.removeItem('capsToken');
    sessionStorage.removeItem('capsMemberships');
    sessionStorage.removeItem('currentMembership');

  }
}
