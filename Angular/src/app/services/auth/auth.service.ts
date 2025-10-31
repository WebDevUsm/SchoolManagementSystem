import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  baseUrl: string = environment.apiBaseUrl;
  constructor(private http: HttpClient) { }

  registerUser(model: any) {
    debugger;
    const url = this.baseUrl + 'api/Auth/register';
    return this.http.post(url, model);
  }
}
