import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class HealthService {
  private apiUrl = `${environment.apiBaseUrl}/health`;

  constructor(private http: HttpClient) { }

  getHealth(): Observable<any> {
    return this.http.get<any>(this.apiUrl);
  }
}

