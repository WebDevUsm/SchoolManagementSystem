import { Component, model } from '@angular/core';
import { Authservice } from '../../Services/authservice';
import { Router } from '@angular/router';
@Component({
  selector: 'app-navbar',
  standalone: false,
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {
    signupModel: any = {};
  Model: any = {};
  loginModel: any = {};
  constructor(private authService: Authservice, private router: Router) { }

  ngOnInit(): void {
  }

  onSubmit() {
    debugger;
    if (this.signupModel.Password !== this.signupModel.ConfirmPassword) {
      alert("Passwords do not match!");
      return;
    }
    else {
      //this.Model.Email = this.signupModel.Email;
      //this.Model.Password = this.signupModel.Password;
      this.authService.registerUser(this.signupModel).subscribe((res: any) => {

      });
    }

  }
  OnLogin() {
    debugger;
    if (this.loginModel.email != null && this.loginModel.email != undefined
      && this.loginModel.password != null && this.loginModel.password != undefined) {
      this.authService.login(this.loginModel).subscribe((res: any) => {
        if (res) {

          this.loginModel = {};
          alert("login Successfull");
          this.router.navigate(['/dashboard']);
        }


      });
      }

  }

}
