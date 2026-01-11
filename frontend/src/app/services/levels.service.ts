import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Level } from '../models/game.models';

@Injectable({
  providedIn: 'root'
})
export class LevelsService {
  private apiUrl = `${environment.apiBaseUrl}/levels`;

  constructor(private http: HttpClient) { }

  getLevels(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getLevel(id: string): Observable<Level> {
    return this.http.get<Level>(`${this.apiUrl}/${id}`);
  }
}


