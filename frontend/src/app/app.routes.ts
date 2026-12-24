import { Routes } from '@angular/router';
import { Login } from './login/login';
import { LoginSuccess } from './login/login-success/login-success';
import { User } from './employee/user/user';

export const routes: Routes = [
  {
    path: 'login',
    component: Login
  },
  {
    path: 'login-success',
    component: LoginSuccess
  },
  {
    path: 'user',
    component: User
  }
] ;
