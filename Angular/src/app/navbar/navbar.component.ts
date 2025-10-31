import { Component, OnInit } from '@angular/core';
import { AuthService } from '../services/auth/auth.service';
@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent {
 
  signupModel: any = {};
  Model: any = {};
  constructor(private authService: AuthService ) { }

  ngOnInit(): void {
  }

  onSubmit() {
    debugger;
    if (this.signupModel.Password !== this.signupModel.ConfirmPassword) {
      alert("Passwords do not match!");
      return;
    }
    else {
      this.Model.Email = this.signupModel.Email;
      this.Model.Password = this.signupModel.Password;
      this.authService.registerUser(this.Model).subscribe((res: any) => {

      });
    }
    
    //Testing
  }

}
