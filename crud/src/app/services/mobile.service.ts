import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Mobile } from '../models/mobile.model';

@Injectable({
  providedIn: 'root'
})
export class MobileService {
  private apiUrl = 'http://localhost:5272/api/pqrs';  // Adjust if your API base URL differs

  constructor(private http: HttpClient) {}

  getAllMobiles(): Observable<Mobile[]> {
    return this.http.get<Mobile[]>(this.apiUrl).pipe(
      catchError(this.handleError)
    );
  }

  getMobileById(id: number): Observable<Mobile> {
    return this.http.get<Mobile>(`${this.apiUrl}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  addMobile(mobile: Mobile): Observable<Mobile> {
    return this.http.post<Mobile>(this.apiUrl, mobile).pipe(
      catchError(this.handleError)
    );
  }

  updateMobile(mobile: Mobile): Observable<Mobile> {
    return this.http.put<Mobile>(`${this.apiUrl}/${mobile.id}`, mobile).pipe(
      catchError(this.handleError)
    );
  }

  deleteMobile(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse) {
    console.error('API Error:', error);
    return throwError(() => new Error('Something went wrong; please try again later.'));
  }
}