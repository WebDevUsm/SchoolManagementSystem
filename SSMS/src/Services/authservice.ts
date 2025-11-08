import { Injectable } from '@angular/core';
import { environment } from '../environments/environment';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';


@Injectable({
  providedIn: 'root',
})
export class Authservice {
  baseUrl: string = environment.apiBaseUrl;

  constructor(private http: HttpClient) {

  }

  public registerUser(model: any) {
    debugger;
    return this.http.post(this.baseUrl + 'api/auth/Signup', model);

  }
  public login(model: any) {
    debugger;
    return this.http.post(this.baseUrl + 'api/auth/SignIn', model).pipe(tap((res: any) => {
      if (res) {
        const loginData = {
          token: res.token,
          email: res.email,
          SmsUserId:res.SmsUserId
        };
        sessionStorage.setItem('user', JSON.stringify(loginData));
        
      }


    }
    ));
    
  }

}
