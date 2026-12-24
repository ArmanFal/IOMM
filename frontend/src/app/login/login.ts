import { Router } from '@angular/router';
import { Component, inject } from '@angular/core';
import {HttpClient} from '@angular/common/http';

@Component({
  imports: [],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {

  private router = inject(Router);
  private http = inject(HttpClient);

  loginFailed: boolean = false;
  OnLoginAttempt(event: Event, username: string, password: string): void
  {
    event.preventDefault();

    if (username != 'admin')
    {
      this.loginFailed = true;
      return;
    }
    this.loginFailed = false;
    switch (password)
    {
      case 'employee':
        this.router.navigateByUrl('/user',
          {
            state : { role: 'employee '}
          });
        return;

      case 'manager':
        this.router.navigateByUrl('/user',
          {
            state : { role: 'manager'}
          });
        return;
        default:
          this.loginFailed = true;
          return;
    }
  }
}

