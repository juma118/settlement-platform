import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Property, Transaction, TransactionStage, TransactionSummary } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly base = environment.apiBaseUrl;

  constructor(private http: HttpClient) {}

  // Properties
  getProperties(city?: string): Observable<Property[]> {
    const q = city ? `?city=${encodeURIComponent(city)}` : '';
    return this.http.get<Property[]>(`${this.base}/properties${q}`);
  }

  getProperty(id: string): Observable<Property> {
    return this.http.get<Property>(`${this.base}/properties/${id}`);
  }

  createProperty(body: Partial<Property>): Observable<Property> {
    return this.http.post<Property>(`${this.base}/properties`, body);
  }

  // Transactions
  getTransactions(stage?: TransactionStage): Observable<Transaction[]> {
    const q = stage ? `?stage=${stage}` : '';
    return this.http.get<Transaction[]>(`${this.base}/transactions${q}`);
  }

  getTransaction(id: string): Observable<Transaction> {
    return this.http.get<Transaction>(`${this.base}/transactions/${id}`);
  }

  createTransaction(body: { propertyId: string; buyerId: string; agentId?: string; amount: number; notes?: string }): Observable<Transaction> {
    return this.http.post<Transaction>(`${this.base}/transactions`, body);
  }

  advanceStage(id: string, targetStage: TransactionStage, comment?: string): Observable<Transaction> {
    return this.http.patch<Transaction>(`${this.base}/transactions/${id}/stage`, { targetStage, comment });
  }

  summarize(id: string): Observable<TransactionSummary> {
    return this.http.post<TransactionSummary>(`${this.base}/ai/transaction-summary/${id}`, {});
  }
}
